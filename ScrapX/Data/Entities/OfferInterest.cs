using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class OfferInterest
{
    public int InterestId { get; set; }

    public int OfferId { get; set; }

    public int YardId { get; set; }

    public decimal? Rate { get; set; }

    public string? Message { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ScrapOffer Offer { get; set; } = null!;

    public virtual BusinessProfile Yard { get; set; } = null!;
}
