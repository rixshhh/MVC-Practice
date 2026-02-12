using Microsoft.AspNetCore.Mvc;
using MVC_practice.DTOs;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class FacultyAPIController : ControllerBase
{
    private readonly FacultyServices _facultyServices;

    public FacultyAPIController(FacultyServices facultyServices)
    {
        _facultyServices = facultyServices;
    }

    [HttpGet]
    [Route("/api/FacultyDetails")]
    public IActionResult GetAllFacultyDetails()
    {
        IEnumerable<FacultyViewModel> faculty = _facultyServices.GetAllFacultyDetails();
        return Ok(faculty);
    }

    [HttpGet]
    [Route("/api/FacultyDetails/{FacultyID:int}")]
    public IActionResult GetFacultyDetailsById(int FacultyID)
    {
        FacultyDTO? facultyDetailsById = _facultyServices.GetFacultyDetailsById(FacultyID);

        if (facultyDetailsById == null)
        {
            return NotFound();
        }

        return Ok(facultyDetailsById);
    }


    [HttpPost]
    [Route("/api/FacultyDetails")]
    public IActionResult CreateFaculty([FromBody] CreateFacultyRequestDTO facultyRequest)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        bool result = _facultyServices.CreateFacultyRequest(facultyRequest);

        return Ok(result);
    }
}
