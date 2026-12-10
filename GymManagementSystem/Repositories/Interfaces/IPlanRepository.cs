using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IplanRepository
    {
         Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? expression = default, CancellationToken ct =default);
         Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
