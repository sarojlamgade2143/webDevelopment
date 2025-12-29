using Microsoft.AspNetCore.Mvc;

namespace webDevelopment.Controllers
{
    public class ClassController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
