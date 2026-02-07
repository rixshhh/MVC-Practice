using Microsoft.AspNetCore.Mvc;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers
{
    public class CoursesController : Controller
    {
        public IActionResult Index()
        {
            CourseServices courseServices = new();
            IEnumerable<CourseViewModel> getCourses = courseServices.GetCourses();
            return View(getCourses);
        }
    }
}
