using Cinema.Core.Entities;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(CinemaBookingDBContext context) : base(context)
        {
        }

        public Task<bool> CheckValidPassWord(string password, string passwordHash)
        {
            return Task.FromResult(BCrypt.Net.BCrypt.Verify(password, passwordHash));
        }

        public async Task<User?> GetInformationUser(string email)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
            return user;
        }

        public Task<string> HashPassword(string password)
        {
            return Task.FromResult(BCrypt.Net.BCrypt.HashPassword(password)!);
        }

    }
}
