using Microsoft.AspNetCore.Mvc;
using MVC_practice.Data;
using MVC_practice.DTOs;

namespace MVC_practice.Controllers;

public class FacultyAPIController : ControllerBase
{
    private readonly AppDbContext _DbContext;

    public FacultyAPIController(AppDbContext DbContext)
    {
        _DbContext = DbContext;
    }

    [HttpGet]
    [Route("/api/FacultyDetails")]
    public IActionResult GetAllFacultyDetails()
    {
        IReadOnlyList<FacultyDTO> faculty = _DbContext.Faculty
            .Select(f => new FacultyDTO(
                f.FacultyID,
                f.FacultyName,
                f.Email,
                f.Phone,
                f.Department,
                f.HireDate,
                f.IsActive
            )).ToList();
        return Ok(faculty);
    }

    [HttpGet]
    [Route("/api/FacultyDetails/{FacultyID:int}")]
    public IActionResult GetFacultyDetailsById(int FacultyID)
    {
        Faculty? faculty = _DbContext.Faculty.Find(FacultyID);

        if (faculty == null)
        {
            return NotFound();
        }

        FacultyDTO facultyDetailsById = new(
            faculty.FacultyID,
            faculty.FacultyName,
            faculty.Department,
            faculty.Email,
            faculty.Phone,
            faculty.HireDate,
            faculty.IsActive
        );

        return Ok(facultyDetailsById);
    }
}
