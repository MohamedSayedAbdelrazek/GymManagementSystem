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
            ViewBag.Plans = new SelectList(await _membershipService.GetAllPlansForSelectListAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetAllMembersForSelectListAsync(ct), "Id", "Name");
            
            return View(new CreateMembershipViewModel()
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Today
            });
        }
        #endregion
    }
}
