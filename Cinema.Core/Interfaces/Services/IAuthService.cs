using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(string firstName, string lastName, string email, string password, string phoneNumer);
        Task<User?> LoginAsync(string email, string password);
        Task<User?> LoginGoogleAsync(string email, string fullname);
        Task<User?> GetUserByIdAsync(int userId);
        Task<bool> UpdateProfileUserAsync(int userId, User updateUser);
    }
}
