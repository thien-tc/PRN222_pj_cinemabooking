using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface ISeatHoldRepository: IRepository<SeatHold>
    {
        Task<IEnumerable<int?>> GetHeldSeatIdsByShowId(int showtimeId);
        Task<SeatHold?> GetSeatHoldsBySeatIdAndShowtimeId(int seatId, int showtimeId);

        Task<IEnumerable<SeatHold>> GetExpireHoldsAsync(DateTime now);
    }

   
}
