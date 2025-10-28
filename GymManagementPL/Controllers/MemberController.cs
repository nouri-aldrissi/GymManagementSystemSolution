using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize(Roles = "SuperAdimn")]
    public class MemberController : Controller
    {
        public IMemberService _memberService { get; }
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        #region Get All Members
        public ActionResult Index()
        {
            var members = _memberService.GetAllMembers();
            return View(members);
        }
        #endregion

        #region Get Member data 
        public ActionResult MemberDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID Can Not be 0 or Naigative Numder";
                return RedirectToAction(nameof(Index));
            }



            var Member = _memberService.GetMemberDetails(id);

            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }


            return View(Member);
        }

        public ActionResult HealthRecordDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID Can Not be 0 or Naigative Numder";
                return RedirectToAction(nameof(Index));
            }

            var healthRecord = _memberService.GetMemberHealthDetails(id);
            if (healthRecord is null)
            {
                TempData["ErrorMessage"] = "Health Record Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(healthRecord);

        }

        #endregion

        #region add Member
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateMember(CreateMemberViewModel createMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check The Data You Enterd");
                return View(nameof(Create), createMember);
            }
            bool Result = _memberService.CreateMember(createMember);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create Member, Try Again , Check Phone And Email";
                return View(nameof(Create), createMember);
            }

        }
        #endregion

        #region Update Member
        public ActionResult MemberEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID Can Not be 0 or Naigative Numder";
                return RedirectToAction(nameof(Index));
            }

            var Member = _memberService.GetMemberToUpdate(id);

            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }


            return View(Member);

        }
        [HttpPost]
        public ActionResult MemberEdit([FromRoute] int id, MemberToUpdateViewModel ViewMember)
        {
            if (!ModelState.IsValid)
                return View(ViewMember);
            var Result = _memberService.UpdateMemberDetails(id, ViewMember);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Edit Successfully";

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Edit Member, Try Again , Check Phone And Email";

            }
            return RedirectToAction(nameof(Index));

        }
        #endregion



        #region Delete Member
        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID. Cannot be zero or negative.";
                return RedirectToAction(nameof(Index));
            }

            var member = _memberService.GetMemberDetails(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MemberId = id;
            return View();
        }

        [HttpPost]
        public ActionResult DeleteConfirm(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Member ID";
                return RedirectToAction(nameof(Index));
            }
            var success = _memberService.RemoveMember(id);

            if (success)
            {
                TempData["SuccessMessage"] = "Member deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }


        #endregion
    }
}
