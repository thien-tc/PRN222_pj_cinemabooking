using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.DTOs
{
    public class BookingDTO
    {
        public int BookingId { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public int? ShowtimeId { get; set; }
        public string? MovieTitle { get; set; }
        public string? MovieImage { get; set; }
        public string? RoomName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime BookingTime { get; set; }
        public decimal? TotalPrice { get; set; }
        public int? Status { get; set; }
        public List<BookingSeatDTO> Seats { get; set; } = new();

        public string StatusDisplay => Status switch
        {
            0 => "Chờ xác nhận",
            1 => "Đã xác nhận",
            2 => "Đã hủy",
            _ => "N/A"
        };

        public string TotalPriceDisplay => TotalPrice?.ToString("N0") + " đ" ?? "N/A";
    }

    public class BookingSeatDTO
    {
        public int BookingSeatId { get; set; }
        public string? SeatLabel { get; set; }
        public string? SeatTypeDisplay { get; set; }
        public decimal? Price { get; set; }
        public string? TicketCode { get; set; }
        public int? TicketStatus { get; set; }
    }
}
