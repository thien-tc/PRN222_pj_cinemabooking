using System;
using System.Collections.Generic;

namespace Cinema.Core.Entities;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int? BookingId { get; set; }

    public string? PaymentMethod { get; set; }

    public decimal? Amount { get; set; }

    public int? PaymentStatus { get; set; }

    public DateTime? PaymentTime { get; set; }

    public virtual Booking? Booking { get; set; }
}
