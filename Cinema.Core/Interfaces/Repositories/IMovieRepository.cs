using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface IMovieRepository: IRepository<Movie>
    {
        Task<IEnumerable<Movie>> GetNowShowingMoviesWithGenresAsync();
        Task<IEnumerable<Movie>> GetComingSoonMoviesWithGenresAsync();
        Task<Movie?> GetMovieWithDetailsByIdAsync(int id);
        Task<IEnumerable<Movie>> GetAllMoviesWithGenresAsync();
    }
}
