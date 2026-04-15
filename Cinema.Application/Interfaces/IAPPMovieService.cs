using Cinema.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.Interfaces
{
    public interface IAPPMovieService
    {
        Task<IEnumerable<MovieDTO>> GetNowShowingMoviesAsync();
        Task<IEnumerable<MovieDTO>> GetComingSoonMoviesAsync();
        Task<MovieDTO?> GetMovieByIdAsync(int id);
        Task<IEnumerable<MovieDTO>> GetAllMoviesAsync();
        Task<int> AddMovieAsync(CreateMovieDTO dto);
        Task UpdateMovieAsync(UpdateMovieDTO dto);
        Task DeleteMovieAsync(int id);
    }
}
