using Cinema.Core.Entities;
using Cinema.Core.Enums;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.Repositories
{
    public class BookingSeatRepository: Repository<BookingSeat>, IBookingSeatRepository
    {
        public BookingSeatRepository(CinemaBookingDBContext context) : base(context) { }

        public async Task<IEnumerable<int?>> GetBookedSeatIds(int showtimeId)
        {
            var bookedSeatIds = await _context.BookingSeats
                .Where(bs => bs.Booking!.ShowtimeId == showtimeId && bs.Booking.Status != (int)BookingStatus.Cancelled)
                .Select(bs => bs.SeatId)
                .ToListAsync();
            return bookedSeatIds;
        }
    }
}
