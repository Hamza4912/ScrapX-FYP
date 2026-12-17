using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class OfferItem
{
    public int OfferItemId { get; set; }

    public int OfferId { get; set; }

    public int InventoryId { get; set; }

    public decimal QuantityKg { get; set; }

    public decimal? ExpectedRate { get; set; }

    public decimal? ActualQuantityKg { get; set; }

    public virtual InventoryItem Inventory { get; set; } = null!;

    public virtual ScrapOffer Offer { get; set; } = null!;
}
