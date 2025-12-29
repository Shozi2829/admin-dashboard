using System.Threading.Tasks;
using AdminDashboard.IManagers;
using AdminDashboard.Managers;
using AdminDashboard.Models.Identity;
using AdminDashboard.Models.Roles;
using AdminDashboard.Models.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AdminDashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserManager _userManager;

        public UserController(IUserManager userManager, UserManager<ApplicationUser> user)
        {
            _userManager = userManager;
        }
        [HttpGet("GetUsers")]
        public async Task<ActionResult<IEnumerable<ApplicationUser>>> GetUsers()
        {
            var users = await _userManager.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost("AddUser")]
        public async Task<ActionResult<RegistrationResponse>> AddUsers(AddUserDto userDto)
        {
            var users = await _userManager.AddUser(userDto);
            return Ok(users);
        }

        [HttpPost("AssignRole")]
        public async Task<ActionResult> AssignRole(RemoveOrAssignRoleRequest request)
        {
            var response = await _userManager.AssignRole(request);
            if (response)
            {
                return Created();
            }
            return BadRequest();
        }

        [HttpPost("RemoveUserRole")]
        public async Task<ActionResult<IEnumerable<string>>> RemoveUserRole(RemoveOrAssignRoleRequest request)
        {
            await _userManager.RemoveUserRole(request);
            return Ok();
        }
    }
}
