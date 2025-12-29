using Microsoft.AspNetCore.Mvc;
using webDevelopment.Models;

namespace webDevelopment.Controllers
{
    public class SubjectController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SubjectsMarksForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ShowStudentInfo(Subject std)
        {
            ViewBag.Math = std.Math;
            ViewBag.Science = std.Science;
            ViewBag.Nepali = std.Nepali;
            ViewBag.Computer = std.Computer;
            return View();
        }
    }
}
