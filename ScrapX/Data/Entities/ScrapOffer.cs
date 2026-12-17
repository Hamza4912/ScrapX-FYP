using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace ScrapX.Data.Entities;

public partial class ScrapOffer
{
    public int OfferId { get; set; }

    public int ShopId { get; set; }

    public string? Notes { get; set; }

    public Geometry Location { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int? AcceptedYardId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual BusinessProfile? AcceptedYard { get; set; }

    public virtual ICollection<OfferImage> OfferImages { get; set; } = new List<OfferImage>();

    public virtual ICollection<OfferInterest> OfferInterests { get; set; } = new List<OfferInterest>();

    public virtual ICollection<OfferItem> OfferItems { get; set; } = new List<OfferItem>();

    public virtual BusinessProfile Shop { get; set; } = null!;
}
