using System;
using System.Collections.Generic;

namespace Cinema.Core.Entities;

public partial class BookingSeat
{
    public int BookingSeatId { get; set; }

    public int? BookingId { get; set; }

    public int? SeatId { get; set; }

    public decimal? Price { get; set; }

    public string? TicketCode { get; set; }

    public int? TicketStatus { get; set; }

    public virtual Booking? Booking { get; set; }

    public virtual Seat? Seat { get; set; }
}
