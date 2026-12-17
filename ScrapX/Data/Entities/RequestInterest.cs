using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class RequestInterest
{
    public int InterestId { get; set; }

    public int RequestId { get; set; }

    public int ShopId { get; set; }

    public decimal? EstimatedRate { get; set; }

    public string? Note { get; set; }

    public DateTime? ExpectedArrival { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ScrapRequest Request { get; set; } = null!;

    public virtual BusinessProfile Shop { get; set; } = null!;
}
