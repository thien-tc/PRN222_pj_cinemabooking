
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;

namespace Cinema.Web.BackgroundsService
{
    public class SeatHoldCleanupService: BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public SeatHoldCleanupService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();

                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var realtime = scope.ServiceProvider.GetRequiredService<IRealtimeService>();

                var expiredHolds = await unitOfWork.SeatHoldRepository.GetExpireHoldsAsync(DateTime.Now);

                foreach(var hold in expiredHolds)
                {
                    if(hold.ShowtimeId.HasValue && hold.SeatId.HasValue)
                    {
                        await realtime.NotifySeatReleaseAsync(hold.ShowtimeId.Value, hold.SeatId.Value);

                    }
                }

                unitOfWork.SeatHoldRepository.RemoveRange(expiredHolds);
                await unitOfWork.SaveChangesAsync();

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
