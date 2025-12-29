using System.Data;
using AdminDashboard.ApplicationDbContext;
using AdminDashboard.IManagers;
using AdminDashboard.Models.Identity;
using AdminDashboard.Models.Roles;
using AdminDashboard.Models.Users;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AdminDashboard.Managers
{
    public class UserManager : IUserManager
    {
        private readonly IMapper _mapper;
        private readonly AdminDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserManager(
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
        public async Task<RegistrationResponse> AddUser(AddUserDto request)
        {
            //var user = _mapper.Map<ApplicationUser>(request);

            var existingUser = await _userManager.FindByNameAsync(request.UserName);

            if (existingUser != null)
            {
                throw new Exception($"Username '{request.UserName}' already exists.");
            }

            var user = new ApplicationUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.UserName,
                EmailConfirmed = true
            };

            var existingEmail = await _userManager.FindByEmailAsync(request.Email);

            if (existingEmail == null)
            {
                var result = await _userManager.CreateAsync(user, request.Password);

                if (result.Succeeded)
                {
                    //var mapped = _mapper.Map<AddUserDto>(user);
                    //await AddUser(mapped);
                    var response = await _userManager.AddToRoleAsync(user, "user");

                    return new RegistrationResponse() { UserId = user.Id };
                }
                else
                {
                    throw new Exception($"{result.Errors}");
                }
            }
            else
            {
                throw new Exception($"Email {request.Email} already exists.");
            }
        }

        public async Task<bool> AssignRole(RemoveOrAssignRoleRequest request)
        {
            var role = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == request.RoleId);
            //if(!await _roleManager.RoleExistsAsync(roleId))
            //{
            //    throw new Exception($"Role with id {roleId} does not exist.");
            //}
            var user = await _userManager.FindByIdAsync(request.UserId);

            if ((user is null))
            {
                throw new Exception($"User with id {request.UserId} does not exist.");
            }

            if (!await _userManager.IsInRoleAsync(user, role.Name))
            {
                var response = await _userManager.AddToRoleAsync(user, role!.Name!);
                return response.Succeeded;
            }

            return false;
        }

        public async Task<IEnumerable<GetUsersResponse>> GetAllUsersAsync()
        {
            var userResponse = await _dbContext.Users
                .Select(u => new GetUsersResponse
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Roles = _dbContext.UserRoles
                    .Where(ur => ur.UserId == u.Id)
                    .Join(_dbContext.Roles,
                    ur => ur.RoleId,
                    r => r.Id,
                    (ur, r) => r.Name)
                    .ToList()
                })
                .ToListAsync();
            return userResponse;
        }

        public async Task RemoveUserRole(RemoveOrAssignRoleRequest removeUser)
        {
            var user = await _userManager.FindByIdAsync(removeUser.UserId);
            if (user == null)
                throw new Exception("User not found");

            // 2. Get role by ID
            var role = await _roleManager.FindByIdAsync(removeUser.RoleId);
            if (role == null)
                throw new Exception("Role not found");

            // 3. Check if user has this role
            if (!await _userManager.IsInRoleAsync(user, role.Name!))
                throw new Exception("User does not have this role");

            // 4. Remove role using ROLE NAME
            var result = await _userManager.RemoveFromRoleAsync(user, role.Name!);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}
