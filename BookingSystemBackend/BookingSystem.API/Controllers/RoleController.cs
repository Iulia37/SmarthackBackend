using BookingSystem.Domain.Interfaces;
using BookingSystem.Domain.Models;
using BookingSystem.DTO.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nelibur.ObjectMapper;

namespace BookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IConfiguration _configuration;

        public RoleController(IRoleRepository roleRepository, IConfiguration configuration)
        {
            _roleRepository = roleRepository;
            _configuration = configuration;
        }


        [HttpGet]
        public ActionResult<IEnumerable<RoleDTO>> GetAllRoles()
        {
            var roles = _roleRepository.GetAllRoles();
            return Ok(roles.Select(r => TinyMapper.Map<RoleDTO>(r)));
        }


        [HttpGet("{id}")]
        public ActionResult<RoleDTO> GetRoleById(int id)
        {
            var role = _roleRepository.GetRoleById(id);
            if (role == null)
                return BadRequest();
            return Ok(TinyMapper.Map<RoleDTO>(role));
        }


        [HttpPost]
        public IActionResult CreateRole([FromBody] RoleDTO roleDto)
        {
            try
            {
                var role = TinyMapper.Map<Role>(roleDto);
                _roleRepository.AddRole(role);
                return CreatedAtAction(nameof(GetRoleById), new { id = role.Id }, TinyMapper.Map<RoleDTO>(role));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult EditRole(int id, [FromBody] RoleDTO roleDto)
        {
            if (id != roleDto.Id)
                return BadRequest("ID mismatch!");

            try
            {
                var role = TinyMapper.Map<Role>(roleDto);
                _roleRepository.UpdateRole(role);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var role = _roleRepository.GetRoleById(id);
            if (role == null)
                return BadRequest();

            try
            {
                _roleRepository.DeleteRole(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
