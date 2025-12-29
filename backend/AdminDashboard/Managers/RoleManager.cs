using AdminDashboard.ApplicationDbContext;
using AdminDashboard.IManagers;
using AdminDashboard.Models.Identity;
using AdminDashboard.Models.Roles;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AdminDashboard.Managers
{
    public class RoleManager : IRoleManager
    {
        private readonly IMapper _mapper;
        private AdminDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleManager(
            IMapper mapper,
            AdminDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager
            )
        {
            _mapper = mapper;
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task<bool> AddRole(string roleName)
        {
            roleName = roleName.ToLower();
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                return true;
            }
            var res = await _roleManager.CreateAsync(new IdentityRole { Name = roleName });
            return res.Succeeded;
        }

        public async Task<List<GetRolesResponse>> GetRoles()
        {
           return await _dbContext.Roles.Select(r=> new GetRolesResponse
            {
                Id = r.Id,
                Name = r.Name
            }).ToListAsync();
        }

        
    }
}
