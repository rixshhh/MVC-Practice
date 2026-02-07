using Microsoft.AspNetCore.Mvc;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            StudentServices studentServices = new();
            IEnumerable<StudentViewModel> allStudentDetails = studentServices.GetStudents();
            return View(allStudentDetails);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StudentViewModel students)
        {
            if (!ModelState.IsValid)
            {
                return View(students);
            }

            StudentServices addStudent = new();
            bool result = addStudent.CreateStudent(students);
            if (result == true)
            {
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
    }
}
