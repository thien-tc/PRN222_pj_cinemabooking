using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.Repositories
{
    public class SeatRepository : Repository<Seat>, ISeatRepository
    {
        private readonly CinemaBookingDBContext _context;

        public SeatRepository(CinemaBookingDBContext context) : base(context)
        {
            _context = context;
        }

        //public async Task<IEnumerable<Seat>> GetAvailableSeatsWithDetailAsync(int showtimeId)
        //{
        //    // Lấy RoomId của showtime
        //    var showtime = await _context.Showtimes
        //        .FirstOrDefaultAsync(s => s.ShowtimeId == showtimeId);

        //    if (showtime == null)
        //        return Enumerable.Empty<Seat>();

        //    // Lấy các SeatId đã được đặt (trong BookingSeats) cho showtime này
        //    var bookedSeatIds = await _context.BookingSeats
        //        .Where(bs => bs.Booking != null && bs.Booking.ShowtimeId == showtimeId)
        //        .Select(bs => bs.SeatId)
        //        .ToListAsync();

        //    // Lấy các SeatId đang bị hold (chưa hết hạn) cho showtime này
        //    var heldSeatIds = await _context.SeatHolds
        //        .Where(sh => sh.ShowtimeId == showtimeId
        //                  && sh.ExpireTime > DateTime.Now)
        //        .Select(sh => sh.SeatId)
        //        .ToListAsync();

        //    // Lấy danh sách ghế trong phòng chiếu, loại trừ ghế đã đặt hoặc đang hold
        //    var availableSeats = await _context.Seats
        //        .Include(s => s.Room)
        //        .Where(s => s.RoomId == showtime.RoomId
        //                 && !bookedSeatIds.Contains(s.SeatId)
        //                 && !heldSeatIds.Contains(s.SeatId))
        //        .ToListAsync();

        //    return availableSeats;
        //}
    }
}
