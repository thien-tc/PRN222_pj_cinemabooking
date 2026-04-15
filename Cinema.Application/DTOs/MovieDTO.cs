using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.DTOs
{
    public class MovieDTO
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? Duration { get; set; }
        public string? PosterUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public int? Status { get; set; }
        public List<string> Genres { get; set; } = new();

        public string DurationDisplay => Duration.HasValue ? $"{Duration/60} h {Duration % 60} m" : "N/A";

        public string StatusDisplay => Status switch
        {
            0 => "Now Showing",
            1 => "Coming Soon",
            2 => "Ended",
            _ => "Unknown"
        };
    }
}
