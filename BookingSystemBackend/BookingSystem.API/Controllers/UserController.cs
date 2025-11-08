using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookingSystem.Domain.Interfaces;
using BookingSystem.Domain.Models;
using BookingSystem.DTO.Models;
using Nelibur.ObjectMapper;

namespace BookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserController(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }


        [HttpGet]
        public ActionResult<IEnumerable<UserDTO>> GetAllUsers()
        {
            var users = _userRepository.GetAllUsers();
            return Ok(users.Select(u => TinyMapper.Map<UserDTO>(u)));
        }


        [HttpGet("{id}")]
        public ActionResult<UserDTO> GetUserById(int id)
        {
            var user = _userRepository.GetUserById(id);
            if (user == null)
                return BadRequest();
            return Ok(TinyMapper.Map<UserDTO>(user));
        }


        [HttpPut("{id}")]
        public IActionResult EditUser(int id, [FromBody] UserDTO userDto)
        {
            if (id != userDto.Id)
                return BadRequest("ID mismatch!");

            try
            {
                var user = TinyMapper.Map<User>(userDto);
                _userRepository.UpdateUser(user);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _userRepository.GetUserById(id);
            if (user == null)
                return BadRequest();

            try
            {
                _userRepository.DeleteUser(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
