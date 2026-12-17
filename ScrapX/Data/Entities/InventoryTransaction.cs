using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class InventoryTransaction
{
    public long TransactionId { get; set; }

    public int InventoryId { get; set; }

    public string TxnType { get; set; } = null!;

    public decimal QuantityChangeKg { get; set; }

    public string? SourceType { get; set; }

    public int? SourceId { get; set; }

    public int? CreatedByUserId { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual AppUser? CreatedByUser { get; set; }

    public virtual InventoryItem Inventory { get; set; } = null!;
}
