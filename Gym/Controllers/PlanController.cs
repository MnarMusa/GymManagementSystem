using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.Serviices.Interfaces;
using Gym.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{

    public class PlanController : Controller
    {

        private IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        //private GymDbContext context = new GymDbContext();

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planVM = await planService.GetAllPlansAsync(ct);
            return View(planVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var planVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "Plan not found or inactive.";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plan);
            var result = await planService.UpdatePlanAsync(Id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the plan.");
                return View(plan);







            }
        }
        #region activate & Deactivate plan
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "An error occurred while updating the plan status.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
