using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        => _dbContext = dbContext;
        
        public Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct)
            => _dbContext.Memberships.AnyAsync(expression, ct);

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .OrderBy(m => m.StartDate)
                .ToListAsync(ct);
        }
    }
}
