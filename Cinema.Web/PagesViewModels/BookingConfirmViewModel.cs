using Cinema.Application.DTOs;

namespace Cinema.Web.PagesViewModels
{
    public class BookingConfirmViewModel
    {
        public BookingDTO? Booking { get; set; }
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }

    }
}
