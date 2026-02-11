using Microsoft.AspNetCore.Mvc;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class CoursesController : Controller
{
    private readonly CourseServices _courseServices;

    public CoursesController(CourseServices courseServices)
    {
        _courseServices = courseServices;
    }

    public IActionResult Index()
    {
        IEnumerable<CourseViewModel> getCourses = _courseServices.GetCourses();
        return View(getCourses);
    }
}
