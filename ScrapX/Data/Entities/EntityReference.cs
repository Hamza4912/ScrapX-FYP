using System;
using System.Collections.Generic;

namespace ScrapX.Data.Entities;

public partial class EntityReference
{
    public int ReferenceId { get; set; }

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }
}
