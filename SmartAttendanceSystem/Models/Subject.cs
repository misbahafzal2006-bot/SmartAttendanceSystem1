namespace SmartAttendanceSystem.Models;

public class Subject
{
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public bool IsActive { get; set; } = true;
}
