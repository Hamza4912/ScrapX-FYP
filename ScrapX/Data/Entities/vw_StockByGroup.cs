using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class vw_StockByGroup
{
    public int BusinessId { get; set; }

    public int GroupId { get; set; }

    public string GroupName { get; set; } = null!;

    public decimal? TotalKg { get; set; }
}
