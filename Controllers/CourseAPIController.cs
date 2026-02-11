using Microsoft.AspNetCore.Mvc;
using MVC_practice.Data;
using MVC_practice.DTOs;

namespace MVC_practice.Controllers;

public class CourseAPIController : ControllerBase
{
    private readonly AppDbContext _DbContext;

    public CourseAPIController(AppDbContext DbContext)
    {
        _DbContext = DbContext ?? throw new ArgumentNullException(nameof(DbContext));
    }

    [HttpGet]
    [Route("/api/CoursesDetails")]
    public IActionResult GetAllCourses()
    {
        IReadOnlyList<CourseDTO> courses = _DbContext.Courses
            .Select(c => new CourseDTO
            (
                c.CourseID,
                c.CourseName,
                c.CourseCode,
                c.DurationMonths,
                c.TotalFees,
                c.CreatedAt
            )).ToList();

        return Ok(courses);
    }

    [HttpGet]
    [Route("/api/CoursesDetails/{CourseID:int}")]
    public IActionResult GetCourseById(int CourseID)
    {
        Courses? course = _DbContext.Courses.Find(CourseID);

        if (course == null)
        {
            return NotFound();
        }

        CourseDTO coursesById = new
        (
            course.CourseID,
            course.CourseName,
            course.CourseCode,
            course.DurationMonths,
            course.TotalFees,
            course.CreatedAt
        );

        return Ok(coursesById);
    }
}
