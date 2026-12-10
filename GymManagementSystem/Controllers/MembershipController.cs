using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class MembershipController:Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct = default)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel()
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Today
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to create membership. Please check the details and try again.");
                await PopulateDropDownAsync(ct);
                return View(model);
            }
        }

        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetAllPlansForSelectListAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetAllMembersForSelectListAsync(ct), "Id", "Name");
        }
        #endregion


        #region Cancel
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
