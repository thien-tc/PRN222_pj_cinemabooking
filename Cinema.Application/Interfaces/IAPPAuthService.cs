    using Cinema.Application.DTOs;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Cinema.Application.Interfaces
    {
        public interface IAPPAuthService
        {
            Task<bool> RegisterAsync(string firstName, string lastName, string email, string password, string phone);
            Task<UserDTO?> LoginAsync(string email, string password);
            Task<UserDTO?> LoginGoogleAsync(string email, string fullname);
            Task<UserDTO?> GetUserByIdAsync(int userId);
            Task<bool> UpdateProfileUserAsync(int userId, UserDTO updateUser);

        }
    }
