using Cinema.Application.Interfaces;
using Cinema.Web.PagesViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cinema.Web.Pages.Movies
{
    public class DetailModel : PageModel
    {
        private readonly IAPPMovieService _movieService;
        private readonly IAPPBookingService _bookingService;

        public MovieDetailViewModel ViewModel { get; set; } = new();

        public DetailModel(IAPPMovieService movieService, IAPPBookingService bookingService)
        {
            _movieService = movieService;
            _bookingService = bookingService;
        }
        public async Task<IActionResult> OnGetAsync(int id, string? date = null)
        {
            ViewModel.Movie = await _movieService.GetMovieByIdAsync(id);
            if (ViewModel.Movie == null) return NotFound();

            if (DateTime.TryParse(date, out var parseDate))
            {
                ViewModel.SelectedDate = parseDate;
            }
            else
            {
                ViewModel.SelectedDate = DateTime.Today;
            }

            ViewModel.Showtimes = (await _bookingService.GetShowtimesByMovieAsync(id, ViewModel.SelectedDate)).ToList();

            return Page(); 
        }
        
    }
}
