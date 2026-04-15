using Cinema.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.Interfaces
{
    public interface IAPPBookingService
    {
        Task<IEnumerable<ShowtimeDTO>> GetShowtimesByMovieAsync(int movieId, DateTime? date = null);
        Task<ShowtimeDTO?> GetShowtimeByIdAsync(int showtimeId);
        Task<IEnumerable<SeatDTO>> GetAvailableSeatsAsync(int showtimeId);
        Task<BookingDTO?> GetBookingByIdAsync(int bookingId);
        Task<IEnumerable<BookingDTO>> GetUserBookingsAsync(int userId);
        Task<BookingDTO> CreateBookingAsync(int userId, int showtimeId, List<int> seatIds);
        Task<bool> HoldSeatAsync(int seatId, int showtimeId, int userId, int holdMinutes = 10);
        Task ConfirmBookingAsync(int bookingId);
        Task CancelBookingAsync(int bookingId);

        Task<bool> HoldSeatAsync(int seatId, int showtimeId, int userId, string userName);
        Task ReleaseSeatAsync(int seatId, int showtimeId, int userId);
        Task<BookingDTO?> GetPendingBookingAsync(int userId, int showtimeId);

        Task<int?> CancelBooking2Async(int bookingId);
    }
}
