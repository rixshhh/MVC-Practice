using Microsoft.AspNetCore.Mvc;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class CoursesController : Controller
{
    public IActionResult Index()
    {
        CourseServices courseServices = new();
        var getCourses = courseServices.GetCourses();
        return View(getCourses);
    }
}