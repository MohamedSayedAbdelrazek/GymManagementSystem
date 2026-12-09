using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index()
        {
            var trainers =await _trainerService.GetAllTrainersAsync();
            return View(trainers);
        }

        public async Task<IActionResult> View([FromRoute] int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        #region Create

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult>Create(CreateTrainerViewModel model , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool result = await _trainerService.CreateTrainerAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Unable to create trainer. Email or phone already exists, or the trainer must be at least 16 years old.");
                return View(model);
            }
        }
        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id,CancellationToken ct = default)
        {
            var trainer =await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct= default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to Update Trainer");
                return View(model);
            }
        }
        #endregion

        #region Delete

        public async Task<IActionResult> Delete( [FromRoute] int id, CancellationToken ct = default )
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute] int id,CancellationToken ct = default)
        {
            if(id<=0)
            {
                TempData["ErrorMessage"] = "Trainer not found!";
                return RedirectToAction(nameof(Index));
            }

            bool result =await _trainerService.RemoveTrainerAsync(id, ct);

            if(result)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully!";
            else
                TempData["ErrorMessage"] = "Cannot Delete this Trainer";
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
