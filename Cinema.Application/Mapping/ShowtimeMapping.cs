using Cinema.Application.DTOs;
using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.Mapping
{
    public static class ShowtimeMapping
    {
        public static ShowtimeDTO ToDTO(this Showtime showtime)
        {
            return new ShowtimeDTO
            {
                ShowtimeId = showtime.ShowtimeId,
                MovieId = showtime.MovieId,
                MovieTitle = showtime.Movie?.Title,
                RoomId = showtime.RoomId,
                RoomName = showtime.Room?.RoomName,
                StartTime = showtime.StartTime,
                EndTime = showtime.EndTime,
                BasePrice = showtime.BasePrice
            };
        }

        public static IEnumerable<ShowtimeDTO> ToDTOList(this IEnumerable<Showtime> showtimes)
        {
            return showtimes.Select(s => s.ToDTO());
        }
    }
}
