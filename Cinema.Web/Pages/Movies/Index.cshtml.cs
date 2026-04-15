using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cinema.Web.Pages.Movies
{
    public class IndexModel : PageModel
    {
        private readonly IAPPMovieService _movieService;

        public List<MovieDTO> AllMovie { get; set; } = new();
        public IndexModel(IAPPMovieService movieService)
        {
            _movieService = movieService;
        }


       
        public async Task OnGetAsync()
        {
            AllMovie = (await _movieService.GetAllMoviesAsync()).ToList();
        }
    }
}
