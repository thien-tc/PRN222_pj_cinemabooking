using Cinema.Core.Interfaces.Services;
using Cinema.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.ExternalService
{
    public class SignalRRealtimeService: IRealtimeService
    {
        private readonly IHubContext<SeatHub> _seatHub;
        private readonly IHubContext<NotificationHub> _notificationHub;

        public SignalRRealtimeService(IHubContext<SeatHub> seatHub, IHubContext<NotificationHub> notificationHub)
        {
            _seatHub = seatHub;
            _notificationHub = notificationHub;
        }

        public async Task NotifySeatHeldAsync(int showtimeId, int seatId, string userName)
        {
            await _seatHub.Clients
                .Group($"showtime-{showtimeId}")
                .SendAsync("SeatHeld", seatId, userName);
        }

        public async Task NotifySeatReleaseAsync(int showtimeId, int seatId)
        {
            await _seatHub.Clients
                .Group($"showtime-{showtimeId}")
                .SendAsync("SeatReleased", seatId);
        }

        public async Task SendNotificationAsync(int userId, string title, string message)
        {
            await _notificationHub.Clients
               .Group($"user-{userId}")
               .SendAsync("ReceiveNotification", title, message);
        }
    }
}
