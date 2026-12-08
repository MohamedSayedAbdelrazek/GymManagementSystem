using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;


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
    }
}
