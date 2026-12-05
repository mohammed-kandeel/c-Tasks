using GymManagement.ViewModels.Plan;

namespace GymManagement.Services.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct);
    Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct);
    Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct);
    Task<bool> ToggleStatusAsync(int id, CancellationToken ct);
}
