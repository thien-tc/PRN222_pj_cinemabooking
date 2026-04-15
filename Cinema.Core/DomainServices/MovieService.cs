using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.DomainServices
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Movie>> GetNowShowingMoviesAsync()
        {
            return await _unitOfWork.MovieRepository.GetNowShowingMoviesWithGenresAsync();
        }

        public async Task<IEnumerable<Movie>> GetComingSoonMoviesAsync()
        {
            return await _unitOfWork.MovieRepository.GetComingSoonMoviesWithGenresAsync();
        }
        
        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _unitOfWork.MovieRepository.GetMovieWithDetailsByIdAsync(id);

        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _unitOfWork.MovieRepository.GetAllMoviesWithGenresAsync();
        }

        public async Task<Movie> AddMovieAsync(Movie movie)
        {
            await _unitOfWork.MovieRepository.AddAsync(movie);
            await _unitOfWork.SaveChangesAsync();
            return movie;
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            _unitOfWork.MovieRepository.Update(movie);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _unitOfWork.MovieRepository.GetByIdAsync(id);
            if (movie != null)
            {
                _unitOfWork.MovieRepository.Remove(movie);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
