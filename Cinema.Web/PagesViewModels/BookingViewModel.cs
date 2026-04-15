using Cinema.Application.DTOs;

namespace Cinema.Web.PagesViewModels
{
    public class BookingViewModel
    {
        public ShowtimeDTO? ShowTime { get; set; }
        public MovieDTO? Movie { get; set; }
        public List<SeatDTO> Seats { get; set; } = new();
        public List<int> SelectedSeatIds { get; set; } = new();

    }
}
