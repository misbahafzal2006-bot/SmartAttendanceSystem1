using SmartAttendanceSystem.DAL;
using SmartAttendanceSystem.Helpers;

namespace SmartAttendanceSystem.Forms;

public class StudentListForm : Form
{
    public StudentListForm()
    {
        Text = "Registered Students";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(800, 500);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Students", "All registered students"));

        var grid = new DataGridView
        {
            Location = new Point(20, 90),
            Size = new Size(740, 360),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };
        grid.Columns.Add("RollNo", "Roll No");
        grid.Columns.Add("Name", "Full Name");
        grid.Columns.Add("Dept", "Department");
        grid.Columns.Add("Face", "Face Trained");
        grid.Columns.Add("Date", "Registered");

        foreach (var s in DatabaseHelper.GetAllStudents())
        {
            grid.Rows.Add(s.RollNo, s.FullName, s.Department ?? "-", s.FaceLabel > 0 ? "Yes" : "No",
                s.RegisteredDate.ToString("dd-MM-yyyy"));
        }

        Controls.Add(grid);
    }
}
