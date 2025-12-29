using Microsoft.AspNetCore.Mvc;

namespace webDevelopment.Controllers
{
    public class SignupController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Signup()
        {
            return View();
        }
    }
}
