using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_practice.Data;
using MVC_practice.Models;

namespace MVC_practice.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _DbContext;

    public HomeController(AppDbContext DbContext)
    {
        _DbContext = DbContext;
    }

    public IActionResult Index()
    {
        int totalStudents = _DbContext.Students.Count();
        int totalFaculty = _DbContext.Faculty.Count();
        int totalCourses = _DbContext.Courses.Count();
        decimal totalRevenue = _DbContext.Fees.Sum(f => f.PaidAmount);


        ViewBag.TotalStudents = totalStudents;
        ViewBag.TotalFaculty = totalFaculty;
        ViewBag.TotalCourses = totalCourses;
        ViewBag.TotalRevenues = totalRevenue;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
