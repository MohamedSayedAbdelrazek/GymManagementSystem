using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbcontext;

        public TrainerRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Trainer> query = _dbcontext.Trainers;
            if (!tracking)
                query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(expression, ct);
        }

        public Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return _dbcontext.Trainers.AnyAsync(expression, ct);
        }

        public async Task<bool> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbcontext.Trainers.Add(trainer);
            return await SaveAsync(ct) > 0;
        }


        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }


        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbcontext.Remove(trainer);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
