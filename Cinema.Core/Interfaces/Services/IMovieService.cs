using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetNowShowingMoviesAsync();
        Task<IEnumerable<Movie>> GetComingSoonMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie> AddMovieAsync(Movie movie);
        Task UpdateMovieAsync(Movie movie);
        Task DeleteMovieAsync(int id);

    }
}
