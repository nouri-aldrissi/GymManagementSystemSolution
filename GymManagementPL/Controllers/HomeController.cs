using GymManagementBLL.Service.Interfaces;
using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        // BaseUrl/Home/Index
        //[NonAction]
        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }
        public ActionResult Index()
        {
            var data = _analyticsService.GetAnalyticsViewModelDetails();
            return View(data);


        }
        #region TEST
        //public ActionResult Trainers()
        //{
        //    var trainers = new List<Trainer>()
        //    {
        //        new Trainer() {Name = "Ahmed", Phone = "011156565"},
        //        new Trainer() {Name = "Aye", Phone = "11233558"},
        //    };
        //    return Json(trainers);
        //}
        //public ActionResult Redirect()
        //{
        //    return Redirect("https://www.google.com");
        //}
        //public ActionResult Content()
        //{
        //    return Content("<h1>Hello from Gym Management System</h1>", "text/html");
        //}
        //public ActionResult DownloadFile()
        //{
        //    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "site.css");
        //    var fileBytesArray = System.IO.File.ReadAllBytes(filePath);
        //    return File(fileBytesArray, "text/css", "site.css");

        //}
        //public ActionResult EmptyResult()
        //{
        //    return new EmptyResult();
        //}
        #endregion
    }
}
