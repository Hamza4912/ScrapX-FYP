using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class ListingImage
{
    public int ListingImageId { get; set; }

    public int ListingId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public virtual BulkListing Listing { get; set; } = null!;
}
