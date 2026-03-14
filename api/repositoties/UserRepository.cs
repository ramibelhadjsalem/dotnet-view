using api.data;
using api.entities;
using Microsoft.EntityFrameworkCore;

namespace api.repositoties
{
    public class UserRepository(ApplicationContext context) : IUserRepository
    {

        // get all users
        public async Task<List<AppUser>> GetUsers()
        {
            return await context.Users.ToListAsync();
        }
        // get user by id
        public async Task<AppUser?> GetUser(int id)
        {
            return await context.Users.FirstOrDefaultAsync(x => x.Id == id);
        }
        // get user by username
        public async Task<AppUser?> GetUser(string username)
        {
            return await context.Users.FirstOrDefaultAsync(x => x.UserName == username);
        }
        // add user
        public async Task<AppUser> AddUser(AppUser user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }
        // update user
        public async Task<AppUser?> UpdateUser(AppUser user)
        {
            var existingUser = await context.Users.FirstOrDefaultAsync(x => x.Id == user.Id);
            if (existingUser != null)
            {
                existingUser.UserName = user.UserName;
                existingUser.Email = user.Email;
                await context.SaveChangesAsync();
                return existingUser;
            }
            return null;


        }
        public async Task DeleteUser(int id)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user != null)
            {
                context.Users.Remove(user);
                await context.SaveChangesAsync();
            }
        }
    }
}