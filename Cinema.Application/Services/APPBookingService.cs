
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cinema.Application.Interfaces;
using Cinema.Application.DTOs;
using Cinema.Application.Mapping;

namespace Cinema.Application.Services
{
    public class APPBookingService: IAPPBookingService
    {
        private readonly IBookingService _domainBookingService;
        private readonly IRealtimeService _realtimeService;

        public APPBookingService(IBookingService domainBookingService, IRealtimeService realtimeService)
        {
            _domainBookingService = domainBookingService;
            _realtimeService = realtimeService;
        }

        public async Task CancelBookingAsync(int bookingId)
        {
            await _domainBookingService.CancelBookingAsync(bookingId);
        }

        public async Task ConfirmBookingAsync(int bookingId)
        {
           await _domainBookingService.ConfirmBookingAsync(bookingId);
        }

        public async Task<BookingDTO> CreateBookingAsync(int userId, int showtimeId, List<int> seatIds)
        {
            var booking = await _domainBookingService.CreateBookingAsync(userId, showtimeId, seatIds);

            return booking.ToDTO();
        }

        public async Task<IEnumerable<SeatDTO>> GetAvailableSeatsAsync(int showtimeId)
        {
            var showtime = await _domainBookingService.GetShowtimeByIdAsync(showtimeId);
            var seatPrice = await _domainBookingService.GetAllSeatPriceAsync();
            var seats = await _domainBookingService.GetAvailableSeatsAsync(showtimeId);
            return seats.Select(s =>
            {
                var dto = s.ToDTO();
                var multiplier = seatPrice.FirstOrDefault(sp => sp.SeatType == s.SeatType)?.PriceMultiplier ?? 1m;

                dto.Price = _domainBookingService.CalculateSeatPrice(showtime?.BasePrice ?? 0, multiplier);
                return dto;
            });
        }

        public async Task<BookingDTO?> GetBookingByIdAsync(int bookingId)
        {
            var booking = await _domainBookingService.GetBookingByIdAsync(bookingId);
            return booking?.ToDTO();
        }

        public async Task<IEnumerable<ShowtimeDTO>> GetShowtimesByMovieAsync(int movieId, DateTime? date = null)
        {
            var showtimes = await _domainBookingService.GetShowtimesByMovieAsync(movieId, date);
            return showtimes.ToDTOList();
        }

        public async Task<ShowtimeDTO?> GetShowtimeByIdAsync(int showtimeId)
        {
            var showtime = await _domainBookingService.GetShowtimeByIdAsync(showtimeId);
            return showtime?.ToDTO();
        }

        public async Task<IEnumerable<BookingDTO>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _domainBookingService.GetUserBookingsAsync(userId);
            return bookings.ToDTOList();
        }

        public async Task<bool> HoldSeatAsync(int seatId, int showtimeId, int userId, int holdMinutes = 10)
        {
            return await _domainBookingService.HoldSeatAsync(seatId, showtimeId, userId, holdMinutes);
        }

        public async Task<bool> HoldSeatAsync(int seatId, int showtimeId, int userId, string userName)
        {
            var result = await _domainBookingService.HoldSeatAsync(seatId, showtimeId, userId,10);
            if (result)
            {
                await _realtimeService.NotifySeatHeldAsync(showtimeId, seatId, userName);
            }
            return result;
        }

        public async Task ReleaseSeatAsync(int seatId, int showtimeId, int userId)
        {
            await _domainBookingService.ReleaseSeatAsync(seatId, showtimeId, userId);
            await _realtimeService.NotifySeatReleaseAsync(showtimeId, seatId);
        }

        public async Task<BookingDTO?> GetPendingBookingAsync(int userId, int showtimeId)
        {
            var booking = await _domainBookingService.GetPendingBookingAsync(userId, showtimeId);
            return booking?.ToDTO();
        }

        public async Task<int?> CancelBooking2Async(int bookingId)
        {
            var result = await _domainBookingService.CancelBookingWhenConfirm(bookingId);

            if (result.ShowtimeId.HasValue)
            {
                foreach(var seatId in result.ReleasedSeatIds)
                {
                    await _realtimeService.NotifySeatReleaseAsync(result.ShowtimeId.Value, seatId);
                }
            }
            return result.ShowtimeId;
        }
    }
}
