using SmartAttendanceSystem.Models;

namespace SmartAttendanceSystem.Helpers;

public static class AppSession
{
    public static Teacher? CurrentTeacher { get; set; }

    public static void Clear() => CurrentTeacher = null;
}
