using Cinema.Application.DTOs;
using Cinema.Core.Entities;
using Cinema.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.Mapping
{
    public static class BookingMapping
    {
        public static BookingDTO ToDTO(this Booking booking)
        {
            return new BookingDTO
            {
                BookingId = booking.BookingId,
                UserId = booking.UserId,
                UserName = booking.User?.FullName,
                ShowtimeId = booking.ShowtimeId,
                MovieTitle = booking.Showtime?.Movie?.Title,
                MovieImage = booking.Showtime?.Movie?.PosterUrl,
                RoomName = booking.Showtime?.Room?.RoomName,
                StartTime = booking.Showtime?.StartTime,
                BookingTime = (DateTime)booking.BookingTime,
                TotalPrice = booking.TotalPrice,
                Status = (int?)booking.Status,
                Seats = booking.BookingSeats.Select(bs => new BookingSeatDTO
                {
                    BookingSeatId = bs.BookingSeatId,
                    SeatLabel = $"{bs.Seat?.SeatRow}{bs.Seat?.SeatNumber}",
                    SeatTypeDisplay = (SeatType?)bs.Seat?.SeatType switch
                    {
                      SeatType.Standard  => "Ghế thường",
                      SeatType.VIP => "Ghế VIP",
                      SeatType.Couple => "Ghế đôi",
                        _ => "N/A"
                    },
                    Price = bs.Price,
                    TicketCode = bs.TicketCode,
                    TicketStatus = (int?)bs.TicketStatus
                }).ToList()
            };
        }
        public static IEnumerable<BookingDTO> ToDTOList(this IEnumerable<Booking> bookings)
            => bookings.Select(b => b.ToDTO());
    }
}
