using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>();
        }
    }
}
