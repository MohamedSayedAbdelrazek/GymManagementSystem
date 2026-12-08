using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymManagementSystem.Repositories.Trainers
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbcontext;

        public TrainerRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.AsNoTracking().ToListAsync();
        }

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Trainer> query = _dbcontext.Trainers;
            if (!tracking)
                query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(expression, ct);
        }
    }
}
