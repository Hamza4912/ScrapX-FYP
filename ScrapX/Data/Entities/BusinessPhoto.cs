using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class BusinessPhoto
{
    public int PhotoId { get; set; }

    public int BusinessId { get; set; }

    public string PhotoUrl { get; set; } = null!;

    public DateTime UploadedAt { get; set; }

    public virtual BusinessProfile Business { get; set; } = null!;
}
