using Microsoft.EntityFrameworkCore;
using ScrapX.Common;
using ScrapX.Data;
using ScrapX.Data.Entities;
using ScrapX.DTOs;

namespace ScrapX.Services;

public interface IMaterialCatalogService
{
    Task<List<HouseholdItemDto>> SearchItemsAsync(string? search, bool includeInactive);
    Task<HouseholdItemDto> CreateItemAsync(CreateHouseholdItemRequest request);
    Task<HouseholdItemDto> UpdateItemAsync(int itemId, UpdateHouseholdItemRequest request);
    Task<MaterialAliasDto> AddAliasAsync(CreateMaterialAliasRequest request);
    Task<List<MaterialAliasDto>> SearchAliasesAsync(string search);
    Task<CategorySuggestionDto> CreateSuggestionAsync(int userId, CreateCategorySuggestionRequest request);
    Task<List<CategorySuggestionDto>> GetSuggestionsAsync(string status);
    Task<CategorySuggestionDto> ReviewSuggestionAsync(int adminUserId, int suggestionId, ReviewCategorySuggestionRequest request);
}

public class MaterialCatalogService(
    ScrapXContext db,
    ICategoryService categories) : IMaterialCatalogService
{
    private static readonly string[][] SynonymGroups =
    [
        ["fridge", "refrigerator"],
        ["mobile phone", "cell phone", "smartphone"],
        ["television", "tv"],
        ["air conditioner", "ac"]
    ];

    public async Task<List<HouseholdItemDto>> SearchItemsAsync(string? search, bool includeInactive)
    {
        var query = db.HouseholdItems
            .AsNoTracking()
            .Include(i => i.MaterialAliases)
            .Where(i => includeInactive || i.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(i => i.NameEn.Contains(value) ||
                (i.NameUr != null && i.NameUr.Contains(value)) ||
                i.MaterialAliases.Any(a => a.AliasText.Contains(value)));
        }

        return (await query.OrderBy(i => i.NameEn).ToListAsync()).Select(ToDto).ToList();
    }

    public async Task<HouseholdItemDto> CreateItemAsync(CreateHouseholdItemRequest request)
    {
        var name = request.NameEn.Trim();
        var items = await db.HouseholdItems
            .Include(i => i.MaterialAliases)
            .ToListAsync();
        var normalizedName = NormalizeForComparison(name);
        var existing = items.FirstOrDefault(i =>
            AreEquivalent(i.NameEn, normalizedName) ||
            i.MaterialAliases.Any(a => AreEquivalent(a.AliasText, normalizedName)));

        if (existing is not null)
            throw AppException.Conflict(
                $"An existing household item already matches '{name}': " +
                $"'{existing.NameEn}' (ItemId: {existing.ItemId}). " +
                $"If this is another name for the same item, add '{name}' as an alias.");

        var item = new HouseholdItem
        {
            NameEn = name,
            NameUr = Normalize(request.NameUr),
            IsActive = true
        };
        db.HouseholdItems.Add(item);
        await db.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<HouseholdItemDto> UpdateItemAsync(int itemId, UpdateHouseholdItemRequest request)
    {
        var item = await db.HouseholdItems.Include(i => i.MaterialAliases)
            .FirstOrDefaultAsync(i => i.ItemId == itemId)
            ?? throw AppException.NotFound("Household item not found.");

        var name = request.NameEn.Trim();
        if (await db.HouseholdItems.AnyAsync(i => i.ItemId != itemId && i.NameEn == name))
            throw AppException.Conflict("A household item with this name already exists.");

        item.NameEn = name;
        item.NameUr = Normalize(request.NameUr);
        item.IsActive = request.IsActive;
        await db.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<MaterialAliasDto> AddAliasAsync(CreateMaterialAliasRequest request)
    {
        if ((request.CategoryId is null) == (request.ItemId is null))
            throw AppException.BadRequest("An alias must target exactly one category or household item.");

        if (request.CategoryId is int categoryId && !await db.MaterialCategories.AnyAsync(c => c.CategoryId == categoryId && c.IsActive))
            throw AppException.NotFound("Active category not found.");
        if (request.ItemId is int itemId && !await db.HouseholdItems.AnyAsync(i => i.ItemId == itemId && i.IsActive))
            throw AppException.NotFound("Active household item not found.");

        var aliasText = request.AliasText.Trim();
        var normalizedAlias = NormalizeForComparison(aliasText);
        var existingAlias = (await db.MaterialAliases
                .AsNoTracking()
                .Include(a => a.Item)
                .Include(a => a.Category)
                .ToListAsync())
            .FirstOrDefault(a => NormalizeForComparison(a.AliasText) == normalizedAlias);

        if (existingAlias is not null)
        {
            var target = existingAlias.Item is not null
                ? $"household item '{existingAlias.Item.NameEn}' (ItemId: {existingAlias.ItemId})"
                : $"category '{existingAlias.Category?.NameEn}' (CategoryId: {existingAlias.CategoryId})";
            throw AppException.Conflict(
                $"The alias '{aliasText}' already exists for {target}. " +
                "Use a different alias or use the existing alias.");
        }

        var alias = new MaterialAlias
        {
            CategoryId = request.CategoryId,
            ItemId = request.ItemId,
            AliasText = aliasText,
            Language = request.Language.Trim().ToLowerInvariant()
        };
        db.MaterialAliases.Add(alias);
        await db.SaveChangesAsync();
        return ToDto(alias);
    }

    public async Task<List<MaterialAliasDto>> SearchAliasesAsync(string search)
    {
        if (string.IsNullOrWhiteSpace(search))
            throw AppException.BadRequest("Search text is required.");

        return (await db.MaterialAliases.AsNoTracking()
                .Where(a => a.AliasText.Contains(search.Trim()))
                .OrderBy(a => a.AliasText)
                .ToListAsync())
            .Select(ToDto).ToList();
    }

    public async Task<CategorySuggestionDto> CreateSuggestionAsync(int userId, CreateCategorySuggestionRequest request)
    {
        if (request.ParentId is int parentId && !await db.MaterialCategories.AnyAsync(c => c.CategoryId == parentId && c.IsActive))
            throw AppException.NotFound("Parent category not found.");

        var suggestion = new CategorySuggestion
        {
            SuggestedByUserId = userId,
            SuggestedText = request.SuggestedText.Trim(),
            ParentId = request.ParentId,
            Status = "Pending"
        };
        db.CategorySuggestions.Add(suggestion);
        await db.SaveChangesAsync();
        await db.Entry(suggestion).Reference(s => s.Parent).LoadAsync();
        return ToDto(suggestion);
    }

    public async Task<List<CategorySuggestionDto>> GetSuggestionsAsync(string status)
    {
        status = string.IsNullOrWhiteSpace(status) ? "Pending" : status.Trim();
        if (status is not ("Pending" or "Approved" or "Rejected"))
            throw AppException.BadRequest("Invalid suggestion status.");

        return (await db.CategorySuggestions.AsNoTracking().Include(s => s.Parent)
                .Where(s => s.Status == status).OrderBy(s => s.CreatedAt).ToListAsync())
            .Select(ToDto).ToList();
    }

    public async Task<CategorySuggestionDto> ReviewSuggestionAsync(
        int adminUserId,
        int suggestionId,
        ReviewCategorySuggestionRequest request)
    {
        var suggestion = await db.CategorySuggestions.Include(s => s.Parent)
            .FirstOrDefaultAsync(s => s.SuggestionId == suggestionId)
            ?? throw AppException.NotFound("Category suggestion not found.");
        if (suggestion.Status != "Pending")
            throw AppException.Conflict("Only pending suggestions can be reviewed.");

        if (request.Status == "Approved")
        {
            await categories.CreateAsync(new CreateCategoryRequest
            {
                ParentId = suggestion.ParentId,
                NameEn = suggestion.SuggestedText,
                DefaultUnit = "kg"
            });
        }

        suggestion.Status = request.Status;
        suggestion.ReviewedByUserId = adminUserId;
        await db.SaveChangesAsync();
        return ToDto(suggestion);
    }

    private static HouseholdItemDto ToDto(HouseholdItem item) => new()
    {
        ItemId = item.ItemId,
        NameEn = item.NameEn,
        NameUr = item.NameUr,
        IsActive = item.IsActive,
        Aliases = item.MaterialAliases.Select(ToDto).ToList()
    };

    private static MaterialAliasDto ToDto(MaterialAlias alias) => new()
    {
        AliasId = alias.AliasId,
        CategoryId = alias.CategoryId,
        ItemId = alias.ItemId,
        AliasText = alias.AliasText,
        Language = alias.Language
    };

    private static CategorySuggestionDto ToDto(CategorySuggestion suggestion) => new()
    {
        SuggestionId = suggestion.SuggestionId,
        SuggestedByUserId = suggestion.SuggestedByUserId,
        SuggestedText = suggestion.SuggestedText,
        ParentId = suggestion.ParentId,
        ParentNameEn = suggestion.Parent?.NameEn,
        Status = suggestion.Status,
        CreatedAt = suggestion.CreatedAt
    };

    private static string? Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string NormalizeForComparison(string value)
        => string.Join(' ', value.Trim().ToLowerInvariant()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static bool AreEquivalent(string existing, string normalizedCandidate)
    {
        var normalizedExisting = NormalizeForComparison(existing);
        if (normalizedExisting == normalizedCandidate)
            return true;

        return SynonymGroups.Any(group =>
            group.Contains(normalizedExisting, StringComparer.OrdinalIgnoreCase) &&
            group.Contains(normalizedCandidate, StringComparer.OrdinalIgnoreCase));
    }
}
