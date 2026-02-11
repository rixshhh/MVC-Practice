using Microsoft.AspNetCore.Mvc;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class StudentController : Controller
{
    private readonly StudentServices _studentServices;

    public StudentController(StudentServices studentServices)
    {
        _studentServices = studentServices;
    }

    public IActionResult Index()
    {
        IEnumerable<StudentViewModel> allStudentDetails = _studentServices.GetStudents();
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

        bool result = _studentServices.CreateStudent(students);
        if (result)
        {
            return RedirectToAction(nameof(Index));
        }

        return View();
    }
}
