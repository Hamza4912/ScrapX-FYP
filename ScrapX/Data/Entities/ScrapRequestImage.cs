using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class ScrapRequestImage
{
    public int ImageId { get; set; }

    public int RequestId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public byte SortOrder { get; set; }

    public DateTime UploadedAt { get; set; }

    public virtual ScrapRequest Request { get; set; } = null!;
}
