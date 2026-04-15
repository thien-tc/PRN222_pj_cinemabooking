using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
    public interface IShowtimeService
    {
        Task<IEnumerable<Showtime>> GetTodayShowtimesAsync();
        Task<IEnumerable<Seat>> GetShowtimeSeatsAsync(int showtimeId);
    }
}
