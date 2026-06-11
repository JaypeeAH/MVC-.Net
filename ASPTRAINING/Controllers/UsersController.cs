using Microsoft.AspNetCore.Mvc;

namespace ASPTRAINING.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
