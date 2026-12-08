using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
    }
}
