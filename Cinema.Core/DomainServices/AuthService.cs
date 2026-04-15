using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.DomainServices
{
    public class AuthService: IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            var user = await _unitOfWork.UserRepository.GetInformationUser(email);
            if (user == null || user.PasswordHash == null || !await _unitOfWork.UserRepository.CheckValidPassWord(password, user.PasswordHash))
            {
                return null;
            }
            return user;
        }
            

        public async Task<bool> RegisterAsync(string firstName, string lastName, string email, string password, string phoneNumer)
        {
            var existing = await _unitOfWork.UserRepository.FirstOrDefaultAsync(u => u.Email == email);
            if(existing != null)
            {
                return false;
            }

            var user = new User
            {
                FullName = $"{firstName} {lastName}".Trim(),
                Email = email,
                Phone = phoneNumer,
                PasswordHash = await _unitOfWork.UserRepository.HashPassword(password),
                RoleId = 3,
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            await _unitOfWork.UserRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<User?> LoginGoogleAsync(string email, string fullname)
        {
            var user = await _unitOfWork.UserRepository.FirstOrDefaultAsync(u => u.Email == email);
            if (user != null && !string.IsNullOrEmpty(user.PasswordHash))
            {
                return null; // phân biệt với những tài khoản đăng ký bằng email và password
            }
            if (user != null && string.IsNullOrEmpty(user.PasswordHash))
            {
                return user;
            }
            // nếu chưa có email nào được đăng ký bằng google hoặc bằng emai/ password

            var newUser = new User
            {
                Email = email,
                FullName = fullname,
                PasswordHash = null,
                RoleId = 3,
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            await _unitOfWork.UserRepository.AddAsync(newUser);
            await _unitOfWork.SaveChangesAsync();
            return newUser;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _unitOfWork.UserRepository.GetByIdAsync(userId);
        }

        public async Task<bool> UpdateProfileUserAsync(int userId, User updateUser)
        {
            var userInDb = await _unitOfWork.UserRepository.GetByIdAsync(userId);

            if (userInDb == null) return false;

            userInDb.FullName = updateUser.FullName;
            userInDb.Phone = updateUser.Phone;

            _unitOfWork.UserRepository.Update(userInDb);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
