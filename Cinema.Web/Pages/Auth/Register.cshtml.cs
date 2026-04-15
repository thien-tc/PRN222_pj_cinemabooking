using Cinema.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Cinema.Web.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly IAPPAuthService _appAuthService;

        public RegisterModel(IAPPAuthService appAuthService)
        {
            _appAuthService = appAuthService;
        }

        [BindProperty]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Phone { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        [BindProperty]
        public string OTPInput { get; set; } = string.Empty;


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Mật khẩu xác nhận không khớp");
                return Page();
            }

            var sessionOTP = HttpContext.Session.GetString("RegisterOTP");
            if(OTPInput != sessionOTP)
            {
                ModelState.AddModelError(string.Empty, "Mã xác thực không chính xác");
                return Page();
            }

            var isSuccess = await _appAuthService.RegisterAsync(
                FirstName,
                LastName,
                Email,
                Password,
                Phone
                );

            if (!isSuccess)
            {
                ModelState.AddModelError(string.Empty, "Email đã tồn tại hoặc đăng ký thất bại");
                return Page();
            }
            return RedirectToPage("/Auth/Login");
        }

        // hàm tạo và gửi OTP trực tiếp
        public async Task<JsonResult> OnPostSendOTPAsync(string email)
        {
            try
            {
                string otp = new Random().Next(100000, 999999).ToString();

                HttpContext.Session.SetString("RegisterOTP", otp);

                // gửi Mail trực tiếp dùng MailKit
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("CineVerse", "thientc108.work@gmail.com"));
                message.To.Add(new MailboxAddress("", email));
                message.Subject = "Xác nhận OTP Đăng ký";

                message.Body = new TextPart("html") { Text = $"Mã OTP của bạn là:<b> {otp} </b>" };

                using var client = new SmtpClient();
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync("thientc108.work@gmail.com", "rzer ciqi dobu acov");
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return new JsonResult(new { success = true });

            } catch(Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }
    }
}
