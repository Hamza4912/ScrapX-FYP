using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class ListingInterest
{
    public int InterestId { get; set; }

    public int ListingId { get; set; }

    public int BuyerId { get; set; }

    public decimal? WantedQuantityKg { get; set; }

    public string? Message { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual BusinessProfile Buyer { get; set; } = null!;

    public virtual BulkListing Listing { get; set; } = null!;
}
