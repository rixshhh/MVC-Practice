using Microsoft.AspNetCore.Mvc;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers
{
    public class EnrollmentController : Controller
    {
        public IActionResult Index()
        {
            EnrollmentServices enrollmentServices = new();
            IEnumerable<StudentEnrollmentViewModel> getEnrolledStudents = enrollmentServices.GetEnrolledStudents();
            return View(getEnrolledStudents);
        }
    }
}
