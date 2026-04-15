using Cinema.Application.DTOs;

namespace Cinema.Web.PagesViewModels
{
    public class HomePageViewModel
    {
        public List<MovieDTO> NowShowingMovies { get; set; } = new();
        public List<MovieDTO> ComingSoonMovies { get; set; } = new();
    }
}
