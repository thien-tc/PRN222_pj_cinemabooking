using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Cinema.Web.Pages.Booking
{
    [Authorize(policy: "CustomerOnly")]
    public class SelectSeatModel : PageModel
    {
        private readonly IAPPBookingService _bookingService;

        public int ShowtimeId { get; set; }
        public ShowtimeDTO? Showtime { get; set; }
        public MovieDTO? Movie { get; set; }
        public List<SeatDTO> Seats { get; set; } = new();

        [BindProperty]
        public List<int> SelectedSeatIds { get; set; } = new();


        public SelectSeatModel(IAPPBookingService bookingService)
        {
            _bookingService = bookingService;
        } 

        public async Task<IActionResult> OnGetAsync(int showtimeId)
        {
            ShowtimeId = showtimeId;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if(userIdClaim != null)
            {
                int userId = int.Parse(userIdClaim.Value);
                var pendingBooking = await _bookingService.GetPendingBookingAsync(userId, showtimeId);

                if (pendingBooking != null)
                {
                    // Có vé chưa thanh toán → Đá thẳng sang trang Confirm
                    return RedirectToPage("/Booking/Confirm", new { bookingId = pendingBooking.BookingId });
                }
            }

            // Load showtime info
            Showtime = await _bookingService.GetShowtimeByIdAsync(showtimeId);

            // Load Available seats
            Seats = (await _bookingService.GetAvailableSeatsAsync(showtimeId)).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int showtimeId)
        {
            // Check if User.Identity is null before accessing IsAuthenticated
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                string currentUrl = Request.Path + Request.QueryString;
                return RedirectToPage("/Auth/Login", new {returnUrl = currentUrl});
            } 

            if (!SelectedSeatIds.Any())
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất 1 ghế.");
                return Page();
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToPage("/Auth/Login");
            }
            int userId = int.Parse(userIdClaim.Value);


            try
            {
                // CreateBookingAsync returns BookingDTO, get BookingId to redirect
                var booking = await _bookingService.CreateBookingAsync(userId, showtimeId, SelectedSeatIds);
                return RedirectToPage("/Booking/Confirm", new { bookingId = booking.BookingId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Đặt vé thất bại: {ex.Message}");
                // Reload Seats to display the page
                Seats = (await _bookingService.GetAvailableSeatsAsync(showtimeId)).ToList();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostHoldSeatAsync([FromBody] HoldSeatRequest request)
        {
            var userClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if(userClaim == null)
            {
                return new JsonResult(new { success = false, message = "chưa đăng nhập" });
            }

            int userId = int.Parse(userClaim.Value);
            var userName = User.Identity?.Name ?? "Guest";

            var result = await _bookingService.HoldSeatAsync(request.SeatId, request.ShowtimeId, userId, userName);

            return new JsonResult(new
            {
                success = result,
                message = result ? "" : "Ghế đã có người giữ chỗ."
            });
        }

        public async Task<IActionResult> OnPostReleaseSeatAsync([FromBody] HoldSeatRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return new JsonResult(new { success = false });
            int userId = int.Parse(userIdClaim.Value);
            await _bookingService.ReleaseSeatAsync(request.SeatId, request.ShowtimeId, userId);
            return new JsonResult(new { success = true });
        }
    }
    public class HoldSeatRequest
    {
        public int SeatId {  get; set; }
        public int ShowtimeId {  get; set; }
    }
}
