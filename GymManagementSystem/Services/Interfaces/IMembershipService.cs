using GymManagementSystem.ViewModels.MembershipViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        //Get all memberships
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForSelectListAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForSelectListAsync(CancellationToken ct = default);
        Task<bool>CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default);
    }
}
