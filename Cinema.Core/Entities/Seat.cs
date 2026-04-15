using System;
using System.Collections.Generic;

namespace Cinema.Core.Entities;

public partial class Seat
{
    public int SeatId { get; set; }

    public int? RoomId { get; set; }

    public string? SeatRow { get; set; }

    public int? SeatNumber { get; set; }

    public int? SeatType { get; set; }

    public virtual ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();

    public virtual Room? Room { get; set; }

    public virtual ICollection<SeatHold> SeatHolds { get; set; } = new List<SeatHold>();
}
