using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Cinema.Core.Enums;
using Cinema.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Cinema.Web.Pages.Account
{
    [Authorize(policy: "CustomerOnly")]
    public class MyBookingsModel : PageModel
    {
        private readonly IAPPBookingService _bookingService;
        private readonly IQRCodeService _qrCodeService;

        public List<BookingDTO> UpcomingBookings { get; set; } = new();
        public List<BookingDTO> PastBookings { get; set; } = new();
        public Dictionary<int, string> BookingQRCodes { get; set; } = new();

        public MyBookingsModel(IAPPBookingService bookingService, IQRCodeService qrCodeService)
        {
            _bookingService = bookingService;
            _qrCodeService = qrCodeService;
        }

        public async Task OnGetAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if(int.TryParse(userIdClaim, out int userId))
            {

                var allBookings = await _bookingService.GetUserBookingsAsync(userId);
                // booking đã chuyển tiền + timer ở tương lai

                UpcomingBookings = allBookings
                    .Where(b => b.Status == (int)BookingStatus.Confirmed && b.StartTime >= DateTime.Now)
                    .OrderBy(b => b.StartTime).ToList();

                // Vé đã xem hoặc hủy 
                PastBookings = allBookings
                    .Where(b => b.Status == (int)BookingStatus.Cancelled || (b.Status == 1 && b.StartTime < DateTime.Now))
                    .OrderByDescending(b => b.BookingTime).ToList();

                // tạo QR
                foreach(var booking in UpcomingBookings)
                {
                    var secureCode = _qrCodeService.GenerateSecureTicketCode(booking.BookingId, userId);
                    BookingQRCodes[booking.BookingId] = _qrCodeService.GenerateQRCodeBase64(secureCode);
                }
            }
        }
    }
}
