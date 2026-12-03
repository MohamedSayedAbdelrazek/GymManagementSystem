using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Members
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default);
    }
}
