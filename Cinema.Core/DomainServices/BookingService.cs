using Cinema.Core.Entities;
using Cinema.Core.Enums;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.DomainServices
{
    public class BookingService: IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingService (IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Showtime>> GetShowtimesByMovieAsync(int movieId, DateTime? date = null)
        {
            return await _unitOfWork.ShowtimeRepository.GetShowtimesByMovieWithDetailAsync(movieId, date);
        }

        public async Task<Showtime?> GetShowtimeByIdAsync(int showtimeId)
        {
            return await _unitOfWork.ShowtimeRepository.GetShowtimeReferRoomAndSeatByshowtimeId(showtimeId);
        }

        public async Task<IEnumerable<Seat>> GetAvailableSeatsAsync(int showtimeId)
        {
            var showtime = await _unitOfWork.ShowtimeRepository.GetShowtimeReferRoomAndSeatByshowtimeId(showtimeId);

            if(showtime?.Room == null)
            {
                return Enumerable.Empty<Seat>();
            }

            var heldSeatIds = await _unitOfWork.SeatHoldRepository.GetHeldSeatIdsByShowId(showtimeId);

            var bookedSeatId = await _unitOfWork.BookingSeatRepository.GetBookedSeatIds(showtimeId);


            var unavailableIds = heldSeatIds.Union(bookedSeatId).ToHashSet();

            return showtime.Room.Seats.Where(s => !unavailableIds.Contains(s.SeatId));
        }

        public async Task<Booking?> GetBookingByIdAsync(int bookingId)
        {
            return await _unitOfWork.BookingRepository.GetBookingWithDetailAsync(bookingId);
        }

        public async Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId)
        {
            return await _unitOfWork.BookingRepository.GetUserBookingsWithDetailAsync(userId);
        }

        public async Task<Booking> CreateBookingAsync(int userId, int showtimeId, List<int> seatIds)
        {
            var showtime = await _unitOfWork.ShowtimeRepository
                .GetByIdAsync(showtimeId) ?? throw new Exception("showtime not found");

            var seatPrice = await _unitOfWork.SeatPriceRepository.GetAllAsync();

            var seats = new List<Seat>();

            decimal totalPrice = 0;
             // tính tiền cho từng ghế dựa trên loại ghê và hệ số nhân

            foreach(var seatId in seatIds)
            {
                var seat = await _unitOfWork.SeatRepository.GetByIdAsync(seatId) ?? throw new Exception($"seat{seatId} not found");
                seats.Add(seat);

                // so sang seatType de lay he so gia

                var multiplier = seatPrice.FirstOrDefault(sp => sp.SeatType == seat.SeatType)?.PriceMultiplier ?? 1m;
                totalPrice += CalculateSeatPrice(showtime.BasePrice ?? 0, multiplier);
            }

            // dat ve tong

            var booking = new Booking
            {
                UserId = userId,
                ShowtimeId = showtimeId,
                BookingTime = DateTime.Now,
                TotalPrice = totalPrice,
                Status = (int)BookingStatus.Pending,
            };

            await _unitOfWork.BookingRepository.AddAsync(booking);
            await _unitOfWork.SaveChangesAsync();

            // luu thoong tin tung ghe trong bookingSeat

            foreach(var seat in seats)
            {
                var multiplier = seatPrice.FirstOrDefault(sp => sp.SeatType == seat.SeatType)?.PriceMultiplier ?? 1m;
                var bookingSeat = new BookingSeat
                {
                    BookingId = booking.BookingId,
                    SeatId = seat.SeatId,
                    Price = CalculateSeatPrice(showtime.BasePrice ?? 0, multiplier),
                    TicketCode = Guid.NewGuid().ToString("N").ToUpper()
                };
                await _unitOfWork.BookingSeatRepository.AddAsync(bookingSeat);
            }

            await _unitOfWork.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking> CreateOfflineBookingAsync(int staffId, int showtimeId, List<int> seatIds, string paymentMethod, bool isPending = false)
        {
            var showtime = await _unitOfWork.ShowtimeRepository
                .GetByIdAsync(showtimeId) ?? throw new Exception("Showtime not found");

            var seatPrice = await _unitOfWork.SeatPriceRepository.GetAllAsync();
            var seats = new List<Seat>();
            decimal totalPrice = 0;

            foreach(var seatId in seatIds)
            {
                var seat = await _unitOfWork.SeatRepository.GetByIdAsync(seatId) ?? throw new Exception($"Seat {seatId} not found");
                seats.Add(seat);
                var multiplier = seatPrice.FirstOrDefault(sp => sp.SeatType == seat.SeatType)?.PriceMultiplier ?? 1m;
                totalPrice += CalculateSeatPrice(showtime.BasePrice ?? 0, multiplier);
            }

            // Tạo booking, nếu là isPending (Chuyển khoản chờ duyệt) thì Status = Pending, ngược lại là Confirmed
            var booking = new Booking
            {
                UserId = staffId, // ID staff hoặc ID khách vãng lai
                ShowtimeId = showtimeId,
                BookingTime = DateTime.Now,
                TotalPrice = totalPrice,
                Status = isPending ? (int)BookingStatus.Pending : (int)BookingStatus.Confirmed,
            };

            await _unitOfWork.BookingRepository.AddAsync(booking);
            await _unitOfWork.SaveChangesAsync(); // Cần save để lấy BookingId

            foreach(var seat in seats)
            {
                var multiplier = seatPrice.FirstOrDefault(sp => sp.SeatType == seat.SeatType)?.PriceMultiplier ?? 1m;
                var bookingSeat = new BookingSeat
                {
                    BookingId = booking.BookingId,
                    SeatId = seat.SeatId,
                    Price = CalculateSeatPrice(showtime.BasePrice ?? 0, multiplier),
                    TicketCode = Guid.NewGuid().ToString("N").ToUpper(),
                    TicketStatus = (int)TicketStatus.Valid // Đã mua
                };
                await _unitOfWork.BookingSeatRepository.AddAsync(bookingSeat);
            }

            // Tạo payment
            var payment = new Payment
            {
                BookingId = booking.BookingId,
                PaymentMethod = paymentMethod,
                Amount = totalPrice,
                PaymentStatus = isPending ? 0 : 1, // 0 = Pending, 1 = Success
                PaymentTime = DateTime.Now
            };
            await _unitOfWork.PaymentRepository.AddAsync(payment);

            await _unitOfWork.SaveChangesAsync();
            return booking;
        }

        public async Task ConfirmOfflineBookingAsync(int bookingId, string paymentMethod)
        {
            var booking = await _unitOfWork.BookingRepository.GetByIdAsync(bookingId) 
                ?? throw new Exception("Không tìm thấy booking");

            if (booking.Status != (int)BookingStatus.Pending)
                throw new Exception("Trạng thái booking không phải là Đang Chờ (Pending)");

            booking.Status = (int)BookingStatus.Confirmed;
            _unitOfWork.BookingRepository.Update(booking);

            var payments = await _unitOfWork.PaymentRepository.GetAllAsync();
            var payment = payments.FirstOrDefault(p => p.BookingId == bookingId);

            if (payment == null)
            {
                // Nếu chưa có, tạo mới
                payment = new Payment
                {
                    BookingId = booking.BookingId,
                    PaymentMethod = paymentMethod,
                    Amount = booking.TotalPrice ?? 0,
                    PaymentStatus = 1,
                    PaymentTime = DateTime.Now
                };
                await _unitOfWork.PaymentRepository.AddAsync(payment);
            }
            else
            {
                // Nếu đã có (từ lúc tạo Pending), update thành công
                payment.PaymentStatus = 1;
                payment.PaymentMethod = paymentMethod;
                payment.PaymentTime = DateTime.Now;
                _unitOfWork.PaymentRepository.Update(payment);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> HoldSeatAsync(int seatId, int showtimeId, int userId, int holdMinutes = 10)
        {
            var existing = await _unitOfWork.SeatHoldRepository.GetSeatHoldsBySeatIdAndShowtimeId(seatId, showtimeId);

            // ghe ddang cos nguoi kha giu
            if (existing != null)
            {
                if(existing.ExpireTime <= DateTime.Now)
                {
                    _unitOfWork.SeatHoldRepository.Remove(existing);
                }
                else
                {
                    return false;
                }
            }

            var hold = new SeatHold
            {
                SeatId = seatId,
                ShowtimeId = showtimeId,
                UserId = userId,
                ExpireTime = DateTime.Now.AddMinutes(holdMinutes)
            };

            await _unitOfWork.SeatHoldRepository.AddAsync(hold);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task ConfirmBookingAsync(int bookingId)
        {
            var booking = await _unitOfWork.BookingRepository.GetByIdAsync(bookingId)
               ?? throw new InvalidOperationException("Booking not found.");
            booking.Status = (int)BookingStatus.Confirmed; // Giả sử: 1 là Confirmed
            _unitOfWork.BookingRepository.Update(booking);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task CancelBookingAsync(int bookingId)
        {
            var booking = await _unitOfWork.BookingRepository.GetByIdAsync(bookingId)
               ?? throw new InvalidOperationException("Booking not found.");
            booking.Status = (int)BookingStatus.Cancelled; // Giả sử: 2 là Cancelled
            _unitOfWork.BookingRepository.Update(booking);
            await _unitOfWork.SaveChangesAsync();
        }


        public decimal CalculateSeatPrice(decimal basePrice, decimal multiplier)
        {
            return basePrice * multiplier;
        }

        public async Task<IEnumerable<SeatPrice>> GetAllSeatPriceAsync()
        {
           return await _unitOfWork.SeatPriceRepository.GetAllAsync();
        }

        public async Task ReleaseSeatAsync(int seatId, int showtimeId, int userId)
        {
            var hold = await _unitOfWork.SeatHoldRepository
                .GetSeatHoldsBySeatIdAndShowtimeId(seatId, showtimeId);

            if(hold != null && hold.UserId == userId)
            {
                _unitOfWork.SeatHoldRepository.Remove(hold);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<Booking?> GetPendingBookingAsync(int userId, int showtimeId)
        {
            var bookings = await _unitOfWork.BookingRepository.GetUserBookingsWithDetailAsync(userId);
            var pending = bookings.FirstOrDefault(b => b.ShowtimeId == showtimeId && b.Status == (int)BookingStatus.Pending);

            if (pending == null)
            {
                return null;
            }

            return pending;
        }

        public async Task<(int? ShowtimeId, List<int> ReleasedSeatIds)> CancelBookingWhenConfirm(int bookingId)
        {
            var booking = await _unitOfWork.BookingRepository.GetByIdAsync(bookingId)
                ?? throw new InvalidOperationException("Booking not found.");

            booking.Status = (int)BookingStatus.Cancelled;
            _unitOfWork.BookingRepository.Update(booking);

            var releaseSeatIds = new List<int>();
            if(booking.UserId.HasValue && booking.ShowtimeId.HasValue)
            {
                var seatHolds = await _unitOfWork.SeatHoldRepository.FindAsync(s => s.ShowtimeId == booking.ShowtimeId && s.UserId == booking.UserId);
                if (seatHolds.Any())
                {
                    releaseSeatIds = seatHolds.Where(s => s.SeatId.HasValue).Select(s => s.SeatId.Value).ToList();

                    _unitOfWork.SeatHoldRepository.RemoveRange(seatHolds);
                }
            }
            await _unitOfWork.SaveChangesAsync();
            return (booking.ShowtimeId, releaseSeatIds);
            
        }
    }
}
