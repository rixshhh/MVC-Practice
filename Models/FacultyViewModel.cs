using System.ComponentModel.DataAnnotations;

namespace MVC_practice.Models;

public class FacultyViewModel
{
    [Key] public int FacultyID { get; set; }

    public required string FacultyName { get; set; }
    public required string Department { get; set; }

    public required DateOnly? HireDate { get; set; }
}
