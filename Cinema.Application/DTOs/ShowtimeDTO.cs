using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.DTOs
{
    public class ShowtimeDTO
    {
        public int ShowtimeId { get; set; }
        public int? MovieId { get; set; }
        public string? MovieTitle { get; set; }
        public int? RoomId { get; set; }
        public string? RoomName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? BasePrice { get; set; }

        public string StartTimeDisplay => StartTime?.ToString("HH:mm dd/MM/yyyy") ?? "";
        public string EndTimeDisplay => EndTime?.ToString("HH:mm dd/MM/yyyy") ?? "";
        public string PriceDisplay => BasePrice?.ToString("N0") + " đ" ?? "N/A";
    }
}
