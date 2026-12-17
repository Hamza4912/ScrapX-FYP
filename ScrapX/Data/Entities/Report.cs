using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class Report
{
    public int ReportId { get; set; }

    public int ReporterUserId { get; set; }

    public string TargetType { get; set; } = null!;

    public int TargetId { get; set; }

    public string Reason { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int? ResolvedByUserId { get; set; }

    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public virtual AppUser ReporterUser { get; set; } = null!;

    public virtual AppUser? ResolvedByUser { get; set; }
}
