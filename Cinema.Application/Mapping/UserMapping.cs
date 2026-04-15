using Cinema.Core.Entities;
using Cinema.Application.DTOs;

namespace Cinema.Application.Mapping
{
    public static class UserMapping
    {
        public static UserDTO? ToDTO(this User? user)
        {
            if(user == null) return null;
            return new UserDTO
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                RoleId = user.RoleId,
                RoleName = user.Role?.RoleName,
                CreatedAt = user.CreatedAt ?? DateTime.Now,
                IsActive = user.IsActive ?? true
            };
        }
    }
}