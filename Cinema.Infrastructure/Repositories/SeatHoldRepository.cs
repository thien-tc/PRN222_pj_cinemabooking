using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.Repositories
{
    public class SeatHoldRepository : Repository<SeatHold>, ISeatHoldRepository
    {
        public SeatHoldRepository(CinemaBookingDBContext context) : base(context)
        {
        }

        public async Task<IEnumerable<SeatHold>> GetExpireHoldsAsync(DateTime now)
        {
            return await _context.SeatHolds
                .Where(sh => sh.ExpireTime <= now)
                .ToListAsync();
        }

        public async Task<IEnumerable<int?>> GetHeldSeatIdsByShowId(int showtimeId)
        {
           var heldSeatIds = await _context.SeatHolds
                .Where(sh => sh.ShowtimeId == showtimeId && sh.ExpireTime > DateTime.Now)
                .Select(sh => sh.SeatId)
                .ToListAsync();
            return heldSeatIds;
        }

        public async Task<SeatHold?> GetSeatHoldsBySeatIdAndShowtimeId(int seatId, int showtimeId)
        {
            var exist =await _context.SeatHolds
                .Where(sh => sh.SeatId == seatId && sh.ShowtimeId == showtimeId && sh.ExpireTime > DateTime.Now)
                .FirstOrDefaultAsync();
            return exist;
        }
    }
}
