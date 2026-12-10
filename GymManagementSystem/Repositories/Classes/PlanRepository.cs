using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class PlanRepository : IplanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? expression = default, CancellationToken ct = default)
        {
            IQueryable<Plan> query = _dbContext.Plans.AsNoTracking();
            if(expression is not null)
                query = query.Where(expression);
            return await query.ToListAsync(ct);
        } 

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Plans.FindAsync([id],ct);

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        } 

    }
}
