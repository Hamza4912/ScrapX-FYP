using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class RecommendationLog
{
    public long LogId { get; set; }

    public int BusinessId { get; set; }

    public string ItemType { get; set; } = null!;

    public int ItemId { get; set; }

    public decimal Score { get; set; }

    public bool Shown { get; set; }

    public bool Responded { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual BusinessProfile Business { get; set; } = null!;
}
