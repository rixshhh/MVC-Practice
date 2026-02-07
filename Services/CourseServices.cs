using Microsoft.EntityFrameworkCore;
using MVC_practice.Data;
using MVC_practice.Models;

namespace MVC_practice.Services
{
    public sealed class CourseServices
    {
        AppDbContext DbContext = new();
        public IEnumerable<CourseViewModel> GetCourses()
        {
            var course = DbContext.Courses
                    .GroupJoin(
                        DbContext.Subjects,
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
}
