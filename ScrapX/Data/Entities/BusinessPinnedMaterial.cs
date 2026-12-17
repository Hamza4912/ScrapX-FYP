using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class BusinessPinnedMaterial
{
    public int BusinessId { get; set; }

    public int CategoryId { get; set; }

    public int SortOrder { get; set; }

    public virtual BusinessProfile Business { get; set; } = null!;

    public virtual MaterialCategory Category { get; set; } = null!;
}
