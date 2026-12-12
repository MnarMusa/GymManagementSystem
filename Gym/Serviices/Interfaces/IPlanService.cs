using Gym.Repositories.Classes;
using Gym.ViewModels.Plan;

namespace Gym.Serviices.Interfaces
{
    public interface IPlanService
    {
       Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
