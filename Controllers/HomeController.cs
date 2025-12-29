using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using webDevelopment.Models;

namespace WebDevelopment.Controllers
{
    public class HomeController : Controller
    {
        //This will hold the data to display on the page
        private static List<Student> students = new List<Student>();

        // Variable to track the next available ID
        private static int nextId = 1;

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public IActionResult StudentForm()
        {
            return View();
        }
        [HttpPost]
        public IActionResult StudentForm(Student s)
        {
            if (ModelState.IsValid)
            {
                // Assign a unique ID to the new student
                s.ID = nextId++;

                // Save user input into the list
                students.Add(s);
                Console.WriteLine($"Student added: {s.Name}");


                //Console.WriteLine($"Student added. Total students: {students.Count}");


                // Go back to Index page to display the list of students
                return RedirectToAction("StudentDetail");
            }
            return View(s);
        }

        // 3️⃣ DISPLAY DATA
        public IActionResult StudentDetail()
        {
            return View(students); // Show the list of students with their IDs
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}






//[HttpGet]
//public IActionResult StudentDetail(Student std)
//    {

//        ViewBag.Name = std.Name;
//        ViewBag.Clas = std.Clas;
//        ViewBag.Number = std.Number;
//        ViewBag.DOB = std.DOB;
//        ViewBag.Gender = std.Gender;
//        ViewBag.Course = std.Course;
//        return View();
//    }