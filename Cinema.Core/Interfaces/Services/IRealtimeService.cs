using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
    public interface IRealtimeService
    {
        Task NotifySeatHeldAsync(int showtimeId, int seatId, string userName);
        Task NotifySeatReleaseAsync(int showtimeId, int seatId);
        Task SendNotificationAsync(int userId, string title, string message);
    }
}
