using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Trainers
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
    }
}
