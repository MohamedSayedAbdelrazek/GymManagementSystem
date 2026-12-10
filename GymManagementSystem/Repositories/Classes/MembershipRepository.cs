using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        { 
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .OrderBy(m => m.StartDate)
                .ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestMembershipEndDateForMemberAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .Where(m => m.MemberId == memberId && m.EndDate > DateTime.UtcNow)
                .MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}
