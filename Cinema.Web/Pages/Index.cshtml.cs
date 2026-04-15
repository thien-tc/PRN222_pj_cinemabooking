using Cinema.Application.Interfaces;
using Cinema.Web.PagesViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cinema.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IAPPMovieService _appMovieService;

    public HomePageViewModel ViewModel { get; set; } = new();
    
    public IndexModel(IAPPMovieService appMovieService, ILogger<IndexModel> logger)
    {
        _appMovieService = appMovieService;
        _logger = logger;
    }
    
    public async Task OnGetAsync()
    {
        try
        {
            ViewModel.NowShowingMovies = (await _appMovieService.GetNowShowingMoviesAsync()).ToList();
            ViewModel.ComingSoonMovies = (await _appMovieService.GetComingSoonMoviesAsync()).ToList();
        } 
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error loading homepage movie");
        }
    }
}
