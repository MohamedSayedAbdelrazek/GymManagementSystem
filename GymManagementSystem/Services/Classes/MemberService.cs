using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Members;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository , IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(memberId,now, ct);
            if (member is null) 
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }
    }
}
