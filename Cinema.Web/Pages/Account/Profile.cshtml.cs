using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Cinema.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using System.Security.Claims;

namespace Cinema.Web.Pages.Account
{
    [Authorize(policy: "CustomerOnly")]
    public class ProfileModel : PageModel
    {
        private readonly IAPPAuthService _authService;
        private readonly IAPPBookingService _bookingService;

        public ProfileModel(IAPPAuthService authService, IAPPBookingService bookingService)
        {
            _authService = authService;
            _bookingService = bookingService;
        }
        [BindProperty]
        public UserDTO? UserProfile { get; set; }
        public int TotalBookings { get; set; }
        public int CompletedBookings { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId))
            {
                UserProfile = await _authService.GetUserByIdAsync(userId);
                if (UserProfile == null) return NotFound();
                var allsBookings = await _bookingService.GetUserBookingsAsync(userId);
                TotalBookings = allsBookings.Count();

                CompletedBookings = allsBookings.Count(b=> b.Status == (int)BookingStatus.Confirmed);
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId))
            {
                var isUpdated = await _authService.UpdateProfileUserAsync(userId, UserProfile);
                if (isUpdated)
                {
                    SuccessMessage = "Profile updated successfully";
                    UserProfile = await _authService.GetUserByIdAsync(userId);
                }
                else
                {
                    ErrorMessage = "Failed to update profile";
                }

                // Nạp lại số liệu thống kê sau khi post sửa
                var allBookings = await _bookingService.GetUserBookingsAsync(userId);
                TotalBookings = allBookings.Count();
                CompletedBookings = allBookings.Count(b => b.Status == (int)BookingStatus.Confirmed);
            }
            return Page();
        }
    }
}
