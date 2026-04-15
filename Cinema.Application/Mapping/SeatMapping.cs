using Cinema.Application.DTOs;
using Cinema.Core.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Cinema.Application.Mapping
{
    public static class SeatMapping
    {
        public static SeatDTO ToDTO(this Seat seat)
        {
            return new SeatDTO
            {
                SeatId     = seat.SeatId,
                RoomId     = seat.RoomId,
                SeatRow    = seat.SeatRow,
                SeatNumber = seat.SeatNumber,
                SeatType   = seat.SeatType,
                IsAvailable = true  // nếu ghế được trả về từ GetAvailableSeatsAsync thì luôn available
            };
        }

        public static IEnumerable<SeatDTO> ToDTOList(this IEnumerable<Seat> seats)
            => seats.Select(s => s.ToDTO());
    }
}
