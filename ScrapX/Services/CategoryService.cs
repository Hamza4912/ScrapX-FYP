using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ScrapX.Common;
using ScrapX.Data;
using ScrapX.Data.Entities;
using ScrapX.DTOs;

namespace ScrapX.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetChildrenAsync(int? parentId, bool includeInactive);
    Task<List<CategoryTreeDto>> GetTreeAsync(bool includeInactive);
    Task<CategoryDto> GetByIdAsync(int id, bool includeInactive);
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request);
    Task<CategoryDto> UpdateAsync(int id, UpdateCategoryRequest request);
    Task<CategoryDto> MoveAsync(int id, MoveCategoryRequest request);
    Task DeactivateAsync(int id);
    Task DeactivateByNameAsync(string nameEn, int? parentId);

    Task<List<CategoryDto>> SearchAsync(string name, bool includeInactive);
}

public class CategoryService(ScrapXContext db) : ICategoryService
{
    public async Task<List<CategoryDto>> GetChildrenAsync(int? parentId, bool includeInactive)
    {
        if (parentId is int id)
            await GetByIdAsync(id, includeInactive); // throws 404 if the parent does not exist

        var categories = await db.MaterialCategories
            .AsNoTracking()
            .Where(c => c.ParentId == parentId && (includeInactive || c.IsActive))
            .OrderBy(c => c.NameEn)
            .ToListAsync();

        return categories.Select(ToDto).ToList();
    }

    public async Task<List<CategoryTreeDto>> GetTreeAsync(bool includeInactive)
    {
        var categories = await db.MaterialCategories
            .AsNoTracking()
            .Where(c => includeInactive || c.IsActive)
            .OrderBy(c => c.Depth)
            .ThenBy(c => c.NameEn)
            .ToListAsync();

        var nodes = categories.ToDictionary(c => c.CategoryId, ToTree);
        var roots = new List<CategoryTreeDto>();

        foreach (var category in categories)
        {
            var node = nodes[category.CategoryId];
            if (category.ParentId is null)
                roots.Add(node);
            else if (nodes.TryGetValue(category.ParentId.Value, out var parent))
                parent.Children.Add(node);
        }

        return roots;
    }

    public async Task<CategoryDto> GetByIdAsync(int id, bool includeInactive)
    {
        var category = await db.MaterialCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == id && (includeInactive || c.IsActive))
            ?? throw AppException.NotFound("Category not found.");

