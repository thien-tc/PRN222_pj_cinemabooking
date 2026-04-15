using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Cinema.Core.Enums;
using Cinema.Core.Interfaces.Services;
using Cinema.Web.PagesViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cinema.Web.Pages.Booking
{
    public class ConfirmModel : PageModel
    {
       private readonly IAPPBookingService _bookingService;
        private readonly IVietQRService _vietQRService;


        public BookingDTO? Booking { get; set; }
        public string QRCode { get; set; } = "";
        public string TransferContent { get; set; } = "";


        public ConfirmModel(IAPPBookingService bookingService, IVietQRService vietQRService)
        {
            _bookingService = bookingService;
            _vietQRService = vietQRService;
        }

        public async Task<IActionResult> OnGetAsync(int bookingId)
        {
            Booking = await _bookingService.GetBookingByIdAsync(bookingId);
            if(Booking == null) return NotFound();

            if(Booking.Status == (int)BookingStatus.Pending)
            {
                QRCode = _vietQRService.GenerateQRUrlAsync(Booking.BookingId, Booking.TotalPrice ?? 0);
                TransferContent = $"DV{bookingId:D6}";
            }
            return Page();
        }

        public async Task<IActionResult> OnPostConfirmAsync(int bookingId)
        {
            await _bookingService.ConfirmBookingAsync(bookingId);
            return RedirectToPage("/Booking/Confirm", new { bookingId });
        }

        public async Task<IActionResult> OnPostCancelAsync(int bookingId)
        {
            var showtimeId = await _bookingService.CancelBooking2Async(bookingId);

            return RedirectToPage("/Booking/SelectSeat", new { showtimeId = showtimeId });
        }
    }
} 
