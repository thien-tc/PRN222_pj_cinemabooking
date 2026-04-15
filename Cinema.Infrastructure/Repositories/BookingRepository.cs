using Cinema.Core.Entities;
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
    public class BookingRepository: Repository<Booking>, IBookingRepository
    {
        public BookingRepository(CinemaBookingDBContext context) : base(context) { }

        public async Task<Booking?> GetBookingWithDetailAsync(int bookingId)
        {
            return await _context.Bookings
                .Where(b => b.BookingId == bookingId)
                .Include(b => b.User)
                .Include(b => b.Showtime)
                    .ThenInclude(s => s!.Movie)
                .Include(b => b.Showtime)
                    .ThenInclude(s => s!.Room)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Booking>> GetUserBookingsWithDetailAsync(int userId)
        {
            return await _context.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.Showtime)
                    .ThenInclude(s => s!.Movie)   
                .Include(b => b.Showtime)
                    .ThenInclude(s => s!.Room)    
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat)
                .OrderByDescending(b => b.BookingTime)
                .ToListAsync();
        }
    }
}
