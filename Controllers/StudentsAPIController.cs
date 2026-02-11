using Microsoft.AspNetCore.Mvc;
using MVC_practice.Data;
using MVC_practice.DTOs;

namespace MVC_practice.Controllers
{
    public class StudentsAPIController : ControllerBase
    {
        private readonly AppDbContext _DbContext;

        public StudentsAPIController(AppDbContext DbContext)
        {
            _DbContext = DbContext ?? throw new ArgumentNullException(nameof(DbContext));
        }

        [HttpGet]
        [Route("/api/StudentDetails")]
        public IActionResult GetAllStudent()
        {
            IList<StudentsDTO> Students = _DbContext.Students
            .Select(s => new StudentsDTO
                (
                    s.StudentID,
                    s.RollNumber,
                    s.FirstName,
                    s.LastName,
                    s.DOB,
                    s.Gender,
                    s.Email,
                    s.Phone,
                    s.Address,
                    s.AdmissionDate,
                    s.IsActive,
                    s.CreatedAt
                )).ToList();

            return Ok(Students);
        }

        [HttpGet]
        [Route("/api/StudentDetails/{StudentID:int}")]
        public IActionResult GetStudentById(int StudentID)
        {
            Students? student = _DbContext.Students.Find(StudentID);

            if (student == null)
            {
                return NotFound();
            }

            StudentsDTO studentById = new(

                    student.StudentID,
                    student.RollNumber,
                    student.FirstName,
                    student.LastName,
                    student.DOB,
                    student.Gender,
                    student.Email,
                    student.Phone,
                    student.Address,
                    student.AdmissionDate,
                    student.IsActive,
                    student.CreatedAt
                );

            return Ok(studentById);
        }

    }
}
