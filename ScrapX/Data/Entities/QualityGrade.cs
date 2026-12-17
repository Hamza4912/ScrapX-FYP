using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class QualityGrade
{
    public int QualityId { get; set; }

    public string NameEn { get; set; } = null!;

    public string? NameUr { get; set; }

    public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public virtual ICollection<TransactionRecord> TransactionRecords { get; set; } = new List<TransactionRecord>();
}
