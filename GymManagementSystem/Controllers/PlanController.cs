using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Memberships;
using GymManagementSystem.Repositories.Plans;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        //private GymDbContext _context = new GymDbContext();

        //private IplanRepository _planRepository = new PlanRepository();

        private readonly IplanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanController(IplanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllPlansAsync();
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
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
                
            var plan = await _planRepository.GetPlanByIdAsync(id,ct);

            if(plan is null)
            {
                TempData["ErrorMessage"] = "Plan Cannot Not Found!";
                return RedirectToAction(nameof(Index));
            }

            if(!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Cannot be edited!";
                return RedirectToAction(nameof(Index));
            }

            //Active Membership ??????
            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if(hasActiveMembership)
            {
                TempData["ErrorMessage"] = "Plan Cannot be edited!";
                return RedirectToAction(nameof(Index));
            }
            var planViewModel = new UpdatePlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(planViewModel);
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {       
            //validate Data [Model State]
            if (!ModelState.IsValid)
                return View(updatedPlan);

            Plan? plan =await _planRepository.GetPlanByIdAsync(id, ct);
            if(plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edited";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now,ct);
            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "This Plan cannot be edited";
                return RedirectToAction(nameof(Index));
            }
            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;
            var result = await _planRepository.UpdateAsync(plan, ct);
            if (result == 0)
            {
                ModelState.AddModelError(String.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
            else
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

    }
}
