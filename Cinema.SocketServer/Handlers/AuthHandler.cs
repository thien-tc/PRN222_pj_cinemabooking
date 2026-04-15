using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cinema.TcpServer.Handlers
{
    public class AuthHandler
    {
        private readonly IAuthService _authService;

        public AuthHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<string> HandleLoginAsync(string[] parts)
        {
            if(parts.Length < 3)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Thiếu tham số đăng nhập" });
            }

            string email = parts[1];
            string password = parts[2];

            try
            {
                var userResult = await _authService.LoginAsync(email, password);
                if(userResult != null)
                {
                    if(userResult.RoleId == 1 || userResult.RoleId == 2 || userResult?.Role?.RoleName == "Admin" || userResult?.Role?.RoleName == "Staff")
                    {
                        string sessionToken = Guid.NewGuid().ToString();
                        return JsonSerializer.Serialize(new
                        {
                            Status = "OK",
                            Role = userResult?.Role?.RoleName,
                            Token = sessionToken,
                            FullName = userResult?.FullName
                        });
                    }
                    else
                    {
                        return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Bạn không có quyền truy cập hệ thống cho nhân viên!" });
                    }
                   
                }
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = "Sai Email, mật khẩu tài khoản" });
            }
            catch(Exception ex)
            {
                return JsonSerializer.Serialize(new { Status = "ERROR", Message = " lỗi hệ thống : " + ex.Message });
            }
        }
    }
}
