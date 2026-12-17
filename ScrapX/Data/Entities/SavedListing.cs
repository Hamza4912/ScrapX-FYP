using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class SavedListing
{
    public int BuyerId { get; set; }

    public int ListingId { get; set; }

    public DateTime SavedAt { get; set; }

    public virtual BusinessProfile Buyer { get; set; } = null!;

    public virtual BulkListing Listing { get; set; } = null!;
}
