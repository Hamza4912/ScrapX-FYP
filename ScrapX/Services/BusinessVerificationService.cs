using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using ScrapX.Common;
using ScrapX.Data;
using ScrapX.Data.Entities;
using ScrapX.DTOs;
using ScrapX.Helpers;

namespace ScrapX.Services;

public interface IBusinessVerificationService
{
    Task<BusinessProfileDto> GetMineAsync(int userId);
    Task<BusinessProfileDto> CreateAsync(int userId, CreateBusinessProfileRequest request);
    Task<BusinessProfileDto> UpdateAsync(int userId, UpdateBusinessProfileRequest request);
    Task<List<VerificationQueueItemDto>> GetQueueAsync(string status);
    Task<VerificationQueueItemDto> ReviewAsync(int adminUserId, int businessId, ReviewVerificationRequest request);
    Task<BusinessPhotoDto> AddPhotoAsync(int userId, IFormFile file, CancellationToken cancellationToken);
    Task<List<PinnedCategoryDto>> GetPinnedCategoriesAsync(int userId);
    Task<List<PinnedCategoryDto>> SetPinnedCategoriesAsync(int userId, SetPinnedCategoriesRequest request);
}

public class BusinessVerificationService(
    ScrapXContext db,
    IPhotoStorage photoStorage) : IBusinessVerificationService
{
    private static readonly string[] BusinessTypes = [Roles.Shop, Roles.Yard, Roles.LargeYard];
    private static readonly string[] VerificationStatuses = ["Pending", "Approved", "Rejected", "Revoked"];

    public async Task<BusinessProfileDto> GetMineAsync(int userId)
    {
        var business = await GetOwnedBusinessAsync(userId);
        return ToDto(business);
    }

    public async Task<BusinessProfileDto> CreateAsync(int userId, CreateBusinessProfileRequest request)
    {
        ValidateRequest(request);

        var user = await db.AppUsers.FindAsync(userId)
                   ?? throw AppException.NotFound("User not found.");

        if (!BusinessTypes.Contains(user.UserRole, StringComparer.Ordinal))
            throw AppException.Forbidden("Only shop and yard accounts can create a business profile.");

        if (!BusinessTypes.Contains(request.BusinessType, StringComparer.Ordinal))
            throw AppException.BadRequest("Business type must be Shop, Yard, or LargeYard.");

        if (!string.Equals(user.UserRole, request.BusinessType, StringComparison.Ordinal))
            throw AppException.BadRequest("Business type must match the account role.");

        if (await db.BusinessProfiles.AnyAsync(b => b.UserId == userId))
            throw AppException.Conflict("A business profile already exists for this account.");

        var business = new BusinessProfile
        {
            UserId = userId,
            BusinessType = request.BusinessType,
            BusinessName = request.BusinessName.Trim(),
            OwnerName = NormalizeOptional(request.OwnerName),
            ContactPhone = NormalizePhone(request.ContactPhone),
            Address = request.Address.Trim(),
            Location = CreatePoint(request.Latitude, request.Longitude),
            CapacityKg = request.CapacityKg,
            AcceptingRequests = false,
            VerificationStatus = "Pending"
        };

        db.BusinessProfiles.Add(business);
        await db.SaveChangesAsync();
        return ToDto(business);
    }

    public async Task<BusinessProfileDto> UpdateAsync(int userId, UpdateBusinessProfileRequest request)
    {
        ValidateRequest(request);

        var business = await GetOwnedBusinessAsync(userId);
        var user = await db.AppUsers.FindAsync(userId)
                   ?? throw AppException.NotFound("User not found.");

        if (!string.Equals(user.UserRole, request.BusinessType, StringComparison.Ordinal))
            throw AppException.BadRequest("Business type must match the account role.");

        business.BusinessType = request.BusinessType;
        business.BusinessName = request.BusinessName.Trim();
        business.OwnerName = NormalizeOptional(request.OwnerName);
        business.ContactPhone = NormalizePhone(request.ContactPhone);
        business.Address = request.Address.Trim();
        business.Location = CreatePoint(request.Latitude, request.Longitude);
        business.CapacityKg = request.CapacityKg;
        business.VerificationStatus = "Pending";
        business.AcceptingRequests = false;

        await db.SaveChangesAsync();
        return ToDto(business);
    }

    public async Task<List<VerificationQueueItemDto>> GetQueueAsync(string status)
    {
        status = string.IsNullOrWhiteSpace(status) ? "Pending" : status.Trim();
        if (!VerificationStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            throw AppException.BadRequest("Invalid verification status.");

        var businesses = await db.BusinessProfiles
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.BusinessPhotos)
            .Where(b => b.VerificationStatus == status)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync();

        return businesses.Select(ToQueueDto).ToList();
    }

    public async Task<VerificationQueueItemDto> ReviewAsync(
        int adminUserId,
        int businessId,
        ReviewVerificationRequest request)
    {
        var outcome = request.Outcome.Trim();
        var business = await db.BusinessProfiles
            .Include(b => b.User)
            .Include(b => b.BusinessPhotos)
            .FirstOrDefaultAsync(b => b.BusinessId == businessId)
            ?? throw AppException.NotFound("Business profile not found.");

        if (!string.Equals(business.VerificationStatus, "Pending", StringComparison.Ordinal))
            throw AppException.Conflict("Only pending business profiles can be reviewed.");

        if (outcome == "Rejected" && string.IsNullOrWhiteSpace(request.Reason))
            throw AppException.BadRequest("A rejection reason is required.");

        business.VerificationStatus = outcome;
        business.AcceptingRequests = outcome == "Approved";
        db.VerificationRecords.Add(new VerificationRecord
        {
            BusinessId = businessId,
            VisitedByUserId = adminUserId,
            VisitDate = request.VisitDate,
            Outcome = outcome,
            Notes = NormalizeOptional(request.Notes),
            Reason = NormalizeOptional(request.Reason)
        });

        await db.SaveChangesAsync();
        return ToQueueDto(business);
    }

    public async Task<BusinessPhotoDto> AddPhotoAsync(
        int userId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            throw AppException.BadRequest("A non-empty image file is required.");

        if (file.Length > 10 * 1024 * 1024)
            throw AppException.BadRequest("Business photos must not exceed 10 MB.");

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            throw AppException.BadRequest("Only JPEG, PNG, and WebP images are supported.");

        var business = await GetOwnedBusinessAsync(userId);
        var photoUrl = await photoStorage.UploadBusinessPhotoAsync(business.BusinessId, file, cancellationToken);
        var photo = new BusinessPhoto
        {
            BusinessId = business.BusinessId,
            PhotoUrl = photoUrl
        };

        db.BusinessPhotos.Add(photo);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(photo);
    }

    public async Task<List<PinnedCategoryDto>> GetPinnedCategoriesAsync(int userId)
    {
        var business = await db.BusinessProfiles
            .Include(b => b.BusinessPinnedMaterials).ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(b => b.UserId == userId)
            ?? throw AppException.NotFound("Business profile not found.");

        return business.BusinessPinnedMaterials.OrderBy(p => p.SortOrder)
            .Select(ToPinnedDto).ToList();
    }

    public async Task<List<PinnedCategoryDto>> SetPinnedCategoriesAsync(
        int userId,
        SetPinnedCategoriesRequest request)
    {
        var business = await db.BusinessProfiles
            .Include(b => b.BusinessPinnedMaterials)
            .FirstOrDefaultAsync(b => b.UserId == userId)
            ?? throw AppException.NotFound("Business profile not found.");

        var categoryIds = request.CategoryIds.Distinct().ToList();
        if (categoryIds.Count > 20)
            throw AppException.BadRequest("A business can pin at most 20 categories.");

        var activeIds = await db.MaterialCategories
            .Where(c => categoryIds.Contains(c.CategoryId) && c.IsActive)
            .Select(c => c.CategoryId).ToListAsync();
        if (activeIds.Count != categoryIds.Count)
            throw AppException.BadRequest("All pinned categories must be active and exist.");

        db.BusinessPinnedMaterials.RemoveRange(business.BusinessPinnedMaterials);
        business.BusinessPinnedMaterials.Clear();
        foreach (var categoryId in categoryIds.Select((id, index) => (id, index)))
            business.BusinessPinnedMaterials.Add(new BusinessPinnedMaterial
            {
                BusinessId = business.BusinessId,
                CategoryId = categoryId.id,
                SortOrder = categoryId.index
            });

        await db.SaveChangesAsync();
        return await GetPinnedCategoriesAsync(userId);
    }

    private async Task<BusinessProfile> GetOwnedBusinessAsync(int userId)
        => await db.BusinessProfiles
            .Include(b => b.BusinessPhotos)
            .FirstOrDefaultAsync(b => b.UserId == userId)
           ?? throw AppException.NotFound("Business profile not found.");

    private static void ValidateRequest(CreateBusinessProfileRequest request)
    {
        if (!BusinessTypes.Contains(request.BusinessType, StringComparer.Ordinal))
            throw AppException.BadRequest("Business type must be Shop, Yard, or LargeYard.");

        if (!PhoneHelper.TryNormalize(request.ContactPhone, out _))
            throw AppException.BadRequest("Invalid business phone number. Expected format: 03XXXXXXXXX.");

        if (!double.IsFinite(request.Latitude) || !double.IsFinite(request.Longitude))
            throw AppException.BadRequest("A valid business location is required.");
    }

    private static Point CreatePoint(double latitude, double longitude)
        => new(new Coordinate(longitude, latitude)) { SRID = 4326 };

    private static string NormalizePhone(string input)
    {
        PhoneHelper.TryNormalize(input, out var phone);
        return phone;
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static BusinessProfileDto ToDto(BusinessProfile business)
    {
        var coordinate = business.Location.Coordinate;
        return new BusinessProfileDto
        {
            BusinessId = business.BusinessId,
            UserId = business.UserId,
            BusinessType = business.BusinessType,
            BusinessName = business.BusinessName,
            OwnerName = business.OwnerName,
            ContactPhone = business.ContactPhone,
            Address = business.Address,
            Latitude = coordinate.Y,
            Longitude = coordinate.X,
            CapacityKg = business.CapacityKg,
            AcceptingRequests = business.AcceptingRequests,
            VerificationStatus = business.VerificationStatus,
            CreatedAt = business.CreatedAt,
            Photos = business.BusinessPhotos.Select(ToDto).ToList()
        };
    }

    private static VerificationQueueItemDto ToQueueDto(BusinessProfile business)
    {
        var dto = ToDto(business);
        return new VerificationQueueItemDto
        {
            BusinessId = dto.BusinessId,
            UserId = dto.UserId,
            BusinessType = dto.BusinessType,
            BusinessName = dto.BusinessName,
            OwnerName = dto.OwnerName,
            ContactPhone = dto.ContactPhone,
            Address = dto.Address,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            CapacityKg = dto.CapacityKg,
            AcceptingRequests = dto.AcceptingRequests,
            VerificationStatus = dto.VerificationStatus,
            CreatedAt = dto.CreatedAt,
            Photos = dto.Photos,
            UserPhone = business.User.Phone,
            UserStatus = business.User.Status
        };
    }

    private static BusinessPhotoDto ToDto(BusinessPhoto photo) => new()
    {
        PhotoId = photo.PhotoId,
        PhotoUrl = photo.PhotoUrl,
        UploadedAt = photo.UploadedAt
    };

    private static PinnedCategoryDto ToPinnedDto(BusinessPinnedMaterial pinned) => new()
    {
        CategoryId = pinned.CategoryId,
        NameEn = pinned.Category.NameEn,
        SortOrder = pinned.SortOrder
    };
}
