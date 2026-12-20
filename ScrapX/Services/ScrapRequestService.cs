using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using ScrapX.Common;
using ScrapX.Data;
using ScrapX.Data.Entities;
using ScrapX.DTOs;
using ScrapX.Helpers;

namespace ScrapX.Services;

public interface IScrapRequestService
{
    Task<ScrapRequestDto> CreateAsync(int customerId, CreateScrapRequestRequest request);
    Task<List<ScrapRequestDto>> GetMineAsync(int customerId);
    Task<ScrapRequestDto> GetByIdAsync(int userId, int requestId);
    Task<ScrapRequestDto> UpdateAsync(int customerId, int requestId, UpdateScrapRequestRequest request);
    Task<ScrapRequestImageDto> AddImageAsync(int customerId, int requestId, IFormFile file, CancellationToken cancellationToken);
    Task CancelAsync(int customerId, int requestId, CancelScrapRequestRequest request);
    Task<ScrapRequestDto> CompleteAsync(int userId, int requestId, CompleteScrapRequestRequest request);
    Task ReportIssueAsync(int customerId, int requestId, ReportScrapRequestIssueRequest request);
    Task<RatingDto> RateAsync(int customerId, int requestId, CreateRatingRequest request);
    Task<List<ScrapRequestDto>> GetNearbyAsync(int shopUserId);
    Task<RequestInterestDto> ShowInterestAsync(int shopUserId, int requestId, ShowInterestRequest request);
    Task<List<RequestInterestDto>> GetInterestsAsync(int customerId, int requestId);
    Task<ScrapRequestDto> AcceptInterestAsync(int customerId, int requestId, int interestId);
}

