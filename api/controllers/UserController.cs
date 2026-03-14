using api.dto;
using api.entities;
using api.repositoties;
using Microsoft.AspNetCore.Mvc;

namespace api.controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppUser>>> GetUsers()
        {
            var users = await _userRepository.GetUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetUser(int id)
        {
            var user = await _userRepository.GetUser(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<AppUser>> AddUser([FromBody] AppUserDto userDto)
        {
            var user = new AppUser
            {
                UserName = userDto.UserName,
                Email = userDto.Email
            };
            var addedUser = await _userRepository.AddUser(user);
            return Ok(addedUser);
        }

        [HttpPut]
        public async Task<ActionResult<AppUser>> UpdateUser([FromBody] AppUserDto userDto)
        {
            if (userDto.Id == 0)
            {
                return BadRequest("User id is required");
            }
            var user = new AppUser
            {
                Id = userDto.Id,
                UserName = userDto.UserName,
                Email = userDto.Email
            };
            await _userRepository.UpdateUser(user);
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<AppUser>> DeleteUser(int id)
        {
            await _userRepository.DeleteUser(id);
            return Ok();
        }
    }
}