using MVC_practice.Data;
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
                Department = f.Department,
                HireDate = f.HireDate
            }).ToList();

        return faculty;
    }
}
