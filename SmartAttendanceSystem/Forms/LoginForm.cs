using SmartAttendanceSystem.DAL;
using SmartAttendanceSystem.Helpers;

namespace SmartAttendanceSystem.Forms;

public class LoginForm : Form
{
    private readonly TextBox _txtUser = new() { Width = 280 };
    private readonly TextBox _txtPass = new() { Width = 280, UseSystemPasswordChar = true };
    private readonly Label _lblStatus = new() { AutoSize = true, ForeColor = Color.DarkRed };

    public LoginForm()
    {
        Text = "Smart Attendance System - Teacher Login";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(460, 420);
        BackColor = UiHelper.Background;

        var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = UiHelper.Primary };
        header.Controls.Add(new Label
        {
            Text = "Smart Attendance System",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(24, 28)
        });
        header.Controls.Add(new Label
        {
            Text = "Face Recognition Based Attendance",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(220, 230, 255),
            AutoSize = true,
            Location = new Point(26, 62)
        });

        var card = new Panel
        {
            Location = new Point(40, 140),
            Size = new Size(380, 250),
            BackColor = Color.White
        };

        var lblTitle = new Label
        {
            Text = "Teacher Login",
            Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(40, 40, 40),
            Location = new Point(24, 16),
            AutoSize = true
        };

        var lblUser = new Label { Text = "Username", Location = new Point(24, 56), AutoSize = true };
        _txtUser.Location = new Point(24, 76);

        var lblPass = new Label { Text = "Password", Location = new Point(24, 112), AutoSize = true };
        _txtPass.Location = new Point(24, 132);

        var btnLogin = new Button { Text = "Login", Width = 280, Location = new Point(24, 172) };
        UiHelper.StylePrimaryButton(btnLogin);
        btnLogin.Click += BtnLogin_Click;

        var btnTestDb = new Button { Text = "Test Database Connection", Width = 280, Location = new Point(24, 218) };
        UiHelper.StyleSecondaryButton(btnTestDb);
        btnTestDb.Click += (_, _) =>
        {
            if (DatabaseHelper.TestConnection(out var msg))
                MessageBox.Show(msg, "Database", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(msg, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };

        _lblStatus.Location = new Point(24, 200);

        card.Controls.AddRange(new Control[] { lblTitle, lblUser, _txtUser, lblPass, _txtPass, btnLogin, btnTestDb });

        Controls.Add(card);
        Controls.Add(header);

        AcceptButton = btnLogin;
        _txtUser.Text = "admin";
        _txtPass.Text = "admin123";
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        var user = _txtUser.Text.Trim();
        var pass = _txtPass.Text;
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var teacher = DatabaseHelper.ValidateTeacher(user, pass);
        if (teacher == null)
        {
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        AppSession.CurrentTeacher = teacher;
        Hide();
        using var main = new MainForm();
        main.ShowDialog();
        Show();
        AppSession.Clear();
    }
}
