using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface ISeatRepository: IRepository<Seat>
    {
        //Task<IEnumerable<Seat>> GetAvailableSeatsWithDetailAsync(int showtimeId);
    }
}
