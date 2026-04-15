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
    public class MovieRepository: Repository<Movie>, IMovieRepository
    {
        public MovieRepository(CinemaBookingDBContext context) : base(context) { }

        public async Task<IEnumerable<Movie>> GetNowShowingMoviesWithGenresAsync()
        {
            return await _context.Movies
               .Where(m => m.Status == (int)MovieStatus.NowShowing)
               .Include(m => m.Genres) // Nạp kèm thể loại
               .OrderByDescending(m => m.CreatedAt)
               .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetComingSoonMoviesWithGenresAsync()
        {
            return await _context.Movies
                .Where(m => m.Status == (int)MovieStatus.ComingSoon)
                .Include(m => m.Genres)
                .OrderBy(m => m.ReleaseDate)
                .ToListAsync();
        }

        public async Task<Movie?> GetMovieWithDetailsByIdAsync(int id)
        {
            return await _context.Movies
                .Where(m => m.MovieId == id)
                .Include(m => m.Genres)
                .Include(m => m.Showtimes)
                    .ThenInclude(s => s.Room) // Nạp lồng: Phim -> Suất chiếu -> Phòng
                .Include(m => m.MovieReviews)
                    .ThenInclude(r => r.User) // Nạp lồng: Phim -> Đánh giá -> Người dùng
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<Movie>> GetAllMoviesWithGenresAsync()
        {
            return await _context.Movies
                .Include(m => m.Genres)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }
    }
}
