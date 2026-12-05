using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Memberships;
using GymManagementSystem.Repositories.Plans;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {

        private readonly IplanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IplanRepository planRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlansAsync();
            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {

            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);

            if (plan is null || !plan.IsActive)
            {
                return null;
            }

            //Active Membership ??????
            var hasActiveMembership = await HasActiveMemberShipAsync(planId,ct);
            if (hasActiveMembership)
            {
                return null;
            }

            return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {

            Plan? plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                return false;
            }

            var hasActiveMembership = await HasActiveMemberShipAsync(id, ct);
            if (hasActiveMembership)
            {
                return false;
            }

            _mapper.Map(updatedPlan, plan);

            plan.UpdatedAt = DateTime.UtcNow;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan =await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null)
                return false;

            //Active + Active Membership => cannot toggle
            if (plan.IsActive && await HasActiveMemberShipAsync(id, ct))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        private Task<bool> HasActiveMemberShipAsync(int id, CancellationToken ct)
        {
            return _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
        }
    }
}
