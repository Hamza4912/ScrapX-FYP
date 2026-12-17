using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class ListingItem
{
    public int ListingItemId { get; set; }

    public int ListingId { get; set; }

    public int InventoryId { get; set; }

    public decimal QuantityKg { get; set; }

    public decimal? PriceMinPerKg { get; set; }

    public decimal? PriceMaxPerKg { get; set; }

    public decimal? ActualQuantityKg { get; set; }

    public virtual InventoryItem Inventory { get; set; } = null!;

    public virtual BulkListing Listing { get; set; } = null!;
}
