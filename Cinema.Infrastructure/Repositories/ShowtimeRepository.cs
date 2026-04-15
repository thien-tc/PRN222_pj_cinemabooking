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
    public class ShowtimeRepository: Repository<Showtime>, IShowtimeRepository
    {
        public ShowtimeRepository(CinemaBookingDBContext context) : base(context) { }

        public async Task<Showtime?> GetShowtimeReferRoomAndSeatByshowtimeId(int showtimeId)
        {
            var showtime = await _context.Showtimes
                .Where(s => s.ShowtimeId == showtimeId)
                .Include(s => s.Room)
                    .ThenInclude(r => r!.Seats)
                .Include(s => s.Movie)
                .FirstOrDefaultAsync();
            return showtime;
        }

        public async Task<IEnumerable<Showtime>> GetShowtimesByMovieWithDetailAsync(int movieId, DateTime? date = null)
        {
            IQueryable<Showtime> query = _context.Showtimes
                .Where(s => s.MovieId == movieId && s.StartTime > DateTime.Now)
                .Include(s => s.Room);

            if(date != null)
            {
                query = query.Where(s => s.StartTime!.Value.Date == date.Value.Date);
            }

            return await query.OrderBy(s => s.StartTime).ToListAsync();
        }

        public async Task<IEnumerable<Showtime>> GetTodayShowtimesWithDetailAsync(DateTime date)
        {
            return await _context.Showtimes
                .Include(s => s.Room)
                .Include(s => s.Movie)
                .Where(s => s.StartTime!.Value.Date == date.Date)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }
    }
}
