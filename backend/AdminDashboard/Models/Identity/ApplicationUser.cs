using Microsoft.AspNetCore.Identity;

namespace AdminDashboard.Models.Identity
{
    public class ApplicationUser:IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
