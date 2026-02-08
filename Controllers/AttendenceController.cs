using Microsoft.AspNetCore.Mvc;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class AttendenceController : Controller
{
    public IActionResult Index()
    {
        AttendenceServices attendenceServices = new();
        var getAttendenceDetails = attendenceServices.GetAttendenceDetails();
        return View(getAttendenceDetails);
    }
}