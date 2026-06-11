using Microsoft.AspNetCore.Mvc;

namespace ASPTrainingAttendance.Controllers
{
    public class AttendanceController : Controller
    {
        public IActionResult Index()
        {
            return View("IndexModern");
        }
    }
}
