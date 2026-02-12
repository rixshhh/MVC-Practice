using MVC_practice.Data;
using MVC_practice.DTOs;
using MVC_practice.Models;

namespace MVC_practice.Services;

public sealed class StudentServices
{
    private readonly AppDbContext _DbContext;

    public StudentServices(AppDbContext DbContext)
    {
        _DbContext = DbContext ?? throw new ArgumentNullException(nameof(DbContext));
    }

    public IEnumerable<StudentViewModel> GetStudents()
    {
        IReadOnlyList<StudentViewModel> Students = _DbContext.Students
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
        Students createStudent = new()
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

        _DbContext.Students.Add(createStudent);
        _DbContext.SaveChanges();

        return true;
    }

    public StudentsDTO? GetStudentById(int StudentID)
    {
        Students? student = _DbContext.Students.Find(StudentID);
        if (student is null)
        {
            return null;
        }

        return new StudentsDTO(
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
    }

    public IEnumerable<StudentsDTO> GetStudentsList()
    {
        IReadOnlyList<StudentsDTO> Students = _DbContext.Students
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

        return Students;
    }


    public bool CreateStudentRequest(CreateStudentRequestDTO studentRequest)
    {
        try
        {
            Students? student = _DbContext.Students.FirstOrDefault(s => s.RollNumber == studentRequest.RollNumber);

            if (student is not null)
            {
                throw new Exception($"State with code {studentRequest.RollNumber} already exists.");
            }

            student = new Students
            {
                RollNumber = studentRequest.RollNumber,
                FirstName = studentRequest.FirstName,
                LastName = studentRequest.LastName,
                DOB = studentRequest.DOB,
                Gender = studentRequest.Gender,
                Email = studentRequest.Email,
                Phone = studentRequest.Phone,
                Address = studentRequest.Address,
                AdmissionDate = studentRequest.AdmissionDate,
                IsActive = studentRequest.IsActive,
                CreatedAt = DateTime.UtcNow.Date
            };

            _DbContext.Students.Add(student);
            _DbContext.SaveChanges();

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public StudentsDTO? UpdateStudent(int StudentID, CreateStudentRequestDTO studentRequest)
    {
        try
        {
            Students? student = _DbContext.Students.Find(StudentID);

            if (student is null)
            {
                return null;
            }

            // Roll Number
            bool rollNumberExists = _DbContext.Students
                .Any(s => s.RollNumber == studentRequest.RollNumber && s.StudentID != StudentID);

            if (rollNumberExists)
            {
                throw new Exception($"Roll number '{studentRequest.RollNumber}' already exists.");
            }

            // Email
            bool emailExists = _DbContext.Students
                .Any(s => s.Email == studentRequest.Email && s.StudentID != StudentID);

            if (emailExists)
            {
                throw new Exception($"Email '{studentRequest.Email}' already exists.");
            }


            student.RollNumber = studentRequest.RollNumber;
            student.FirstName = studentRequest.FirstName;
            student.LastName = studentRequest.LastName;
            student.DOB = studentRequest.DOB;
            student.Gender = studentRequest.Gender;
            student.Email = studentRequest.Email;
            student.Phone = studentRequest.Phone;
            student.Address = studentRequest.Address;
            student.AdmissionDate = studentRequest.AdmissionDate;
            student.IsActive = studentRequest.IsActive;
            student.CreatedAt = DateTime.UtcNow.Date;


            _DbContext.SaveChanges();

            return new StudentsDTO(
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
        }
        catch (Exception)
        {
            return null;
        }
    }
}
