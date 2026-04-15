using System;
using System.Collections.Generic;

namespace Cinema.Core.Entities;

public partial class SystemLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public DateTime? LogTime { get; set; }

    public virtual User? User { get; set; }
}
