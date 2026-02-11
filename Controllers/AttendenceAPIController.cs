using Microsoft.AspNetCore.Mvc;
using MVC_practice.Data;
using MVC_practice.Models;

namespace MVC_practice.Controllers;

public class AttendenceAPIController : ControllerBase
{
    private readonly AppDbContext _DbContext;

    public AttendenceAPIController(AppDbContext DbContext)
    {
        _DbContext = DbContext;
    }

    [HttpGet]
    [Route("/api/AttendenceDetails")]
    public IActionResult GetAllAttendenceDetails()
    {
        var attendanceData =
            (from a in _DbContext.Attendence
                join s in _DbContext.Students
                    on a.StudentID equals s.StudentID
                join sub in _DbContext.Subjects
                    on a.SubjectID equals sub.SubjectID
                join f in _DbContext.Faculty
                    on a.MarkedBy equals f.FacultyID
                select new
                {
                    StudentName = s.FirstName + " " + s.LastName,
                    sub.SubjectName,
                    a.AttendanceDate,
                    a.Status,
                    MarkedBy = f.FacultyName
                }).ToList();

        List<AttendenceViewModel> result = attendanceData
            .GroupBy(x => new { x.SubjectName, x.AttendanceDate, x.MarkedBy })
            .Select(g => new AttendenceViewModel
            {
                SubjectName = g.Key.SubjectName,
                AttendanceDate = g.Key.AttendanceDate,
                MarkedBy = g.Key.MarkedBy,
                PresentStudents = g.Where(x => x.Status == "Present")
                    .Select(x => x.StudentName)
                    .Distinct()
                    .ToList(),
                AbsentStudents = g.Where(x => x.Status == "Absent")
                    .Select(x => x.StudentName)
                    .Distinct()
                    .ToList()
            })
            .OrderBy(x => x.SubjectName)
            .ThenBy(x => x.AttendanceDate)
            .ToList();

        return Ok(result);
    }
}
