using Microsoft.AspNetCore.Mvc;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolClinicApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAllUsers()
        {
            var users = await _service.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _service.GetUser(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<User>> PostUser([FromBody] User user)
        {
            var createdUser = await _service.PostUser(user);
            return Ok(createdUser);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<User>> PutUser(int id, [FromBody] User user)
        {
            var updatedUser = await _service.PutUser(id, user);
            return Ok(updatedUser);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _service.DeleteUser(id);
            if (!success) return BadRequest("Failed to delete user");
            return Ok("Deleted successfully");
        }
    }
}
