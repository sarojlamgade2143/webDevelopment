using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using webDevelopment.Models;


namespace WebDevelopment.Controllers
{
    public class HomeController : Controller
    {
        //database
        public readonly StudentInfoDBContext context;
        public HomeController(StudentInfoDBContext context)
        {
            this.context = context;
        }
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
        public IActionResult StudentForm(Student studentdata)
        {
            if (!ModelState.IsValid)
            {
                return View(studentdata);
            }
            context.Students.Add(studentdata);
            context.SaveChanges();

            // ✅ ALLOW NEXT ENTRY
            return RedirectToAction("StudentDetail");
        }
        public IActionResult StudentDetail(int page = 1)
        {
            //var students = context.Students.ToList();
            //return View(students);

            //var twoStudents = context.Students
            //.Take(2)
            //.ToList();
            //return View(twoStudents);
            int pageSize = 2; // students per page

            int totalStudents = context.Students.Count();

            var pagedstudents = context.Students
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.totalPages = Math.Ceiling((double)totalStudents / pageSize);

            return View(pagedstudents);
        }
        //public IActionResult StudentDetail(int page = 1)
        //        {
        //            int pageSize = 2; // students per page

        //            var pagedStudents = students
        //                .Skip((page - 1) * pageSize)
        //                .Take(pageSize)
        //                .ToList();

        //            ViewBag.CurrentPage = page;
        //            ViewBag.TotalPages = Math.Ceiling((double)students.Count / pageSize);

        //            return View(pagedStudents);
        //        }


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





//using Microsoft.AspNetCore.Mvc;
//using System.Diagnostics;
//using webDevelopment.Models;


//namespace WebDevelopment.Controllers
//{
//    public class HomeController : Controller
//    {
//        //database
//        public readonly StudentInfoDBContext context;
//        public HomeController(StudentInfoDBContext context)
//        {
//            this.context = context;
//        }
//        //This will hold the data to display on the page
//        private static List<Student> students = new List<Student>();

//        // Variable to track the next available ID
//        private static int nextId = 1;


//        public IActionResult Index()
//        {
//            return View();
//        }

//        [HttpGet]
//        public IActionResult StudentForm()
//        {
//            return View();
//        }
//        //[HttpGet]
//        //public IActionResult StudentForm()
//        //{
//        //    var students = context.Students.ToList();
//        //    return View(students);
//        //}

//        [HttpPost]
//        public IActionResult StudentForm(Student s)
//        {
//            if (!ModelState.IsValid)
//            {
//                return View(s);
//            }
//            // ✅ ADD STUDENT FIRST
//            s.ID = nextId++;
//            students.Add(s);

//            // ✅ ALLOW NEXT ENTRY
//            return RedirectToAction("StudentDetail");
//        }

//        //[HttpPost]
//        //public IActionResult StudentForm(Student studentdata)
//        //{
//        //    if (!ModelState.IsValid)
//        //    {
//        //        context.Students.Add(studentdata);
//        //        //context.SaveChanges();
//        //        return View(studentdata);
//        //    }
//        //    // ✅ ADD STUDENT FIRST
//        //    //context.students.ID = nextId++;
//        //    context.Students.Add(studentdata);
//        //    context.SaveChanges();

//        //    // ✅ ALLOW NEXT ENTRY
//        //    return RedirectToAction("StudentDetail");
//        //}
//        public IActionResult StudentDetail(int page = 1)
//        {
//            int pageSize = 2; // students per page

//            var pagedStudents = students
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            ViewBag.CurrentPage = page;
//            ViewBag.TotalPages = Math.Ceiling((double)students.Count / pageSize);

//            return View(pagedStudents);
//        }

//        public IActionResult Edit(int ID)
//        {
//            Student st = students.FirstOrDefault(x => x.ID == ID);
//            return View(st);
//        }
//        [HttpPost]
//        public IActionResult Edit(Student student)
//        {
//            var existingStudent = students.FirstOrDefault(x => x.ID == student.ID);

//            existingStudent.Name = student.Name;
//            existingStudent.Clas = student.Clas;
//            existingStudent.Number = student.Number;
//            existingStudent.DOB = student.DOB;
//            existingStudent.Gender = student.Gender;
//            existingStudent.Course = student.Course;
//            existingStudent.Email = student.Email;

//            return RedirectToAction("StudentDetail");
//        }

//        public IActionResult Detail(int ID)
//        {
//            Student st = students.FirstOrDefault(x => x.ID == ID);
//            return View(st);
//        }
//        [HttpGet]
//        public IActionResult Delete(int iD)
//        {
//            var student = students.FirstOrDefault(x => x.ID == iD);

//            if (student == null)
//            {
//                return NotFound();
//            }

//            return View(student);
//        }
//        [HttpPost]
//        public IActionResult Delete(Student student)
//        {
//            var existingStudent = students.FirstOrDefault(x => x.ID == student.ID);

//            if (existingStudent == null)
//            {
//                return NotFound();
//            }

//            students.Remove(existingStudent);

//            return RedirectToAction("StudentDetail");
//        }

//        public IActionResult Privacy()
//        {
//            return View();
//        }

//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        public IActionResult Error()
//        {
//            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//        }
//    }
//}