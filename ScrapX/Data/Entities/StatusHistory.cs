using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class StatusHistory
{
    public long HistoryId { get; set; }

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string? FromStatus { get; set; }

    public string ToStatus { get; set; } = null!;

    public int? ChangedByUserId { get; set; }

    public string? Reason { get; set; }

    public DateTime ChangedAt { get; set; }

    public virtual AppUser? ChangedByUser { get; set; }
}
