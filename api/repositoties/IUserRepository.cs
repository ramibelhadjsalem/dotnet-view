using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.entities;

namespace api.repositoties
{
    public interface IUserRepository
    {
        Task<List<AppUser>> GetUsers();
        Task<AppUser?> GetUser(int id);
        Task<AppUser?> GetUser(string username);
        Task<AppUser> AddUser(AppUser user);
        Task<AppUser?> UpdateUser(AppUser user);
        Task DeleteUser(int id);
    }
}