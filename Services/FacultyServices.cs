using MVC_practice.Data;
using MVC_practice.Models;

namespace MVC_practice.Services;

public class FacultyServices
{
    public IEnumerable<FacultyViewModel> getFacultyDetails()
    {
        AppDbContext DbContext = new();

        IReadOnlyList<FacultyViewModel> faculty = DbContext.Faculty
            .Select(f => new FacultyViewModel
            {
                FacultyID = f.FacultyID,
                FacultyName = f.FacultyName,
                Department = f.Department,
                HireDate = f.HireDate
            }).ToList();

        return faculty;
    }
}