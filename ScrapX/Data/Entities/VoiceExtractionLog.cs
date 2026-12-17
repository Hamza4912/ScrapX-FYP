using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class VoiceExtractionLog
{
    public long LogId { get; set; }

    public int UserId { get; set; }

    public string Transcript { get; set; } = null!;

    public string? ExtractedJson { get; set; }

    public decimal? Confidence { get; set; }

    public bool WasEdited { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
