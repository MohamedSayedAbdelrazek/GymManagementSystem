using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        //Get all Plans
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        //Get Plan to Update
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);

        //Update Plan
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default);
        
        //Toggle Status
        Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
    }
}
