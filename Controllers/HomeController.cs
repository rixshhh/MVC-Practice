using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_practice.Data;
using MVC_practice.Models;

namespace MVC_practice.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        AppDbContext DbContext = new();
        var totalStudents = DbContext.Students.Count();
        var totalFaculty = DbContext.Faculty.Count();
        var totalCourses = DbContext.Courses.Count();
        var totalRevenue = DbContext.Fees.Sum(f => f.PaidAmount);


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