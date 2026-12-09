using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Plans;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Sessions
{
    public class SessionRepository:ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(expression, ct);
        }
    }
}
