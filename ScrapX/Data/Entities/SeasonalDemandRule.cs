using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class SeasonalDemandRule
{
    public int RuleId { get; set; }

    public int CategoryId { get; set; }

    public byte MonthNo { get; set; }

    public decimal Weight { get; set; }

    public virtual MaterialCategory Category { get; set; } = null!;
}
