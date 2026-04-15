using Cinema.Application.DTOs;
using Cinema.Application.Interfaces;
using Cinema.Application.Mapping;
using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Application.Services
{
    public class APPAuthService : IAPPAuthService
    {
        private readonly IAuthService _domainAuthService;

        public APPAuthService(IAuthService authService)
        {
            _domainAuthService = authService;
        }

        public async Task<UserDTO?> LoginAsync(string email, string password)
        {
            var user = await _domainAuthService.LoginAsync(email, password);
            return user.ToDTO();
        }

        public async Task<bool> RegisterAsync(string firstName, string lastName, string email, string password, string phone)
        {
            return await _domainAuthService.RegisterAsync(firstName, lastName, email, password, phone);
        }

        public async Task<UserDTO?> LoginGoogleAsync(string email, string fullname)
        {
            var newUser = await _domainAuthService.LoginGoogleAsync(email, fullname);
            return newUser.ToDTO();
        }

        public async Task<UserDTO?> GetUserByIdAsync(int userId)
        {
            var user = await _domainAuthService.GetUserByIdAsync(userId);
            return user.ToDTO();
        }

        public async Task<bool> UpdateProfileUserAsync(int userId, UserDTO updateUser)
        {
            var updateUserE = new User
            {
                FullName = updateUser.FullName,
                Phone = updateUser.Phone,
            };
            return await _domainAuthService.UpdateProfileUserAsync(userId, updateUserE);
        }
    }
}
