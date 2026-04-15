using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface IBookingSeatRepository: IRepository<BookingSeat>
    {
        Task<IEnumerable<int?>> GetBookedSeatIds(int showtimeid);
    }
}
