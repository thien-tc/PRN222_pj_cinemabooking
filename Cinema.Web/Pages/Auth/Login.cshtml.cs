using Cinema.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;


namespace Cinema.Web.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IAPPAuthService _appAuthService;

        public LoginModel(IAPPAuthService appAuthService)
        {
            _appAuthService = appAuthService;
            Email = string.Empty;
            Password = string.Empty;
        }

        [BindProperty(SupportsGet = true)]
        public string Email { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Password { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _appAuthService.LoginAsync(Email, Password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng");
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.RoleId == 3 ? "Customer" : "Other")
            };
            var ClaimIdentity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(ClaimIdentity));

            if (!string.IsNullOrEmpty(user.Email))
            {
                HttpContext.Session.SetString("UserEmail", user.Email);
            }

            if (!string.IsNullOrEmpty(user.FullName))
            {
                HttpContext.Session.SetString("UserName", user.FullName);
            }

            if(!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }
            return RedirectToPage("/Index");
        }
        public IActionResult OnGetLoginGoogle()
        {
            var redirectURL = Url.Page("/Auth/Login", "GoogleResponse", new {returnUrl = ReturnUrl});
            var properties = new AuthenticationProperties
            {
                RedirectUri = redirectURL,
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);

        }

        public async Task<IActionResult> OnGetGoogleResponseAsync()
        {
            var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (!result.Succeeded)
            {
                return RedirectToPage("/Auth/Login");

            }
            var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;
            var name = result.Principal.FindFirst(ClaimTypes.Name)?.Value;

            if (email == null)
            {
                return RedirectToPage("/Auth/Login");
            }
            var user = await _appAuthService.LoginGoogleAsync(email, name);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Đăng nhập bằng google không thành công");
                return RedirectToPage("/Auth/Login");   
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.RoleId == 3 ? "Customer" : "Other")
            };
            var ClaimIdentity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(ClaimIdentity));



            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
            HttpContext.Session.SetString("UserName", user.FullName ?? "");

            if(!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }
            return RedirectToPage("/Index");

        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            // Xóa Cookie Authentication
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Xóa Session
            HttpContext.Session.Clear();

            return RedirectToPage("/Index");
        }
    }
}
