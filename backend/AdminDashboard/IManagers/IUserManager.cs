using AdminDashboard.Models.Roles;
using AdminDashboard.Models.Users;

namespace AdminDashboard.IManagers
{
    public interface IUserManager
    {
        Task<IEnumerable<GetUsersResponse>> GetAllUsersAsync();
        Task<RegistrationResponse> AddUser(AddUserDto userDto);
        Task<bool> AssignRole(RemoveOrAssignRoleRequest request);
        Task RemoveUserRole(RemoveOrAssignRoleRequest removeUser);

    }
}
