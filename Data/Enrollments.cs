using System.ComponentModel.DataAnnotations;

namespace MVC_practice.Data
{
    public sealed class Enrollments
    {
        [Key] public int EnrollmentID { get; set; }

        public int StudentID { get; set; }
        public int CourseID { get; set; }
        public required string Status { get; set; }
    }
}
