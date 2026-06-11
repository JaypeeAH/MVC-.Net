using Microsoft.AspNetCore.Mvc;

namespace ASPTRAINING.Controllers
{
    public class MaintenanceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Departments () 

        {
            return View("Index"); 
        }

}
}
