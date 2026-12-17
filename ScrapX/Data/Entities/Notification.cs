using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class Notification
{
    public long NotificationId { get; set; }

    public int UserId { get; set; }

    public string NotifType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Body { get; set; }

    public string? RelatedType { get; set; }

    public int? RelatedId { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
