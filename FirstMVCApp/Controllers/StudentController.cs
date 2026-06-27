using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Student List";
            ViewData["Subtitle"] = "Enrolled students this semester.";

            var students = new List<string>
            {
                "Murshed Ahmed", "Samia Khan", "Marefa Ahmed"
            };

            return View(students);
        }

        public IActionResult Details(int id)
        {
            ViewBag.StudentId = id;
            return View();
        }

        public IActionResult About()
        {
            return Content("This is the Student module.");
        }
}
}
