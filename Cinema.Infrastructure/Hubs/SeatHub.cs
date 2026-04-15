using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.Hubs
{
    public class SeatHub: Hub
    {
        public async Task JoinShowtimeGroup(int showtimeId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"showtime-{showtimeId}");
        }

        public async Task LeaveShowtimeGroup(int showtimeId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"showtime-{showtimeId}");
        }
    }
}
