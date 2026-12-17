using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class OfferImage
{
    public int OfferImageId { get; set; }

    public int OfferId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public virtual ScrapOffer Offer { get; set; } = null!;
}
