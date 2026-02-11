using Microsoft.AspNetCore.Mvc;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class AttendenceController : Controller
{
    private readonly AttendenceServices _attendenceServices;

    public AttendenceController(AttendenceServices attendenceServices)
    {
        _attendenceServices = attendenceServices;
    }

    public IActionResult Index()
    {
        IEnumerable<AttendenceViewModel> getAttendenceDetails = _attendenceServices.GetAttendenceDetails();
        return View(getAttendenceDetails);
    }
}
