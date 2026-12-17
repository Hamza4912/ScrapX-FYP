using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class InventoryItem
{
    public int InventoryId { get; set; }

    public int BusinessId { get; set; }

    public int CategoryId { get; set; }

    public int QualityId { get; set; }

    public decimal QuantityKg { get; set; }

    public decimal ReservedKg { get; set; }

    public DateTime UpdatedAt { get; set; }

    public byte[] RowVer { get; set; } = null!;

    public virtual BusinessProfile Business { get; set; } = null!;

    public virtual MaterialCategory Category { get; set; } = null!;

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<ListingItem> ListingItems { get; set; } = new List<ListingItem>();

    public virtual ICollection<OfferItem> OfferItems { get; set; } = new List<OfferItem>();

    public virtual QualityGrade Quality { get; set; } = null!;
}
