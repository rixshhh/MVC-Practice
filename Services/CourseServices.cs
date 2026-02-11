using MVC_practice.Data;
using MVC_practice.Models;

namespace MVC_practice.Services;

public sealed class CourseServices
{
    private readonly AppDbContext _DbContext;

    public CourseServices(AppDbContext DbContext)
    {
        _DbContext = DbContext ?? throw new ArgumentNullException(nameof(DbContext));
    }

    public IEnumerable<CourseViewModel> GetCourses()
    {
        List<CourseViewModel> course = _DbContext.Courses
            .GroupJoin(
                _DbContext.Subjects,
                c => c.CourseID,
                s => s.CourseID,
                (c, subjects) => new CourseViewModel
                {
                    CourseID = c.CourseID,
                    CourseName = c.CourseName,
                    CourseCode = c.CourseCode,
                    DurationMonths = c.DurationMonths,
                    TotalFees = c.TotalFees,
                    CreatedAt = c.CreatedAt,
                    Subjects = subjects
                        .Select(s => s.SubjectName)
                        .ToList()
                })
            .OrderBy(c => c.CourseName)
            .ToList();
        return course;
    }
}
