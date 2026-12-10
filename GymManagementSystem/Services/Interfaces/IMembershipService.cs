using GymManagementSystem.ViewModels.MembershipViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        //Get all memberships
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
