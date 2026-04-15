using Cinema.Core.Entities;
using Cinema.Core.Enums;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.ExternalService
{
    public class SePayWebHookService
    {
        private readonly IBookingService _bookingService;
        private readonly IRealtimeService _realtimeService;
        private readonly IUnitOfWork _unitOfWork;

        public SePayWebHookService(IBookingService bookingService, IRealtimeService realtimeService, IUnitOfWork unitOfWork)
        {
            _bookingService = bookingService;
            _realtimeService = realtimeService;
            _unitOfWork = unitOfWork;
        }

        public async Task ProcessTransactionAsync(string content, string transferType, decimal transferAmount)
        {
            if (transferType != "in") return;

            var match = Regex.Match(content, @"DV(\d+)");
            if (!match.Success || !int.TryParse(match.Groups[1].Value, out int bookingId)) return;

            var booking = await _bookingService.GetBookingByIdAsync(bookingId);
            if(booking == null || booking.Status != (int)BookingStatus.Pending ) return;
            // chưa lưu vào bảng payment
            await _bookingService.ConfirmBookingAsync(bookingId);
            if (booking.UserId.HasValue)
            {
                var title = "Thanh toán thành công!";
                var message = $"Vé #{bookingId} đã được thanh toán {transferAmount:N0}đ. Vui lòng kiểm tra Vé của tôi.";

                var notif = new Notification
                {
                    UserId = booking.UserId.Value,
                    Title = title,
                    Message = message,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                await _unitOfWork.NotificationRepository.AddAsync(notif);

                await _unitOfWork.SaveChangesAsync();

                await _realtimeService.SendNotificationAsync(booking.UserId.Value, title, message);
            }
            Console.WriteLine($"[Sepay] booking{bookingId} confirm!");
        }
    }
}
