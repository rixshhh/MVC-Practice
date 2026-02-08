using Microsoft.AspNetCore.Mvc;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class EnrollmentController : Controller
{
    public IActionResult Index()
    {
        EnrollmentServices enrollmentServices = new();
        var getEnrolledStudents = enrollmentServices.GetEnrolledStudents();
        return View(getEnrolledStudents);
    }
}