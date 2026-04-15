using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cinema.Core.DomainServices
{
    public class ShowtimeService : IShowtimeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShowtimeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Showtime>> GetTodayShowtimesAsync()
        {
            var today = DateTime.Today;
            return await _unitOfWork.ShowtimeRepository.GetTodayShowtimesWithDetailAsync(today);
        }

        public async Task<IEnumerable<Seat>> GetShowtimeSeatsAsync(int showtimeId)
        {
            var showtime = await _unitOfWork.ShowtimeRepository.GetShowtimeReferRoomAndSeatByshowtimeId(showtimeId);
            if(showtime?.Room == null)
            {
                return Enumerable.Empty<Seat>();
            }
            return showtime.Room.Seats;
        }
    }
}
