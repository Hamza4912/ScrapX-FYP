using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class DeviceToken
{
    public int DeviceTokenId { get; set; }

    public int UserId { get; set; }

    public string Token { get; set; } = null!;

    public string Platform { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
