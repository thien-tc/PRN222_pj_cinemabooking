
using Cinema.Core.Entities;
using Cinema.Core.Enums;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;

namespace Cinema.Web.BackgroundsService
{
    public class BookingCleanUpService: BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
       
        public BookingCleanUpService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
           
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var realtimeService = scope.ServiceProvider.GetRequiredService<IRealtimeService>();
                var expiredBookings = await unitOfWork.BookingRepository
                    .FindAsync(b => b.Status == 0
                        && b.BookingTime.HasValue
                        && b.BookingTime.Value.AddMinutes(10) < DateTime.Now);
                foreach (var booking in expiredBookings)
                {
                    booking.Status = (int)BookingStatus.Cancelled;
                    if (booking.UserId.HasValue)
                    {
                        var title = "Vé đã bị hủy tự động";
                        var message = $"Đơn đặt vé #{booking.BookingId} của bạn đã bị hủy do quá thời gian thanh toán (10 phút).";

                        var cancelNotif = new Notification
                        {
                            UserId = booking.UserId.Value,
                            Title = title,
                            Message = message,
                            IsRead = false,
                            CreatedAt = DateTime.Now
                        };
                        await unitOfWork.NotificationRepository.AddAsync(cancelNotif);
                        await realtimeService.SendNotificationAsync(booking.UserId.Value, title, message);

                    }
                    unitOfWork.BookingRepository.Update(booking);
                    
                }
                await unitOfWork.SaveChangesAsync();
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
