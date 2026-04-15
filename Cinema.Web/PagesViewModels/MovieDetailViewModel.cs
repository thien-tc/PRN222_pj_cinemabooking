using Cinema.Application.DTOs;

namespace Cinema.Web.PagesViewModels
{
    public class MovieDetailViewModel
    {
        public MovieDTO? Movie {get; set; }

        public List<ShowtimeDTO> Showtimes { get; set; } = new();
        public DateTime SelectedDate { get; set; }
    }
}
