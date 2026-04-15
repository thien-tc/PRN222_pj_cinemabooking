using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Cinema.Application.Mapping;
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.Services
{
    public class APPMovieService: IAPPMovieService
    {
        private readonly IMovieService _domainMovieService;

        public APPMovieService(IMovieService domainMovieService)
        {
            _domainMovieService = domainMovieService;
        }

        public async Task<IEnumerable<MovieDTO>> GetNowShowingMoviesAsync()
        {
            var movies = await _domainMovieService.GetNowShowingMoviesAsync();
            return movies.ToDTOList();
        }
        public async Task<IEnumerable<MovieDTO>> GetComingSoonMoviesAsync()
        {
            var movies = await _domainMovieService.GetComingSoonMoviesAsync();
            return movies.ToDTOList();
        }
        public async Task<MovieDTO?> GetMovieByIdAsync(int id)
        {
            var movie = await _domainMovieService.GetMovieByIdAsync(id);
            return movie?.ToDTO();
        }
        public async Task<IEnumerable<MovieDTO>> GetAllMoviesAsync()
        {
            var movies = await _domainMovieService.GetAllMoviesAsync();
            return movies.ToDTOList();
        }
        public async Task<int> AddMovieAsync(CreateMovieDTO dto)
        {
            // 1. DTO -> Entity
            var movieEntity = dto.ToEntity();
            // 2. Gọi Domain Service ở Core để xử lý lưu
            var result = await _domainMovieService.AddMovieAsync(movieEntity);
            return result.MovieId;
        }
        public async Task UpdateMovieAsync(UpdateMovieDTO dto)
        {
            // 1. Lấy Entity hiện tại từ Core
            var movie = await _domainMovieService.GetMovieByIdAsync(dto.MovieId);
            if (movie == null) throw new Exception("Không tìm thấy phim");
            // 2. Cập nhật thông tin từ DTO vào Entity
            dto.CopyToEntity(movie);
            // 3. Gọi Core để thực hiện cập nhật nghiệp vụ
            await _domainMovieService.UpdateMovieAsync(movie);
        }
        public async Task DeleteMovieAsync(int id)
        {
            await _domainMovieService.DeleteMovieAsync(id);
        }
    }
}
