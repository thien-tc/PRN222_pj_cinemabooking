using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.Repositories
{
    public class GenreRepository: Repository<Genre>, IGenreRepository
    {
        public GenreRepository(CinemaBookingDBContext context) : base(context) { }

    }
}
