using System;
using System.Collections.Generic;

namespace Cinema.Core.Entities;

public partial class Promotion
{
    public int PromotionId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public int? DiscountPercent { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
