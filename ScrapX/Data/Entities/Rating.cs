using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class Rating
{
    public int RatingId { get; set; }

    public int RequestId { get; set; }

    public int CustomerId { get; set; }

    public int BusinessId { get; set; }

    public byte Stars { get; set; }

    public string? Comment { get; set; }

    public bool IsRemoved { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual BusinessProfile Business { get; set; } = null!;

    public virtual AppUser Customer { get; set; } = null!;

    public virtual ScrapRequest Request { get; set; } = null!;
}
