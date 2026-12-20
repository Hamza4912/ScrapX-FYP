using System.ComponentModel.DataAnnotations;

namespace ScrapX.DTOs;

public class ScrapRequestItemRequest
{
    public int? ItemId { get; set; }
    public int? CategoryId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal? Quantity { get; set; }

    [StringLength(10)]
    [RegularExpression("^(kg|mann|ton|piece)$", ErrorMessage = "Unit must be kg, mann, ton, or piece.")]
    public string? Unit { get; set; }
}

public class CreateScrapRequestRequest
{
    [Required, StringLength(500, MinimumLength = 5)]
    public string Description { get; set; } = "";

    public int? CategoryId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal? EstimatedQuantity { get; set; }

    [StringLength(10)]
    [RegularExpression("^(kg|mann|ton|piece)$", ErrorMessage = "Unit must be kg, mann, ton, or piece.")]
    public string? Unit { get; set; }

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }

    [StringLength(150)]
    public string? AreaLabel { get; set; }

    [Required, StringLength(300, MinimumLength = 5)]
    public string ExactAddress { get; set; } = "";

    [StringLength(200)]
    public string? LandmarkNote { get; set; }

    [StringLength(100)]
    public string? PreferredPickup { get; set; }

    [Range(1, 168)]
    public int ExpiresInHours { get; set; } = 48;

    public List<ScrapRequestItemRequest> Items { get; set; } = [];
}

public class UpdateScrapRequestRequest : CreateScrapRequestRequest
{
}

public class CancelScrapRequestRequest
{
    [Required, RegularExpression("^(CustomerChangedMind|FoundAnotherBuyer|IncorrectDetails|ShopNoShow|ShopLate|Other)$")]
    public string ReasonCode { get; set; } = "Other";

    [Required, StringLength(200, MinimumLength = 3)]
    public string Reason { get; set; } = "";
}

public class CompleteScrapRequestRequest
{
    [StringLength(200)]
    public string? Note { get; set; }
}

public class ReportScrapRequestIssueRequest
{
    [Required, RegularExpression("^(ShopNoShow|ShopLate|ShopMisconduct|Other)$")]
    public string ReasonCode { get; set; } = "Other";

    [Required, StringLength(300, MinimumLength = 3)]
    public string Description { get; set; } = "";
}

public class CreateRatingRequest
{
    [Range(1, 5)]
    public byte Stars { get; set; }

    [StringLength(300)]
    public string? Comment { get; set; }
}

public class RatingDto
{
    public int RatingId { get; set; }
    public int RequestId { get; set; }
    public int BusinessId { get; set; }
    public byte Stars { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ShowInterestRequest
{
    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal? EstimatedRate { get; set; }

    [StringLength(200)]
    public string? Note { get; set; }

    public DateTime? ExpectedArrival { get; set; }
}

public class ScrapRequestItemDto
{
    public int RequestItemId { get; set; }
    public int? ItemId { get; set; }
    public string? ItemNameEn { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryNameEn { get; set; }
    public decimal? Quantity { get; set; }
    public string? Unit { get; set; }
}

public class ScrapRequestImageDto
{
    public int ImageId { get; set; }
    public string ImageUrl { get; set; } = "";
    public byte SortOrder { get; set; }
    public DateTime UploadedAt { get; set; }
}

public class ScrapRequestDto
{
    public int RequestId { get; set; }
    public int CustomerId { get; set; }
    public string Description { get; set; } = "";
    public int? CategoryId { get; set; }
    public string? CategoryNameEn { get; set; }
    public decimal? EstimatedQuantity { get; set; }
    public string? Unit { get; set; }
    public string? AreaLabel { get; set; }
    public string? ExactAddress { get; set; }
    public string? LandmarkNote { get; set; }
    public string? PreferredPickup { get; set; }
    public string Status { get; set; } = "";
    public int? AcceptedBusinessId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public double? DistanceKm { get; set; }
    public List<ScrapRequestItemDto> Items { get; set; } = [];
    public List<ScrapRequestImageDto> Images { get; set; } = [];
}

public class RequestInterestDto
{
    public int InterestId { get; set; }
    public int RequestId { get; set; }
    public int ShopId { get; set; }
    public string ShopName { get; set; } = "";
    public string? ShopPhone { get; set; }
    public decimal? EstimatedRate { get; set; }
    public decimal? EstimatedAmount { get; set; }
    public string? Note { get; set; }
    public DateTime? ExpectedArrival { get; set; }
    public string Status { get; set; } = "";
    public decimal? AverageRating { get; set; }
    public int RatingCount { get; set; }
    public double? DistanceKm { get; set; }
    public DateTime CreatedAt { get; set; }
}
