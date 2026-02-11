namespace MVC_practice.DTOs;

public class AttendenceDTO(
    int AttendanceID,
    int StudentID,
    int SubjectsID,
    DateOnly AttendanceDate,
    string Status,
    int MarkedBy
)
{
    public int AttendanceID { get; } = AttendanceID;

    public int StudentID { get; } = StudentID;
    public int SubjectID { get; } = SubjectsID;

    public DateOnly AttendanceDate { get; } = AttendanceDate;

    public string Status { get; } = Status;

    public int MarkedBy { get; } = MarkedBy;
}
