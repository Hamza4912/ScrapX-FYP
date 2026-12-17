using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace ScrapX.Data.Entities;

public partial class ScrapRequest
{
    public int RequestId { get; set; }

    public int CustomerId { get; set; }

    public string Description { get; set; } = null!;

    public int? CategoryId { get; set; }

    public decimal? EstimatedQuantity { get; set; }

    public string? Unit { get; set; }

    public Geometry Location { get; set; } = null!;

    public string? AreaLabel { get; set; }

    public string ExactAddress { get; set; } = null!;

    public string? LandmarkNote { get; set; }

    public string? PreferredPickup { get; set; }

    public string Status { get; set; } = null!;

    public int? AcceptedBusinessId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? CancelReason { get; set; }

    public virtual BusinessProfile? AcceptedBusiness { get; set; }

    public virtual MaterialCategory? Category { get; set; }

    public virtual AppUser Customer { get; set; } = null!;

    public virtual Rating? Rating { get; set; }

    public virtual ICollection<RequestInterest> RequestInterests { get; set; } = new List<RequestInterest>();

    public virtual ICollection<RequestItem> RequestItems { get; set; } = new List<RequestItem>();

    public virtual ICollection<ScrapRequestImage> ScrapRequestImages { get; set; } = new List<ScrapRequestImage>();
}
