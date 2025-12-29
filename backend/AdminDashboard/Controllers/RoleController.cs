using AdminDashboard.IManagers;
using AdminDashboard.Models.Roles;
using AdminDashboard.Models.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AdminDashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleManager _rolemanager;

        public RoleController(IRoleManager roleManager)
        {
            _rolemanager = roleManager;
        }

        [HttpPost("AddRole")]
        public async Task<ActionResult<RegistrationResponse>> AddUsers(AddRoleRequest addRole)
        {
            var res = await _rolemanager.AddRole(addRole.Name);
            if (res)
            {
                return Created();
            }
            return BadRequest();
        }

        [HttpGet("GetRoles")]
        public async Task<ActionResult<IEnumerable<string>>> GetRoles()
        {
            var roles = await _rolemanager.GetRoles();
            if (roles != null && roles.Any())
            {
                return Ok(roles);
            }
            return BadRequest();
        }

        
    }
}
