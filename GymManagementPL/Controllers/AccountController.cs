using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.AccountViewModel;
using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class AccountController : Controller
    {
        public IAccountService _accountService { get; }
        public SignInManager<ApplicationUser> _signInManager { get; }

        public AccountController (IAccountService accountService , SignInManager<ApplicationUser> signInManager )
        {
            _accountService = accountService;
            _signInManager = signInManager;
        }

        #region Login
        public ActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public ActionResult Login (AccountViewModel accountView)
        {
            if (!ModelState.IsValid)
                return View(accountView);

          
            var user =  _accountService.ValidateUser(accountView);

            if (user == null)
            {
                ModelState.AddModelError("InvalidLogin", "Invalid email or password.");
                return View(accountView);
            }


            var Result = _signInManager.PasswordSignInAsync(user, accountView.Password, accountView.RememberMe,false).Result;
            if(Result.IsNotAllowed)
                ModelState.AddModelError("InvalidLogin", "Your Account Not Allowed");
            if (Result.IsLockedOut)
                ModelState.AddModelError("InvalidLogin", "Your Account Locked Out");
            if (Result.Succeeded)
            return RedirectToAction("Index", "Home");


            return View(accountView);
        }

        #endregion

        #region Logout
        public ActionResult Logout()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction("Index", "Home");
        }
        #endregion

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}
