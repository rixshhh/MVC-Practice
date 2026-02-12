using System.ComponentModel.DataAnnotations;

namespace MVC_practice.Models;

public class FacultyViewModel
{
    [Key] public int FacultyID { get; set; }

    public required string FacultyName { get; set; }
    public required string Department { get; set; }

    public required string Email { get; set; }

    public required string Phone { get; set; }
    public required DateOnly? HireDate { get; set; }

    public required bool IsActive { get; set; }
}
