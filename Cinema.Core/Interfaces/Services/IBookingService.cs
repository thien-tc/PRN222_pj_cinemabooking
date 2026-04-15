using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<Showtime>> GetShowtimesByMovieAsync(int movieId, DateTime? date = null);
        Task<Showtime?> GetShowtimeByIdAsync(int showtimeId);
        Task<IEnumerable<Seat>> GetAvailableSeatsAsync(int showtimeId);
        Task<Booking?> GetBookingByIdAsync(int bookingId);
        Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId);
        Task<Booking> CreateBookingAsync(int userId, int showtimeId, List<int> seatIds);
        Task<Booking> CreateOfflineBookingAsync(int staffId, int showtimeId, List<int> seatIds, string paymentMethod, bool isPending = false);
        Task ConfirmOfflineBookingAsync(int bookingId, string paymentMethod);
        Task<bool> HoldSeatAsync(int seatId, int showtimeId, int userId, int holdMinutes = 10);
        Task ConfirmBookingAsync(int bookingId);
        Task CancelBookingAsync(int bookingId);
        public decimal CalculateSeatPrice(decimal basePrice, decimal multiplier);
        Task<IEnumerable<SeatPrice>> GetAllSeatPriceAsync();
        Task ReleaseSeatAsync(int seatId, int showtimeId, int userId);

        Task<Booking?> GetPendingBookingAsync(int userId, int showtimeId);

        Task<(int? ShowtimeId, List<int> ReleasedSeatIds)> CancelBookingWhenConfirm(int bookingId);
    }
}
