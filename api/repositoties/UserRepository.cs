using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.entities;

namespace api.repositoties
{
    public class UserRepository
    {
        // CRUD operations create read update delete
        // declare a list of users
        private static readonly List<AppUser> _users = new List<AppUser>
        {
            new AppUser { Id = 1, UserName = "kousay", Email = "Kousay@gmail.com" },
            new AppUser { Id = 2, UserName = "siwar", Email = "siwar@gmail.com" }
        };
        // get all users
        public List<AppUser> GetUsers()
        {
            return _users;
        }
        // get user by id
        public AppUser GetUser(int id)
        {
            return _users.FirstOrDefault(x => x.Id == id);
        }
        // get user by username
        public AppUser GetUser(string username)
        {
            return _users.FirstOrDefault(x => x.UserName == username);
        }
        // add user
        public AppUser AddUser(AppUser user)
        {
            _users.Add(user);
            return user;
        }
        // update user
        public void UpdateUser(AppUser user)
        {
            var existingUser = _users.FirstOrDefault(x => x.Id == user.Id);
            if (existingUser != null)
            {
                existingUser.UserName = user.UserName;
                existingUser.Email = user.Email;
            }
        }
        public void DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(x => x.Id == id);
            if (user != null)
            {
                _users.Remove(user);
            }
        }
    }
}