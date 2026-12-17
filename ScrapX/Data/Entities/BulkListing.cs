using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace ScrapX.Data.Entities;

public partial class BulkListing
{
    public int ListingId { get; set; }

    public int YardId { get; set; }

    public string? Description { get; set; }

    public Geometry Location { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int? AcceptedBuyerId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual BusinessProfile? AcceptedBuyer { get; set; }

    public virtual ICollection<ListingImage> ListingImages { get; set; } = new List<ListingImage>();

    public virtual ICollection<ListingInterest> ListingInterests { get; set; } = new List<ListingInterest>();

    public virtual ICollection<ListingItem> ListingItems { get; set; } = new List<ListingItem>();

    public virtual ICollection<SavedListing> SavedListings { get; set; } = new List<SavedListing>();

    public virtual BusinessProfile Yard { get; set; } = null!;
}
