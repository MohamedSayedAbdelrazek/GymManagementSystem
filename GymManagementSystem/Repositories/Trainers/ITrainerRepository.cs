using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Trainers
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);
        Task<bool> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
    } 
}
