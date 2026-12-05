using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        // Get all members
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        // get member details
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        #region Create
        //Get Create
        public async Task<IActionResult> Create()
        {
            return View();
        }
        #endregion

    }
}
