using Microsoft.EntityFrameworkCore;
using MVC_practice.Data;
using MVC_practice.Models;
using System.Reflection.Metadata.Ecma335;

namespace MVC_practice.Services
{
    public sealed class StudentServices
    {
        AppDbContext DbContext = new();
        public IEnumerable<StudentViewModel> GetStudents()
        {
            IReadOnlyList<StudentViewModel> Students = DbContext.Students
                 .Select(s => new StudentViewModel
                  {
                      StudentID = s.StudentID,
                      RollNumber = s.RollNumber,
                      FirstName = s.FirstName,
                      LastName = s.LastName,
                      DOB = s.DOB,
                      Gender = s.Gender,
                      Email = s.Email,
                      Phone = s.Phone,
                      Address = s.Address,
                      AdmissionDate = s.AdmissionDate,
                      IsActive = s.IsActive,
                      CreatedAt = s.CreatedAt
                  }).ToList();

            return Students;
        }

        public bool CreateStudent(StudentViewModel student)
        {
            Students createStudent = new Students
            {
                RollNumber = student.RollNumber,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DOB = student.DOB,
                Gender = student.Gender,
                Email = student.Email,
                Phone = student.Phone,
                Address = student.Address,
                AdmissionDate = student.AdmissionDate,
                IsActive = student.IsActive,
                CreatedAt = DateTime.UtcNow.Date
            };

            DbContext.Students.Add(createStudent);
            DbContext.SaveChanges();

            return true;
        }

    }
}
