using Microsoft.AspNetCore.Mvc;

namespace ASPTRAINING.Controllers
{
    public class AttendanceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
