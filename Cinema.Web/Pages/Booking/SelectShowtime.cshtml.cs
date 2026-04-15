using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cinema.Web.Pages.Booking
{
    public class SelectShowtimeModel : PageModel
    {
        private readonly IAPPMovieService _movieService;
        private readonly IAPPBookingService _bookingService;

        [BindProperty(SupportsGet = true)]
        public int MovieId { get; set; }

        public MovieDTO? Movie { get; set; }
        public List<ShowtimeDTO> Showtimes { get; set; } = new();
        public DateTime? SelectedDate { get; set; }

        public SelectShowtimeModel(IAPPMovieService movieService, IAPPBookingService bookingService)
        {
            _movieService = movieService;
            _bookingService = bookingService;

        }

        public async Task<IActionResult> OnGetAsync(int movieId, string? date = null)
        {
            MovieId = movieId;
            Movie = await _movieService.GetMovieByIdAsync(movieId);
            if(Movie == null)
            {
                return NotFound();
            }

            SelectedDate = DateTime.TryParse(date, out var parseDate) ? parseDate : DateTime.Today;
            Showtimes = (await _bookingService.GetShowtimesByMovieAsync(movieId, SelectedDate)).ToList();

            return Page();

        }
    }
}
