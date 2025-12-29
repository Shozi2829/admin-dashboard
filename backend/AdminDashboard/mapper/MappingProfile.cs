using AdminDashboard.Models.Identity;
using AdminDashboard.Models.Users;
using AutoMapper;

namespace AdminDashboard.mapper
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<AddUserDto, ApplicationUser>().ReverseMap();
            CreateMap<ApplicationUser, AddUserDto>().ReverseMap();
        }
    }
}
