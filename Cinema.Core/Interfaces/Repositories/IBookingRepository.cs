using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface IBookingRepository: IRepository<Booking>
    {
        Task<Booking?> GetBookingWithDetailAsync(int bookingId);
        Task<IEnumerable<Booking>> GetUserBookingsWithDetailAsync(int userId);
    }
}
