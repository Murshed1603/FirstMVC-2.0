using FirstMVCApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    public class RegistrationController : Controller
    {
        // GET: Show the empty registration form
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Receive and validate the submitted form
        [HttpPost]

        public IActionResult Register(Student student)
        {
            // Check for duplicate student ID manually
            if (student.StudentId == "STU001")
            {
                ModelState.AddModelError("StudentId",
                    "Student ID STU001 is already registered");
            }
            if(!ModelState.IsValid)
            {
                return View(student);
            }

            // Validation passed - show success
            ViewBag.Message = "Registration successful for " + student.Name;
            return View("Success", student);
        }

    }
}
