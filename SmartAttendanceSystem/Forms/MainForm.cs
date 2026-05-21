using SmartAttendanceSystem.Helpers;

namespace SmartAttendanceSystem.Forms;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Smart Attendance System - Dashboard";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = UiHelper.Background;

        var teacher = AppSession.CurrentTeacher!;
        Controls.Add(UiHelper.CreateHeader("Dashboard", $"Welcome, {teacher.FullName}"));

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(40),
            AutoScroll = true,
            WrapContents = true
        };

        panel.Controls.Add(CreateMenuCard("Student Registration", "Register students and capture face", () => OpenForm<StudentRegistrationForm>()));
        panel.Controls.Add(CreateMenuCard("Mark Attendance", "Face recognition attendance", () => OpenForm<MarkAttendanceForm>()));
        panel.Controls.Add(CreateMenuCard("Manage Subjects", "Add / view subjects", () => OpenForm<SubjectForm>()));
        panel.Controls.Add(CreateMenuCard("Attendance Report", "View and export reports", () => OpenForm<AttendanceReportForm>()));
        panel.Controls.Add(CreateMenuCard("View Students", "List registered students", () => OpenForm<StudentListForm>()));

        var btnLogout = new Button { Text = "Logout", Width = 120, Height = 36, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        UiHelper.StyleSecondaryButton(btnLogout);
        btnLogout.Location = new Point(Width - 160, 20);
        btnLogout.Click += (_, _) => Close();
        Controls.Add(btnLogout);
        btnLogout.BringToFront();

        Controls.Add(panel);
    }

    private static Panel CreateMenuCard(string title, string desc, Action onClick)
    {
        var card = new Panel
        {
            Size = new Size(280, 160),
            Margin = new Padding(16),
            BackColor = Color.White,
            Cursor = Cursors.Hand
        };
        card.Paint += (_, e) =>
        {
            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using var pen = new Pen(Color.FromArgb(230, 235, 245));
            e.Graphics.DrawRectangle(pen, rect);
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
            ForeColor = UiHelper.Primary,
            Location = new Point(20, 24),
            AutoSize = true
        };
        var lblDesc = new Label
        {
            Text = desc,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.Gray,
            Location = new Point(20, 58),
            Size = new Size(240, 50)
        };
        var btn = new Button { Text = "Open", Width = 100, Location = new Point(20, 110) };
        UiHelper.StylePrimaryButton(btn);

        void Open(object? s, EventArgs e) => onClick();
        card.Click += Open;
        lblTitle.Click += Open;
        lblDesc.Click += Open;
        btn.Click += Open;

        card.Controls.AddRange(new Control[] { lblTitle, lblDesc, btn });
        return card;
    }

    private static void OpenForm<T>() where T : Form, new()
    {
        using var f = new T();
        f.ShowDialog();
    }
}
