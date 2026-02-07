using MVC_practice.Data;

namespace MVC_practice.Models
{
    public class CourseSubjectPageViewModel
    {
        public required List<Courses> Courses { get; set; }
        public List<Subjects> Subjects { get; set; }
        public required List<CourseViewModel> CourseSubjects { get; set; }
    }
}
