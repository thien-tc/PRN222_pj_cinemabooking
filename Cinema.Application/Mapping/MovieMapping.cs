using Cinema.Application.DTOs;
using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.Mapping
{
    public static class MovieMapping
    {
        public static MovieDTO ToDTO(this Movie movie)
        {
            return new MovieDTO
            {
                MovieId = movie.MovieId,
                Title = movie.Title,
                Description = movie.Description,
                Duration = movie.Duration,
                PosterUrl = movie.PosterUrl,
                TrailerUrl = movie.TrailerUrl,
                ReleaseDate = movie.ReleaseDate,
                Status = movie.Status,
                Genres = movie.Genres.Select(g => g.GenreName ?? "").ToList()
            };
        }
        public static IEnumerable<MovieDTO> ToDTOList(this IEnumerable<Movie> movies)
        {
            return movies.Select(m => m.ToDTO());
        }
        // Map từ CreateDTO -> Entity mới
        public static Movie ToEntity(this CreateMovieDTO dto)
        {
            return new Movie
            {
                Title = dto.Title,
                Description = dto.Description,
                Duration = dto.Duration,
                PosterUrl = dto.PosterUrl,
                TrailerUrl = dto.TrailerUrl,
                ReleaseDate = dto.ReleaseDate,
                Status = dto.Status,
                CreatedAt = DateTime.Now
            };
        }

        // Map từ UpdateDTO -> Entity có sẵn
        public static void CopyToEntity(this UpdateMovieDTO dto, Movie movie)
        {
            movie.Title = dto.Title;
            movie.Description = dto.Description;
            movie.Duration = dto.Duration;
            movie.PosterUrl = dto.PosterUrl;
            movie.TrailerUrl = dto.TrailerUrl;
            movie.ReleaseDate = dto.ReleaseDate;
            movie.Status = dto.Status;
            movie.CreatedAt = DateTime.Now;
        }
    }
}
