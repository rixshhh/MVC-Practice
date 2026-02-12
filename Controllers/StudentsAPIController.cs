using Microsoft.AspNetCore.Mvc;
using MVC_practice.DTOs;
using MVC_practice.Models;
using MVC_practice.Services;

namespace MVC_practice.Controllers;

public class StudentsAPIController : ControllerBase
{
    private readonly StudentServices _studentServices;

    public StudentsAPIController(StudentServices studentServices)
    {
        _studentServices = studentServices;
    }

    [HttpGet]
    [Route("/api/StudentDetails")]
    public IActionResult GetAllStudent()
    {
        IEnumerable<StudentViewModel> Students = _studentServices.GetStudents();
        return Ok(Students);
    }

    [HttpGet]
    [Route("/api/StudentDetails/{StudentID:int}")]
    public IActionResult GetStudentById(int StudentID)
    {
        StudentsDTO? student = _studentServices.GetStudentById(StudentID);

        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }


    [HttpPost]
    [Route("/api/StudentDetails")]
    public IActionResult Create([FromBody] CreateStudentRequestDTO studentRequest)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        bool result = _studentServices.CreateStudentRequest(studentRequest);
        return Ok(result);
    }


    [HttpPut]
    [Route("/api/StudentDetails/{StudentID:int}")]
    public IActionResult Update([FromBody] CreateStudentRequestDTO request, int StudentID)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        StudentsDTO? student = _studentServices.UpdateStudent(StudentID, request);
        return student is null ? NotFound() : Ok(student);
    }
}