        return ToDto(category);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request)
    {
        var nameEn = request.NameEn.Trim();
        var nameUr = NormalizeOptional(request.NameUr);

        if (request.ParentId is int parentId)
        {
            var parent = await db.MaterialCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == parentId)
                ?? throw AppException.NotFound("Parent category not found.");

            if (!parent.IsActive)
                throw AppException.Conflict("A category cannot be added under an inactive parent.");
        }

        await EnsureNameIsUniqueAsync(request.ParentId, nameEn, excludeId: null);

        var newId = new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output };

        try
        {
            // Path and Depth are maintained by the stored procedure.
            await db.Database.ExecuteSqlRawAsync(
                "EXEC dbo.usp_AddCategory @ParentId, @NameEn, @NameUr, @DefaultUnit, @IsUnsorted, @NewId OUTPUT",
                new SqlParameter("@ParentId", (object?)request.ParentId ?? DBNull.Value),
                new SqlParameter("@NameEn", nameEn),
                new SqlParameter("@NameUr", (object?)nameUr ?? DBNull.Value),
                new SqlParameter("@DefaultUnit", request.DefaultUnit),
                new SqlParameter("@IsUnsorted", request.IsUnsorted),
                newId);
        }
        catch (SqlException ex) when (IsDuplicateKey(ex))
        {
            throw DuplicateName();
        }
        catch (SqlException ex) when (ex.Number is 50001 or 50002 or 50003)
        {
            throw ex.Number == 50002
                ? AppException.NotFound(ex.Message)
                : AppException.BadRequest(ex.Message);
        }

        return await GetByIdAsync((int)newId.Value, includeInactive: true);
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        var category = await db.MaterialCategories.FirstOrDefaultAsync(c => c.CategoryId == id)
                       ?? throw AppException.NotFound("Category not found.");

        var nameEn = request.NameEn.Trim();
        await EnsureNameIsUniqueAsync(category.ParentId, nameEn, excludeId: id);

        if (category.IsActive && !request.IsActive)
            await EnsureNoActiveChildrenAsync(id);

        if (!category.IsActive && request.IsActive && category.ParentId is int parentId)
        {
            var parentIsActive = await db.MaterialCategories
                .AnyAsync(c => c.CategoryId == parentId && c.IsActive);

            if (!parentIsActive)
                throw AppException.Conflict("A category cannot be activated while its parent is inactive.");
        }

        category.NameEn = nameEn;
        category.NameUr = NormalizeOptional(request.NameUr);
        category.DefaultUnit = request.DefaultUnit;
        category.IsUnsorted = request.IsUnsorted;
        category.IsActive = request.IsActive;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            throw DuplicateName();
        }

        return ToDto(category);
    }

    public async Task<CategoryDto> MoveAsync(int id, MoveCategoryRequest request)
    {
        var category = await db.MaterialCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == id)
            ?? throw AppException.NotFound("Category not found.");

        if (category.ParentId == request.NewParentId)
            return ToDto(category);

        if (request.NewParentId is int newParentId)
        {
            if (newParentId == id)
                throw AppException.BadRequest("A category cannot be its own parent.");

            var newParent = await db.MaterialCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == newParentId)
                ?? throw AppException.NotFound("New parent category not found.");

            if (!newParent.IsActive)
                throw AppException.Conflict("A category cannot be moved under an inactive parent.");

            if (newParent.Path.StartsWith(category.Path, StringComparison.Ordinal))
                throw AppException.BadRequest("A category cannot be moved under one of its own subcategories.");
        }

        await EnsureNameIsUniqueAsync(request.NewParentId, category.NameEn, excludeId: id);

        try
        {
            // Path and Depth of the whole subtree are rewritten by the stored procedure.
            await db.Database.ExecuteSqlRawAsync(
                "EXEC dbo.usp_MoveCategory @CategoryId, @NewParentId",
                new SqlParameter("@CategoryId", id),
                new SqlParameter("@NewParentId", (object?)request.NewParentId ?? DBNull.Value));
        }
        catch (SqlException ex) when (ex.Number is 50400 or 50401)
        {
            throw AppException.NotFound(ex.Message);
        }
        catch (SqlException ex) when (ex.Number == 50402)
        {
            throw AppException.BadRequest(ex.Message);
        }

        return await GetByIdAsync(id, includeInactive: true);
    }

    public async Task DeactivateAsync(int id)
    {
        var category = await db.MaterialCategories.FirstOrDefaultAsync(c => c.CategoryId == id)
                       ?? throw AppException.NotFound("Category not found.");

        if (!category.IsActive)
            return;

        await EnsureNoActiveChildrenAsync(id);

        category.IsActive = false;
        await db.SaveChangesAsync();
    }

    public async Task DeactivateByNameAsync(string nameEn, int? parentId)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
            throw AppException.BadRequest("Category name is required.");

        var name = nameEn.Trim();

        var matches = await db.MaterialCategories
            .AsNoTracking()
            .Where(c => c.IsActive && c.NameEn == name && (parentId == null || c.ParentId == parentId))
            .Select(c => c.CategoryId)
            .ToListAsync();

        if (matches.Count == 0)
        {
            var alreadyInactive = await db.MaterialCategories.AnyAsync(c =>
                !c.IsActive && c.NameEn == name && (parentId == null || c.ParentId == parentId));

            throw AppException.NotFound(alreadyInactive
                ? "This category is already inactive."
                : "No category found with this name.");
        }

        if (matches.Count > 1)
            throw AppException.Conflict(
                $"More than one category is named '{name}' (ids: {string.Join(", ", matches)}). " +
                "Specify parentId, or deactivate by id instead.");

        await DeactivateAsync(matches[0]);
    }
    public async Task<List<CategoryDto>> SearchAsync(string name, bool includeInactive)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw AppException.BadRequest("Search text is required.");

        var text = name.Trim();

        var categories = await db.MaterialCategories
            .AsNoTracking()
            .Where(c => (includeInactive || c.IsActive) &&
                        (c.NameEn.Contains(text) || (c.NameUr != null && c.NameUr.Contains(text))))
            .OrderBy(c => c.Depth)
            .ThenBy(c => c.NameEn)
            .Take(50)
            .ToListAsync();

        return categories.Select(ToDto).ToList();
    }
    private async Task EnsureNameIsUniqueAsync(int? parentId, string nameEn, int? excludeId)
    {
        var exists = await db.MaterialCategories.AnyAsync(c =>
            c.ParentId == parentId &&
            c.NameEn == nameEn &&
            (excludeId == null || c.CategoryId != excludeId));

        if (exists)
            throw DuplicateName();
    }

    private async Task EnsureNoActiveChildrenAsync(int id)
    {
        var hasActiveChildren = await db.MaterialCategories
            .AnyAsync(c => c.ParentId == id && c.IsActive);

        if (hasActiveChildren)
            throw AppException.Conflict("Deactivate or move the active subcategories first.");
    }

    private static AppException DuplicateName()
        => AppException.Conflict("A category with this name already exists under the same parent.");

    private static bool IsDuplicateKey(Exception ex)
        => (ex as SqlException ?? ex.InnerException as SqlException)?.Number is 2601 or 2627;

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static CategoryDto ToDto(MaterialCategory c) => new()
    {
        CategoryId = c.CategoryId,
        ParentId = c.ParentId,
        Depth = c.Depth,
        NameEn = c.NameEn,
        NameUr = c.NameUr,
        DefaultUnit = c.DefaultUnit,
        IsUnsorted = c.IsUnsorted,
        IsActive = c.IsActive
    };

    private static CategoryTreeDto ToTree(MaterialCategory c) => new()
    {
        CategoryId = c.CategoryId,
        ParentId = c.ParentId,
        Depth = c.Depth,
        NameEn = c.NameEn,
        NameUr = c.NameUr,
        DefaultUnit = c.DefaultUnit,
        IsUnsorted = c.IsUnsorted,
        IsActive = c.IsActive
    };
}