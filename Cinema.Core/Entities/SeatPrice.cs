using System;
using System.Collections.Generic;

namespace Cinema.Core.Entities;

public partial class SeatPrice
{
    public int SeatPriceId { get; set; }

    public int? SeatType { get; set; }

    public decimal? PriceMultiplier { get; set; }
}
