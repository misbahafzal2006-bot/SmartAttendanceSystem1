namespace SmartAttendanceSystem.Models;

public class AttendanceRecord
{
    public int AttendanceId { get; set; }
    public int StudentId { get; set; }
    public string RollNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public DateTime AttendanceDate { get; set; }
    public TimeSpan AttendanceTime { get; set; }
    public string Status { get; set; } = "Present";
    public string? Remarks { get; set; }
}
