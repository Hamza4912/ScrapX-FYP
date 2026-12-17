using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class VerificationRecord
{
    public int VerificationId { get; set; }

    public int BusinessId { get; set; }

    public int VisitedByUserId { get; set; }

    public DateOnly VisitDate { get; set; }

    public string Outcome { get; set; } = null!;

    public string? Notes { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual BusinessProfile Business { get; set; } = null!;

    public virtual AppUser VisitedByUser { get; set; } = null!;
}
