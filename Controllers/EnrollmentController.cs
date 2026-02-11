using Microsoft.AspNetCore.Mvc;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class EnrollmentController : Controller
{
    private readonly EnrollmentServices _enrollmentServices;

    public EnrollmentController(EnrollmentServices enrollmentServices)
    {
        _enrollmentServices = enrollmentServices;
    }

    public IActionResult Index()
    {
        IEnumerable<StudentEnrollmentViewModel> getEnrolledStudents = _enrollmentServices.GetEnrolledStudents();
        return View(getEnrolledStudents);
    }
}
