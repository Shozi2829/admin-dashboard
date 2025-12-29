using AdminDashboard.Models.Roles;

namespace AdminDashboard.IManagers
{
    public interface IRoleManager
    {
        Task<bool> AddRole(string RoleName);
        Task<List<GetRolesResponse>> GetRoles();
    }
}
