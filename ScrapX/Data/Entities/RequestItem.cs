using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class RequestItem
{
    public int RequestItemId { get; set; }

    public int RequestId { get; set; }

    public int? ItemId { get; set; }

    public int? CategoryId { get; set; }

    public decimal? Quantity { get; set; }

    public string? Unit { get; set; }

    public virtual MaterialCategory? Category { get; set; }

    public virtual HouseholdItem? Item { get; set; }

    public virtual ScrapRequest Request { get; set; } = null!;
}
