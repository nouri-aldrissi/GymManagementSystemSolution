using GymManagementBLL.Service.Classes;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize (Roles = "SuperAdimn")]
    public class TrainerController : Controller
    {
        public ITrainerService _trainerService { get; }

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        #region Get all Trainer
        public ActionResult Index()
        {
            var Trainer = _trainerService.GetAllTrainers();
            return View(Trainer);

        }
        #endregion

        #region Get Trainet Data
        public ActionResult TrainerDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer ID Can Not be 0 or Naigative Numder";
                return RedirectToAction(nameof(Index));
            }



            var Trainer = _trainerService.GetTrainerDetails(id);

            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }


            return View(Trainer);
        }
        #endregion

        #region add Trainer
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateTrainer(CreateTrainerViewModel createTrainer)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check The Data You Enterd");
                return View(nameof(Create), createTrainer);
            }
            bool Result = _trainerService.CreateTrainer(createTrainer);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create Trainer, Try Again , Check Phone And Email";
                return View(nameof(Create), createTrainer);
            }

        }
        #endregion

        #region Update Trainer
        public ActionResult TrainerEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer ID";
                return RedirectToAction(nameof(Index));
            }

            var trainer = _trainerService.GetTrainerToUpdate(id);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }


        [HttpPost]
        public ActionResult TrainerEdit([FromRoute] int Id, TrainerToUpdateViewModel ViewTrainer)
        {
            if (!ModelState.IsValid)
                return View(ViewTrainer);
            var Result = _trainerService.UpdateTrainerDetails(Id, ViewTrainer);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer Edit Successfully";

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Edit Trainer, Try Again , Check Phone And Email";

            }
            return RedirectToAction(nameof(Index));

        }
        #endregion
        #region Delete Trainer
        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer ID. Cannot be zero or negative.";
                return RedirectToAction(nameof(Index));
            }

            var Trainer = _trainerService.GetTrainerDetails(id);
            if (Trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TrainerId = id;
            return View();
        }

        [HttpPost]
        public ActionResult DeleteConfirm(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer ID";
                return RedirectToAction(nameof(Index));
            }
            var success = _trainerService.RemoveTrainer(id);

            if (success)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete Trainer. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }


        #endregion
       


    }
}
