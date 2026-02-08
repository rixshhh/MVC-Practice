using Microsoft.AspNetCore.Mvc;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class FacultyController : Controller
{
    public IActionResult Index()
    {
        FacultyServices facultyService = new();
        var getFacultyDetails = facultyService.getFacultyDetails();
        return View(getFacultyDetails);
    }
}