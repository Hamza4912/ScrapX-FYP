using System.ComponentModel.DataAnnotations;

namespace ScrapX.DTOs;

public class BusinessProfileDto
{
    public int BusinessId { get; set; }
    public int UserId { get; set; }
    public string BusinessType { get; set; } = "";
    public string BusinessName { get; set; } = "";
    public string? OwnerName { get; set; }
    public string ContactPhone { get; set; } = "";
    public string Address { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public decimal? CapacityKg { get; set; }
    public bool AcceptingRequests { get; set; }
    public string VerificationStatus { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
    public List<BusinessPhotoDto> Photos { get; set; } = [];
}

public class CreateBusinessProfileRequest
{
    [Required, StringLength(10)]
    public string BusinessType { get; set; } = "";

    [Required, StringLength(150, MinimumLength = 2)]
    public string BusinessName { get; set; } = "";

    [StringLength(100)]
    public string? OwnerName { get; set; }

    [Required]
    public string ContactPhone { get; set; } = "";

    [Required, StringLength(300, MinimumLength = 5)]
    public string Address { get; set; } = "";

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? CapacityKg { get; set; }
}

public class UpdateBusinessProfileRequest : CreateBusinessProfileRequest
{
}

public class BusinessPhotoDto
{
    public int PhotoId { get; set; }
    public string PhotoUrl { get; set; } = "";
    public DateTime UploadedAt { get; set; }
}

public class VerificationQueueItemDto : BusinessProfileDto
{
    public string UserPhone { get; set; } = "";
    public string UserStatus { get; set; } = "";
}

public class ReviewVerificationRequest
{
    [Required]
    public DateOnly VisitDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    [Required, RegularExpression("^(Approved|Rejected)$")]
    public string Outcome { get; set; } = "";

    [StringLength(500)]
    public string? Notes { get; set; }

    [StringLength(300)]
    public string? Reason { get; set; }
}
