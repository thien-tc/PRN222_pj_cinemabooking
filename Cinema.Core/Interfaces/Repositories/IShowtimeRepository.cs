using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface IShowtimeRepository: IRepository<Showtime>
    {
        Task<IEnumerable<Showtime>> GetShowtimesByMovieWithDetailAsync(int movieId, DateTime? date = null);
        Task<Showtime?> GetShowtimeReferRoomAndSeatByshowtimeId(int showtimeId);
        Task<IEnumerable<Showtime>> GetTodayShowtimesWithDetailAsync(DateTime date);
    }
}