public class ScrapRequestService(
    ScrapXContext db,
    IPhotoStorage photoStorage) : IScrapRequestService
{
    private const string RequestEntityType = "Request";
    private const int DefaultRadiusMeters = 5000;
    private static readonly string[] OpenStatuses = ["Open", "Interested"];
    private static readonly string[] ImageContentTypes = ["image/jpeg", "image/png", "image/webp"];

    public async Task<ScrapRequestDto> CreateAsync(int customerId, CreateScrapRequestRequest request)
    {
        await EnsureCustomerAsync(customerId);
        ValidateRequest(request);
        await ValidateReferencesAsync(request.CategoryId, request.Items);

        var entity = new ScrapRequest
        {
            CustomerId = customerId,
            Description = request.Description.Trim(),
            CategoryId = request.CategoryId,
            EstimatedQuantity = request.EstimatedQuantity,
            Unit = NormalizeOptional(request.Unit),
            Location = CreatePoint(request.Latitude, request.Longitude),
            AreaLabel = NormalizeOptional(request.AreaLabel),
            ExactAddress = request.ExactAddress.Trim(),
            LandmarkNote = NormalizeOptional(request.LandmarkNote),
            PreferredPickup = NormalizeOptional(request.PreferredPickup),
            Status = "Open",
            ExpiresAt = DateTime.UtcNow.AddHours(request.ExpiresInHours)
        };

        foreach (var item in request.Items)
            entity.RequestItems.Add(ToEntity(item));

        db.ScrapRequests.Add(entity);
        await db.SaveChangesAsync();
        return ToDto(entity, includePrivate: true);
    }

    public async Task<List<ScrapRequestDto>> GetMineAsync(int customerId)
    {
        await EnsureCustomerAsync(customerId);

        var requests = await QueryRequests()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return requests.Select(r => ToDto(r, includePrivate: true)).ToList();
    }

    public async Task<ScrapRequestDto> GetByIdAsync(int userId, int requestId)
    {
        var request = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId)
            ?? throw AppException.NotFound("Scrap request not found.");

        var includePrivate = request.CustomerId == userId;
        if (!includePrivate)
        {
            var acceptedShop = request.AcceptedBusiness?.UserId == userId;
            if (acceptedShop)
            {
                includePrivate = true;
            }
            else
            {
                await EnsureEligibleShopAsync(userId, request);
            }
        }

        return ToDto(request, includePrivate);
    }

    public async Task<ScrapRequestDto> UpdateAsync(
        int customerId,
        int requestId,
        UpdateScrapRequestRequest request)
    {
        await EnsureCustomerAsync(customerId);
        ValidateRequest(request);
        await ValidateReferencesAsync(request.CategoryId, request.Items);

        var entity = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId && r.CustomerId == customerId)
            ?? throw AppException.NotFound("Scrap request not found.");

        if (entity.Status != "Open" || entity.RequestInterests.Count != 0)
            throw AppException.Conflict("Only an open request without shop interests can be updated.");

        var fromStatus = entity.Status;
        entity.Description = request.Description.Trim();
        entity.CategoryId = request.CategoryId;
        entity.EstimatedQuantity = request.EstimatedQuantity;
        entity.Unit = NormalizeOptional(request.Unit);
        entity.Location = CreatePoint(request.Latitude, request.Longitude);
        entity.AreaLabel = NormalizeOptional(request.AreaLabel);
        entity.ExactAddress = request.ExactAddress.Trim();
        entity.LandmarkNote = NormalizeOptional(request.LandmarkNote);
        entity.PreferredPickup = NormalizeOptional(request.PreferredPickup);
        entity.ExpiresAt = DateTime.UtcNow.AddHours(request.ExpiresInHours);

        db.RequestItems.RemoveRange(entity.RequestItems);
        entity.RequestItems.Clear();
        foreach (var item in request.Items)
            entity.RequestItems.Add(ToEntity(item));

        await db.SaveChangesAsync();
        return ToDto(entity, includePrivate: true);
    }

    public async Task<ScrapRequestImageDto> AddImageAsync(
        int customerId,
        int requestId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await EnsureCustomerAsync(customerId);
        ValidateImage(file);

        var request = await db.ScrapRequests
            .Include(r => r.ScrapRequestImages)
            .FirstOrDefaultAsync(r => r.RequestId == requestId && r.CustomerId == customerId, cancellationToken)
            ?? throw AppException.NotFound("Scrap request not found.");

        if (request.Status != "Open")
            throw AppException.Conflict("Images can only be added while the request is open.");

        if (request.ScrapRequestImages.Count >= 10)
            throw AppException.Conflict("A request can contain at most 10 images.");

        var imageUrl = await photoStorage.UploadAsync($"requests/{requestId}", file, cancellationToken);
        var image = new ScrapRequestImage
        {
            RequestId = requestId,
            ImageUrl = imageUrl,
            SortOrder = (byte)request.ScrapRequestImages.Count
        };

        db.ScrapRequestImages.Add(image);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(image);
    }

    public async Task CancelAsync(int customerId, int requestId, CancelScrapRequestRequest request)
    {
        await EnsureCustomerAsync(customerId);

        var entity = await db.ScrapRequests
            .Include(r => r.RequestInterests)
            .FirstOrDefaultAsync(r => r.RequestId == requestId && r.CustomerId == customerId)
            ?? throw AppException.NotFound("Scrap request not found.");

        if (!OpenStatuses.Contains(entity.Status) && entity.Status != "Accepted")
            throw AppException.Conflict("This request can no longer be cancelled.");

        var fromStatus = entity.Status;
        entity.Status = "Cancelled";
        entity.CancelReason = request.Reason.Trim();
        foreach (var interest in entity.RequestInterests.Where(i => i.Status == "Active"))
            interest.Status = "Closed";

        AddHistory(entity.RequestId, fromStatus, "Cancelled", customerId, request.Reason);
        await db.SaveChangesAsync();
    }

    public async Task<ScrapRequestDto> CompleteAsync(
        int userId,
        int requestId,
        CompleteScrapRequestRequest request)
    {
        var entity = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId)
            ?? throw AppException.NotFound("Scrap request not found.");

        var isCustomer = entity.CustomerId == userId;
        var isAcceptedShop = entity.AcceptedBusiness?.UserId == userId;
        if (!isCustomer && !isAcceptedShop)
            throw AppException.Forbidden("Only the customer or accepted shop can complete this request.");

        if (entity.Status != "Accepted")
            throw AppException.Conflict("Only an accepted request can be completed.");

        entity.Status = "Completed";
        entity.CompletedAt = DateTime.UtcNow;
        AddHistory(requestId, "Accepted", "Completed", userId, request.Note);
        await db.SaveChangesAsync();
        return ToDto(entity, includePrivate: isCustomer || isAcceptedShop);
    }

    public async Task ReportIssueAsync(
        int customerId,
        int requestId,
        ReportScrapRequestIssueRequest request)
    {
        var entity = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId && r.CustomerId == customerId)
            ?? throw AppException.NotFound("Scrap request not found.");

        if (entity.Status != "Accepted" || entity.AcceptedBusinessId is null)
            throw AppException.Conflict("Only an accepted request can have a shop issue reported.");

        db.Reports.Add(new Report
        {
            ReporterUserId = customerId,
            TargetType = "Business",
            TargetId = entity.AcceptedBusinessId.Value,
            Reason = $"{request.ReasonCode}: {request.Description.Trim()}",
            Status = "New"
        });

        entity.Status = "Disputed";
        foreach (var interest in entity.RequestInterests.Where(i => i.Status == "Active"))
            interest.Status = "Closed";

        AddHistory(requestId, "Accepted", "Disputed", customerId, request.Description);
        await db.SaveChangesAsync();
    }

    public async Task<RatingDto> RateAsync(int customerId, int requestId, CreateRatingRequest request)
    {
        var entity = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId && r.CustomerId == customerId)
            ?? throw AppException.NotFound("Scrap request not found.");

        if (entity.Status != "Completed" || entity.AcceptedBusinessId is null)
            throw AppException.Conflict("A shop can only be rated after a completed pickup.");

        if (await db.Ratings.AnyAsync(r => r.RequestId == requestId))
            throw AppException.Conflict("This request has already been rated.");

        var rating = new Rating
        {
            RequestId = requestId,
            CustomerId = customerId,
            BusinessId = entity.AcceptedBusinessId.Value,
            Stars = request.Stars,
            Comment = NormalizeOptional(request.Comment)
        };

        db.Ratings.Add(rating);
        await db.SaveChangesAsync();

        var aggregates = await db.Ratings
            .Where(r => r.BusinessId == rating.BusinessId && !r.IsRemoved)
            .GroupBy(r => r.BusinessId)
            .Select(g => new { Average = g.Average(r => (decimal)r.Stars), Count = g.Count() })
            .SingleAsync();

        var business = await db.BusinessProfiles.FindAsync(rating.BusinessId)
                       ?? throw AppException.NotFound("Business profile not found.");
        business.AverageRating = aggregates.Average;
        business.RatingCount = aggregates.Count;
        await db.SaveChangesAsync();

        return ToDto(rating);
    }

    public async Task<List<ScrapRequestDto>> GetNearbyAsync(int shopUserId)
    {
        var shop = await GetEligibleShopAsync(shopUserId);
        var radiusMeters = await GetRadiusMetersAsync();
        var now = DateTime.UtcNow;

        var requests = await QueryRequests()
            .Where(r => OpenStatuses.Contains(r.Status) && r.ExpiresAt > now)
            .Where(r => r.Location.Distance(shop.Location) <= radiusMeters)
            .Select(r => new
            {
                Request = r,
                DistanceKm = r.Location.Distance(shop.Location) / 1000.0
            })
            .OrderBy(r => r.DistanceKm)
            .ThenByDescending(r => r.Request.CreatedAt)
            .ToListAsync();

        return requests.Select(r => ToDto(r.Request, includePrivate: false, r.DistanceKm)).ToList();
    }

    public async Task<RequestInterestDto> ShowInterestAsync(
        int shopUserId,
        int requestId,
        ShowInterestRequest request)
    {
        var shop = await GetEligibleShopAsync(shopUserId);
        var entity = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId)
            ?? throw AppException.NotFound("Scrap request not found.");

        if (!OpenStatuses.Contains(entity.Status) || entity.ExpiresAt <= DateTime.UtcNow)
            throw AppException.Conflict("This request is not available for interest.");

        var radiusMeters = await GetRadiusMetersAsync();
        var distanceMeters = await db.ScrapRequests
            .Where(r => r.RequestId == requestId)
            .Select(r => r.Location.Distance(shop.Location))
            .SingleAsync();

        if (distanceMeters > radiusMeters)
            throw AppException.Conflict("This request is outside the matching radius.");

        if (await db.RequestInterests.AnyAsync(i => i.RequestId == requestId && i.ShopId == shop.BusinessId))
            throw AppException.Conflict("This shop has already shown interest in the request.");

        if (request.EstimatedRate is <= 0)
            throw AppException.BadRequest("Estimated rate must be greater than zero.");

        if (request.ExpectedArrival <= DateTime.UtcNow)
            throw AppException.BadRequest("Expected arrival must be in the future.");

        var interest = new RequestInterest
        {
            RequestId = requestId,
            ShopId = shop.BusinessId,
            EstimatedRate = request.EstimatedRate,
            Note = NormalizeOptional(request.Note),
            ExpectedArrival = request.ExpectedArrival,
            Status = "Active"
        };

        var fromStatus = entity.Status;
        if (entity.Status == "Open")
            entity.Status = "Interested";

        db.RequestInterests.Add(interest);
        if (fromStatus != entity.Status)
            AddHistory(requestId, fromStatus, entity.Status, shopUserId, "A shop showed interest.");

        await db.SaveChangesAsync();
        await db.Entry(interest).Reference(i => i.Shop).LoadAsync();
        return ToInterestDto(interest, entity, includePhone: false, distanceMeters / 1000.0);
    }

    public async Task<List<RequestInterestDto>> GetInterestsAsync(int customerId, int requestId)
    {
        var entity = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId && r.CustomerId == customerId)
            ?? throw AppException.NotFound("Scrap request not found.");

        return entity.RequestInterests
            .OrderByDescending(i => i.Status == "Active")
            .ThenBy(i => i.EstimatedRate)
            .Select(i => ToInterestDto(i, entity, includePhone: entity.AcceptedBusinessId == i.ShopId, null))
            .ToList();
    }

    public async Task<ScrapRequestDto> AcceptInterestAsync(int customerId, int requestId, int interestId)
    {
        var entity = await QueryRequests()
            .FirstOrDefaultAsync(r => r.RequestId == requestId && r.CustomerId == customerId)
            ?? throw AppException.NotFound("Scrap request not found.");

        if (!OpenStatuses.Contains(entity.Status))
            throw AppException.Conflict("Only an open or interested request can accept a shop.");

        var selected = entity.RequestInterests.FirstOrDefault(i => i.InterestId == interestId)
                       ?? throw AppException.NotFound("Shop interest not found.");

        if (selected.Status != "Active")
            throw AppException.Conflict("This shop interest is no longer active.");

        var fromStatus = entity.Status;
        entity.Status = "Accepted";
        entity.AcceptedBusinessId = selected.ShopId;
        entity.AcceptedAt = DateTime.UtcNow;
        selected.Status = "Accepted";

        foreach (var interest in entity.RequestInterests.Where(i => i.InterestId != interestId && i.Status == "Active"))
            interest.Status = "Closed";

        AddHistory(requestId, fromStatus, "Accepted", customerId, "Customer accepted a shop.");
        await db.SaveChangesAsync();
        return ToDto(entity, includePrivate: true);
    }

    private IQueryable<ScrapRequest> QueryRequests()
        => db.ScrapRequests
            .Include(r => r.Category)
            .Include(r => r.RequestItems).ThenInclude(i => i.Category)
            .Include(r => r.RequestItems).ThenInclude(i => i.Item)
            .Include(r => r.ScrapRequestImages)
            .Include(r => r.RequestInterests).ThenInclude(i => i.Shop).ThenInclude(s => s.User)
            .Include(r => r.AcceptedBusiness)
            .Include(r => r.Rating);

    private async Task<AppUser> EnsureCustomerAsync(int userId)
    {
        var user = await db.AppUsers.FindAsync(userId)
                   ?? throw AppException.NotFound("User not found.");
        if (user.UserRole != Roles.Customer)
            throw AppException.Forbidden("Only customer accounts can perform this action.");
        if (user.Status != "Active")
            throw AppException.Forbidden("This account is not active.");
        return user;
    }

    private async Task<BusinessProfile> GetEligibleShopAsync(int userId)
    {
        var shop = await db.BusinessProfiles
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.UserId == userId)
            ?? throw AppException.NotFound("Business profile not found.");

        if (shop.BusinessType != Roles.Shop || shop.VerificationStatus != "Approved" || !shop.AcceptingRequests || shop.User.Status != "Active")
            throw AppException.Forbidden("Only approved, active shops accepting requests can access customer requests.");
        return shop;
    }

    private async Task EnsureEligibleShopAsync(int userId, ScrapRequest request)
    {
        var shop = await GetEligibleShopAsync(userId);
        if (!OpenStatuses.Contains(request.Status) || request.ExpiresAt <= DateTime.UtcNow)
            throw AppException.Forbidden("This request is not available.");

        var distance = await db.ScrapRequests
            .Where(r => r.RequestId == request.RequestId)
            .Select(r => r.Location.Distance(shop.Location))
            .SingleAsync();
        if (distance > await GetRadiusMetersAsync())
            throw AppException.Forbidden("This request is outside the matching radius.");
    }

    private async Task<int> GetRadiusMetersAsync()
    {
        var value = await db.SystemSettings
            .Where(s => s.SettingKey == "MatchingRadiusMeters")
            .Select(s => s.SettingValue)
            .FirstOrDefaultAsync();
        return int.TryParse(value, out var radius) && radius > 0 ? radius : DefaultRadiusMeters;
    }

    private async Task ValidateReferencesAsync(int? categoryId, IEnumerable<ScrapRequestItemRequest> items)
    {
        if (categoryId is int category && !await db.MaterialCategories.AnyAsync(c => c.CategoryId == category && c.IsActive))
            throw AppException.BadRequest("The selected category does not exist or is inactive.");

        foreach (var item in items)
        {
            if (item.ItemId is null && item.CategoryId is null)
                throw AppException.BadRequest("Each request item must specify a household item or material category.");

            if (item.ItemId is int itemId && !await db.HouseholdItems.AnyAsync(i => i.ItemId == itemId && i.IsActive))
                throw AppException.BadRequest("The selected household item does not exist or is inactive.");

            if (item.CategoryId is int itemCategory && !await db.MaterialCategories.AnyAsync(c => c.CategoryId == itemCategory && c.IsActive))
                throw AppException.BadRequest("A selected item category does not exist or is inactive.");
        }
    }

    private static void ValidateRequest(CreateScrapRequestRequest request)
    {
        if (!double.IsFinite(request.Latitude) || !double.IsFinite(request.Longitude))
            throw AppException.BadRequest("A valid pickup location is required.");
        if (request.Items.Count == 0 && request.CategoryId is null)
            throw AppException.BadRequest("Select a material category or add at least one request item.");
        if (request.EstimatedQuantity.HasValue && string.IsNullOrWhiteSpace(request.Unit))
            throw AppException.BadRequest("A unit is required when estimated quantity is provided.");
    }

    private static RequestItem ToEntity(ScrapRequestItemRequest item) => new()
    {
        ItemId = item.ItemId,
        CategoryId = item.CategoryId,
        Quantity = item.Quantity,
        Unit = NormalizeOptional(item.Unit)
    };

    private static Point CreatePoint(double latitude, double longitude)
        => new(new Coordinate(longitude, latitude)) { SRID = 4326 };

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private void AddHistory(int requestId, string? from, string to, int? changedBy, string? reason)
        => db.StatusHistories.Add(new StatusHistory
        {
            EntityType = RequestEntityType,
            EntityId = requestId,
            FromStatus = from,
            ToStatus = to,
            ChangedByUserId = changedBy,
            Reason = NormalizeOptional(reason)
        });

    private static ScrapRequestDto ToDto(ScrapRequest request, bool includePrivate, double? distanceKm = null)
    {
        var coordinate = request.Location.Coordinate;
        return new ScrapRequestDto
        {
            RequestId = request.RequestId,
            CustomerId = request.CustomerId,
            Description = request.Description,
            CategoryId = request.CategoryId,
            CategoryNameEn = request.Category?.NameEn,
            EstimatedQuantity = request.EstimatedQuantity,
            Unit = request.Unit,
            AreaLabel = request.AreaLabel,
            ExactAddress = includePrivate ? request.ExactAddress : null,
            LandmarkNote = includePrivate ? request.LandmarkNote : null,
            PreferredPickup = request.PreferredPickup,
            Status = request.Status,
            AcceptedBusinessId = request.AcceptedBusinessId,
            CreatedAt = request.CreatedAt,
            ExpiresAt = request.ExpiresAt,
            AcceptedAt = request.AcceptedAt,
            CompletedAt = request.CompletedAt,
            Latitude = includePrivate ? coordinate.Y : null,
            Longitude = includePrivate ? coordinate.X : null,
            DistanceKm = distanceKm,
            Items = request.RequestItems.Select(i => new ScrapRequestItemDto
            {
                RequestItemId = i.RequestItemId,
                ItemId = i.ItemId,
                ItemNameEn = i.Item?.NameEn,
                CategoryId = i.CategoryId,
                CategoryNameEn = i.Category?.NameEn,
                Quantity = i.Quantity,
                Unit = i.Unit
            }).ToList(),
            Images = request.ScrapRequestImages.OrderBy(i => i.SortOrder).Select(ToDto).ToList()
        };
    }

    private static RequestInterestDto ToInterestDto(
        RequestInterest interest,
        ScrapRequest request,
        bool includePhone,
        double? distanceKm)
        => new()
        {
            InterestId = interest.InterestId,
            RequestId = interest.RequestId,
            ShopId = interest.ShopId,
            ShopName = interest.Shop.BusinessName,
            ShopPhone = includePhone ? interest.Shop.ContactPhone : null,
            EstimatedRate = interest.EstimatedRate,
            EstimatedAmount = interest.EstimatedRate.HasValue && request.EstimatedQuantity.HasValue
                ? interest.EstimatedRate.Value * request.EstimatedQuantity.Value
                : null,
            Note = interest.Note,
            ExpectedArrival = interest.ExpectedArrival,
            Status = interest.Status,
            AverageRating = interest.Shop.AverageRating,
            RatingCount = interest.Shop.RatingCount,
            DistanceKm = distanceKm,
            CreatedAt = interest.CreatedAt
        };

    private static ScrapRequestImageDto ToDto(ScrapRequestImage image) => new()
    {
        ImageId = image.ImageId,
        ImageUrl = image.ImageUrl,
        SortOrder = image.SortOrder,
        UploadedAt = image.UploadedAt
    };

    private static RatingDto ToDto(Rating rating) => new()
    {
        RatingId = rating.RatingId,
        RequestId = rating.RequestId,
        BusinessId = rating.BusinessId,
        Stars = rating.Stars,
        Comment = rating.Comment,
        CreatedAt = rating.CreatedAt
    };

    private static void ValidateImage(IFormFile file)
    {
        if (file is null || file.Length == 0)
            throw AppException.BadRequest("A non-empty image file is required.");
        if (file.Length > 10 * 1024 * 1024)
            throw AppException.BadRequest("Request images must not exceed 10 MB.");
        if (!ImageContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            throw AppException.BadRequest("Only JPEG, PNG, and WebP images are supported.");
    }
}
