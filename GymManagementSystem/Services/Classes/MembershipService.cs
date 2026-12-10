using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MembershipViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IplanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper, IplanRepository planRepository, IMemberRepository memberRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForSelectListAsync(CancellationToken ct = default)
        {
            var members =await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);            
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForSelectListAsync(CancellationToken ct = default)
        {
             var plans = await _planRepository.GetAllAsync(p => p.IsActive, ct);
             return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
