using AutoMapper;
using GymManagementSystem.Entities;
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

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.Id == membershipId && m.EndDate > now,true, ct);
            if(membership is null)
                return false;

            //Check StartDate
            if(membership.StartDate > now)
            {
                //Upcoming -> Delete
                return await _membershipRepository.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                //Active -> update EndDate to Today
                membership.EndDate = now;
                membership.UpdatedAt = now;
                return await _membershipRepository.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if(!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            if (model.StartDate.Date < DateTime.Today)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestMembershipEndDateForMemberAsync(model.MemberId, ct);
            if (latestEndDate.HasValue && model.StartDate < latestEndDate.Value)
            {
                model.StartDate = latestEndDate.Value.AddDays(1);
            }

            var entity = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)
            };
            return await _membershipRepository.AddAsync(entity, ct) > 0;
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
