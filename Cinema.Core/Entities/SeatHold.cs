using System;
using System.Collections.Generic;

namespace Cinema.Core.Entities;

public partial class SeatHold
{
    public int SeatHoldId { get; set; }

    public int? SeatId { get; set; }

    public int? ShowtimeId { get; set; }

    public int? UserId { get; set; }

    public DateTime? ExpireTime { get; set; }

    public virtual Seat? Seat { get; set; }

    public virtual Showtime? Showtime { get; set; }

    public virtual User? User { get; set; }
}
