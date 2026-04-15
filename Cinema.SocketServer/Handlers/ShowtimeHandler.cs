using Cinema.Core.Interfaces.Services;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cinema.TcpServer.Handlers
{
    public class ShowtimeHandler
    {
        private readonly IShowtimeService _showtimeService;
        private readonly IBookingService _bookingService;

        public ShowtimeHandler(IShowtimeService showtimeService, IBookingService bookingService)
        {
            _showtimeService = showtimeService;
            _bookingService = bookingService;
        }

        public async Task<string> HandleGetTodayShowtimesAsync()
        {
            try
            {
                var showtimes = await _showtimeService.GetTodayShowtimesAsync();
                
                // Trả về dữ liệu cần thiết cho UI
                var result = showtimes.Select(s => new
                {
                    s.ShowtimeId,
                    MovieTitle = s.Movie?.Title,
                    RoomName = s.Room?.RoomName,
                    s.StartTime,
                    s.EndTime,
                    s.BasePrice
                }).ToList();

                return JsonSerializer.Serialize(new { Status = "OK", Data = result });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Lỗi lấy suất chiếu: " + ex.Message });
            }
        }

        public async Task<string> HandleGetShowtimeSeatsAsync(string[] parts)
        {
            if (parts.Length < 2 || !int.TryParse(parts[1], out int showtimeId))
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Thiếu ShowtimeId hợp lệ." });
            }

            try
            {
                // Lấy tất cả ghế của phòng
                var allSeats = await _showtimeService.GetShowtimeSeatsAsync(showtimeId);
                
                // Lấy ghế còn trống
                var availableSeats = await _bookingService.GetAvailableSeatsAsync(showtimeId);
                var availableIds = availableSeats.Select(a => a.SeatId).ToHashSet();

                var result = allSeats.Select(s => new
                {
                    s.SeatId,
                    s.SeatRow,
                    s.SeatNumber,
                    s.SeatType,
                    IsAvailable = availableIds.Contains(s.SeatId)
                }).ToList();

                return JsonSerializer.Serialize(new { Status = "OK", Data = result });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Lỗi lấy sơ đồ ghế: " + ex.Message });
            }
        }
    }
}
