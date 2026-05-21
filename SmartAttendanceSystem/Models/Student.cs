namespace SmartAttendanceSystem.Models;

public class Student
{
    public int StudentId { get; set; }
    public string RollNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Department { get; set; }
    public int FaceLabel { get; set; }
    public string? FacePhotoPath { get; set; }
    public DateTime RegisteredDate { get; set; }
    public bool IsActive { get; set; } = true;
}
