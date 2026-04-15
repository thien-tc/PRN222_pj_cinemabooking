using Cinema.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Core.Interfaces.Repositories
{
    public interface IUserRepository: IRepository<User>
    {
        Task<User?> GetInformationUser(string email);
        Task<bool> CheckValidPassWord(string password, string passwordHash);
        Task<string> HashPassword(string password);
    }
}
