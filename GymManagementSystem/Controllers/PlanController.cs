using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var plansViewModel = await _planService.GetAllPlansAsync();
            return View(plansViewModel);
        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Plan Not Found!";
                return RedirectToAction(nameof(Index));
            }

            var planResult = await _planService.GetPlanToUpdateAsync(id, ct);

            if(planResult == null)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }

            return View(planResult);
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {       
            //validate Data [Model State]
            if (!ModelState.IsValid)
                return View(updatedPlan);

            var UpdatePlanResult = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (!UpdatePlanResult)
            {
                ModelState.AddModelError(String.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
            
            TempData["SuccessMessage"] = "Plan Updated Successfully!";
            return RedirectToAction(nameof(Index));
            
        }

        #endregion
        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute]int id, CancellationToken ct = default)
        {
            var result =await _planService.ToggleStatusAsync(id, ct);
            if(!result)
                TempData["ErrorMessage"] = "Plan status Cannot be Changed!";
            else
                TempData["SuccessMessage"] = "Plan status changed Successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
