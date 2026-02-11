namespace MVC_practice.DTOs;

public sealed class CourseDTO(
    int CourseID,
    string CourseName,
    string CourseCode,
    int DurationMonths,
    decimal TotalFees,
    DateTime CreatedAt
)
{
    public int CourseID { get; } = CourseID;

    public string CourseName { get; } = CourseName;

    public string CourseCode { get; } = CourseCode;

    public int DurationMonths { get; } = DurationMonths;

    public decimal TotalFees { get; } = TotalFees;

    public DateTime CreatedAt { get; } = CreatedAt;
}
