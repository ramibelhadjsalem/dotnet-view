using api.entities;
using api.repositoties;
using Microsoft.AspNetCore.Mvc;

namespace api.controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _userRepository;

        public UserController()
        {
            _userRepository = new UserRepository();
        }

        [HttpGet]
        public ActionResult<IEnumerable<AppUser>> GetUsers()
        {
            var users = _userRepository.GetUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public ActionResult<AppUser> GetUser(int id)
        {
            var user = _userRepository.GetUser(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }  

        [HttpPost]
        public ActionResult<AppUser> AddUser(AppUser user)
        {
            var addedUser = _userRepository.AddUser(user);
            return Ok(addedUser);
        }    

        [HttpPut]
        public ActionResult<AppUser> UpdateUser(AppUser user)
        {
            _userRepository.UpdateUser(user);
            return Ok(user);
        }   

        [HttpDelete("{id}")]
        public ActionResult<AppUser> DeleteUser(int id)
        {
            _userRepository.DeleteUser(id);
            return Ok();
        }   
    }
}