using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.DTOs
{
    public class SeatDTO
    {
        public int SeatId { get; set; }
        public int? RoomId { get; set; }
        public string? SeatRow { get; set; }
        public int? SeatNumber { get; set; }
        public int? SeatType { get; set; }
        public bool IsAvailable { get; set; } = true;
        public decimal? Price { get; set; }
        public string SeatLabel => $"{SeatRow}{SeatNumber}";

        public string SeatTypeDisplay => SeatType switch
        {
            0 => "Thường",
            1 => "VIP",
            2 => "Đôi",
            _ => "N/A"
        };
    }
}
