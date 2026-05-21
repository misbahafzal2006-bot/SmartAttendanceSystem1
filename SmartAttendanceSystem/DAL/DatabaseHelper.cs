using Microsoft.Data.SqlClient;
using SmartAttendanceSystem.Helpers;
using SmartAttendanceSystem.Models;
using System.Data;

namespace SmartAttendanceSystem.DAL;

public static class DatabaseHelper
{
    private static SqlConnection CreateConnection() => new(ConnectionSettings.ConnectionString);

    public static bool TestConnection(out string message)
    {
        try
        {
            using var conn = CreateConnection();
            conn.Open();
            message = "Database connected successfully.";
            return true;
        }
        catch (Exception ex)
        {
            message = ex.Message;
            return false;
        }
    }

    public static Teacher? ValidateTeacher(string username, string password)
    {
        const string sql = @"SELECT TeacherId, Username, Password, FullName, Email, Phone
                             FROM Teachers WHERE Username = @u AND Password = @p";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", password);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return new Teacher
        {
            TeacherId = reader.GetInt32(0),
            Username = reader.GetString(1),
            Password = reader.GetString(2),
            FullName = reader.GetString(3),
            Email = reader.IsDBNull(4) ? null : reader.GetString(4),
            Phone = reader.IsDBNull(5) ? null : reader.GetString(5)
        };
    }

    public static int InsertStudent(Student student)
    {
        const string sql = @"INSERT INTO Students (RollNo, FullName, Email, Phone, Department, FaceLabel, FacePhotoPath)
                             VALUES (@roll, @name, @email, @phone, @dept, @label, @path);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@roll", student.RollNo);
        cmd.Parameters.AddWithValue("@name", student.FullName);
        cmd.Parameters.AddWithValue("@email", (object?)student.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)student.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@dept", (object?)student.Department ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@label", student.FaceLabel);
        cmd.Parameters.AddWithValue("@path", (object?)student.FacePhotoPath ?? DBNull.Value);
        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public static void UpdateStudentFace(int studentId, int faceLabel, string photoPath)
    {
        const string sql = "UPDATE Students SET FaceLabel = @label, FacePhotoPath = @path WHERE StudentId = @id";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@label", faceLabel);
        cmd.Parameters.AddWithValue("@path", photoPath);
        cmd.Parameters.AddWithValue("@id", studentId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public static bool RollNoExists(string rollNo, int excludeId = 0)
    {
        const string sql = "SELECT COUNT(*) FROM Students WHERE RollNo = @roll AND StudentId <> @id";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@roll", rollNo);
        cmd.Parameters.AddWithValue("@id", excludeId);
        conn.Open();
        return (int)cmd.ExecuteScalar()! > 0;
    }

    public static List<Student> GetAllStudents(bool activeOnly = true)
    {
        var list = new List<Student>();
        var sql = activeOnly
            ? "SELECT StudentId, RollNo, FullName, Email, Phone, Department, FaceLabel, FacePhotoPath, RegisteredDate, IsActive FROM Students WHERE IsActive = 1 ORDER BY RollNo"
            : "SELECT StudentId, RollNo, FullName, Email, Phone, Department, FaceLabel, FacePhotoPath, RegisteredDate, IsActive FROM Students ORDER BY RollNo";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(MapStudent(reader));
        }
        return list;
    }

    public static Student? GetStudentById(int studentId)
    {
        const string sql = @"SELECT StudentId, RollNo, FullName, Email, Phone, Department, FaceLabel, FacePhotoPath, RegisteredDate, IsActive
                             FROM Students WHERE StudentId = @id";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", studentId);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapStudent(reader) : null;
    }

    public static List<Subject> GetSubjectsByTeacher(int teacherId)
    {
        var list = new List<Subject>();
        const string sql = @"SELECT SubjectId, SubjectCode, SubjectName, TeacherId, IsActive
                             FROM Subjects WHERE TeacherId = @tid AND IsActive = 1 ORDER BY SubjectName";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@tid", teacherId);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Subject
            {
                SubjectId = reader.GetInt32(0),
                SubjectCode = reader.GetString(1),
                SubjectName = reader.GetString(2),
                TeacherId = reader.GetInt32(3),
                IsActive = reader.GetBoolean(4)
            });
        }
        return list;
    }

    public static List<Subject> GetAllSubjects()
    {
        var list = new List<Subject>();
        const string sql = @"SELECT SubjectId, SubjectCode, SubjectName, TeacherId, IsActive FROM Subjects WHERE IsActive = 1 ORDER BY SubjectName";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Subject
            {
                SubjectId = reader.GetInt32(0),
                SubjectCode = reader.GetString(1),
                SubjectName = reader.GetString(2),
                TeacherId = reader.GetInt32(3),
                IsActive = reader.GetBoolean(4)
            });
        }
        return list;
    }

    public static int InsertSubject(Subject subject)
    {
        const string sql = @"INSERT INTO Subjects (SubjectCode, SubjectName, TeacherId)
                             VALUES (@code, @name, @tid);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@code", subject.SubjectCode);
        cmd.Parameters.AddWithValue("@name", subject.SubjectName);
        cmd.Parameters.AddWithValue("@tid", subject.TeacherId);
        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public static void DeleteSubject(int subjectId)
    {
        const string sql = "UPDATE Subjects SET IsActive = 0 WHERE SubjectId = @id";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", subjectId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public static bool MarkAttendance(int studentId, int subjectId, int teacherId, string status = "Present", string? remarks = null)
    {
        const string sql = @"IF NOT EXISTS (SELECT 1 FROM Attendance WHERE StudentId = @sid AND SubjectId = @sub AND AttendanceDate = CAST(GETDATE() AS DATE))
                             INSERT INTO Attendance (StudentId, SubjectId, AttendanceDate, AttendanceTime, Status, MarkedBy, Remarks)
                             VALUES (@sid, @sub, CAST(GETDATE() AS DATE), CAST(GETDATE() AS TIME), @status, @tid, @remarks)";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@sid", studentId);
        cmd.Parameters.AddWithValue("@sub", subjectId);
        cmd.Parameters.AddWithValue("@status", status);
        cmd.Parameters.AddWithValue("@tid", teacherId);
        cmd.Parameters.AddWithValue("@remarks", (object?)remarks ?? DBNull.Value);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public static bool IsAttendanceMarkedToday(int studentId, int subjectId)
    {
        const string sql = @"SELECT COUNT(*) FROM Attendance
                             WHERE StudentId = @sid AND SubjectId = @sub AND AttendanceDate = CAST(GETDATE() AS DATE)";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@sid", studentId);
        cmd.Parameters.AddWithValue("@sub", subjectId);
        conn.Open();
        return (int)cmd.ExecuteScalar()! > 0;
    }

    public static List<AttendanceRecord> GetAttendanceReport(int? subjectId, DateTime? fromDate, DateTime? toDate, string? rollNo)
    {
        var list = new List<AttendanceRecord>();
        var sql = @"SELECT a.AttendanceId, a.StudentId, s.RollNo, s.FullName, a.SubjectId, sub.SubjectCode, sub.SubjectName,
                           a.AttendanceDate, a.AttendanceTime, a.Status, a.Remarks
                    FROM Attendance a
                    INNER JOIN Students s ON a.StudentId = s.StudentId
                    INNER JOIN Subjects sub ON a.SubjectId = sub.SubjectId
                    WHERE 1=1";

        using var conn = CreateConnection();
        using var cmd = new SqlCommand { Connection = conn };
        if (subjectId.HasValue) { sql += " AND a.SubjectId = @sub"; cmd.Parameters.AddWithValue("@sub", subjectId.Value); }
        if (fromDate.HasValue) { sql += " AND a.AttendanceDate >= @from"; cmd.Parameters.AddWithValue("@from", fromDate.Value.Date); }
        if (toDate.HasValue) { sql += " AND a.AttendanceDate <= @to"; cmd.Parameters.AddWithValue("@to", toDate.Value.Date); }
        if (!string.IsNullOrWhiteSpace(rollNo)) { sql += " AND s.RollNo LIKE @roll"; cmd.Parameters.AddWithValue("@roll", "%" + rollNo.Trim() + "%"); }
        sql += " ORDER BY a.AttendanceDate DESC, a.AttendanceTime DESC";
        cmd.CommandText = sql;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new AttendanceRecord
            {
                AttendanceId = reader.GetInt32(0),
                StudentId = reader.GetInt32(1),
                RollNo = reader.GetString(2),
                StudentName = reader.GetString(3),
                SubjectId = reader.GetInt32(4),
                SubjectCode = reader.GetString(5),
                SubjectName = reader.GetString(6),
                AttendanceDate = reader.GetDateTime(7),
                AttendanceTime = reader.GetTimeSpan(8),
                Status = reader.GetString(9),
                Remarks = reader.IsDBNull(10) ? null : reader.GetString(10)
            });
        }
        return list;
    }

    public static Dictionary<int, int> GetFaceLabelMap()
    {
        var map = new Dictionary<int, int>();
        const string sql = "SELECT FaceLabel, StudentId FROM Students WHERE IsActive = 1 AND FaceLabel > 0";
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            map[reader.GetInt32(0)] = reader.GetInt32(1);
        }
        return map;
    }

    private static Student MapStudent(SqlDataReader reader) => new()
    {
        StudentId = reader.GetInt32(0),
        RollNo = reader.GetString(1),
        FullName = reader.GetString(2),
        Email = reader.IsDBNull(3) ? null : reader.GetString(3),
        Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
        Department = reader.IsDBNull(5) ? null : reader.GetString(5),
        FaceLabel = reader.GetInt32(6),
        FacePhotoPath = reader.IsDBNull(7) ? null : reader.GetString(7),
        RegisteredDate = reader.GetDateTime(8),
        IsActive = reader.GetBoolean(9)
    };
}
