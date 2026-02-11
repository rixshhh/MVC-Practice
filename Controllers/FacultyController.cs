using Microsoft.AspNetCore.Mvc;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class FacultyController : Controller
{
    private readonly FacultyServices _facultyServices;

    public FacultyController(FacultyServices facultyServices )
    {
        _facultyServices = facultyServices;
    }
    public IActionResult Index()
    {
        var getFacultyDetails = _facultyServices.getFacultyDetails();
        return View(getFacultyDetails);
    }
}