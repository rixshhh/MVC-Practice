using MVC_practice.Data;
using MVC_practice.DTOs;
using MVC_practice.Models;

namespace MVC_practice.Services;

public class FacultyServices
{
    private readonly AppDbContext _DbContext;

    public FacultyServices(AppDbContext DbContext)
    {
        _DbContext = DbContext ?? throw new ArgumentNullException(nameof(DbContext));
    }

    public IEnumerable<FacultyViewModel> getFacultyDetails()
    {
        IReadOnlyList<FacultyViewModel> faculty = _DbContext.Faculty
            .Select(f => new FacultyViewModel
            {
                FacultyID = f.FacultyID,
                FacultyName = f.FacultyName,
                Email = f.Email,
                Phone = f.Phone,
                Department = f.Department,
                HireDate = f.HireDate,
                IsActive = f.IsActive
            }).ToList();

        return faculty;
    }

    public IEnumerable<FacultyViewModel> GetAllFacultyDetails()
    {
        IReadOnlyList<FacultyViewModel> faculty = _DbContext.Faculty
            .Select(f => new FacultyViewModel
            {
                FacultyID = f.FacultyID,
                FacultyName = f.FacultyName,
                Email = f.Email,
                Phone = f.Phone,
                Department = f.Department,
                HireDate = f.HireDate,
                IsActive = f.IsActive
            }).ToList();

        return faculty;
    }

    public FacultyDTO? GetFacultyDetailsById(int FacultyID)
    {
        Faculty? faculty = _DbContext.Faculty.Find(FacultyID);
        if (faculty is null)
        {
            return null;
        }

        return new FacultyDTO(
            faculty.FacultyID,
            faculty.FacultyName,
            faculty.Email,
            faculty.Phone,
            faculty.Department,
            faculty.HireDate,
            faculty.IsActive
        );
    }

    public bool CreateFacultyRequest(CreateFacultyRequestDTO facultyRequest)
    {
        try
        {
            Faculty? faculty = _DbContext.Faculty.FirstOrDefault(f => f.FacultyName == facultyRequest.FacultyName);

            if (faculty is not null)
            {
                throw new Exception($"State with code {facultyRequest.FacultyName} already exists.");
            }

            faculty = new Faculty
            {
                FacultyName = facultyRequest.FacultyName,
                Department = facultyRequest.Department,
                Email = facultyRequest.Email,
                Phone = facultyRequest.Phone,
                HireDate = facultyRequest.HireDate,
                IsActive = facultyRequest.IsActive
            };

            _DbContext.Faculty.Add(faculty);
            _DbContext.SaveChanges();

            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}
