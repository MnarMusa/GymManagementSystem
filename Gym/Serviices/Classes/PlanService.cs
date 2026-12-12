using Gym.Entities;
using Gym.Repositories.Interfaces;
using Gym.Serviices.Interfaces;
using Gym.ViewModels.Plan;
using Gym.Repositories.Classes;

namespace Gym.Serviices.Classes
{
    public class PlanService : IPlanService
    {
        private IPlanRepository planRepo;
        private IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo ,IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(ct);
            var planVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                Duration = p.Duration,
                IsActive = p.IsActive
            });
            return planVM;

        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;


            var HasMemberships = await membershipRepo
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            EditPlanViewModel PlanVM = new EditPlanViewModel
            {

                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                Duration = plan.Duration
            };
            return PlanVM;

        }

       

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var PlanDB = await planRepo.GetByIdAsync(id);
            if (PlanDB is null || !PlanDB.IsActive) return false;
            
            var HasMemberships = await membershipRepo
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            PlanDB.Description = plan.Description;
            PlanDB.Price = plan.Price;
            PlanDB.Duration = plan.Duration;
            PlanDB.UpdatedAt = DateTime.Now;
            var result = await planRepo.UpdateAsync(ct);
            if(result > 0) return true;
            return false;
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan =  await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if(HasMemberships) return false;

          plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
         return await   planRepo.UpdateAsync(ct)>0;




        }
    }
}
