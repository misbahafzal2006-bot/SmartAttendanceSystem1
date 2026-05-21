using SmartAttendanceSystem.DAL;
using SmartAttendanceSystem.Helpers;
using SmartAttendanceSystem.Models;

namespace SmartAttendanceSystem.Forms;

public class AttendanceReportForm : Form
{
    private readonly ComboBox _cmbSubject = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtFrom = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly DateTimePicker _dtTo = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly TextBox _txtRoll = new() { Width = 100 };
    private readonly DataGridView _grid = new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White
    };
    private readonly Label _lblSummary = new() { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

    public AttendanceReportForm()
    {
        Text = "Attendance Report";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(960, 600);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Attendance Report", "Filter by subject, date range, or roll number"));

        var filter = new Panel { Location = new Point(20, 88), Size = new Size(900, 70), BackColor = Color.White };
        filter.Controls.Add(new Label { Text = "Subject:", Location = new Point(12, 12), AutoSize = true });
        _cmbSubject.Location = new Point(12, 32);
        filter.Controls.Add(_cmbSubject);

        filter.Controls.Add(new Label { Text = "From:", Location = new Point(250, 12), AutoSize = true });
        _dtFrom.Location = new Point(250, 32);
        _dtFrom.Value = DateTime.Today.AddDays(-30);
        filter.Controls.Add(_dtFrom);

        filter.Controls.Add(new Label { Text = "To:", Location = new Point(390, 12), AutoSize = true });
        _dtTo.Location = new Point(390, 32);
        _dtTo.Value = DateTime.Today;
        filter.Controls.Add(_dtTo);

        filter.Controls.Add(new Label { Text = "Roll No:", Location = new Point(530, 12), AutoSize = true });
        _txtRoll.Location = new Point(530, 32);
        filter.Controls.Add(_txtRoll);

        var btnSearch = new Button { Text = "Generate Report", Location = new Point(650, 28), Width = 130 };
        UiHelper.StylePrimaryButton(btnSearch);
        btnSearch.Click += (_, _) => LoadReport();

        var btnExport = new Button { Text = "Export CSV", Location = new Point(790, 28), Width = 100 };
        UiHelper.StyleSecondaryButton(btnExport);
        btnExport.Click += BtnExport_Click;

        filter.Controls.AddRange(new Control[] { btnSearch, btnExport });

        _grid.Location = new Point(20, 170);
        _grid.Size = new Size(900, 360);
        _grid.Columns.Add("Date", "Date");
        _grid.Columns.Add("Time", "Time");
        _grid.Columns.Add("RollNo", "Roll No");
        _grid.Columns.Add("Student", "Student");
        _grid.Columns.Add("Subject", "Subject");
        _grid.Columns.Add("Status", "Status");

        _lblSummary.Location = new Point(20, 540);

        Controls.AddRange(new Control[] { filter, _grid, _lblSummary });

        _cmbSubject.Items.Add(new SubjectComboItem(null, "All Subjects"));
        foreach (var s in DatabaseHelper.GetAllSubjects())
            _cmbSubject.Items.Add(new SubjectComboItem(s.SubjectId, $"{s.SubjectCode} - {s.SubjectName}"));
        _cmbSubject.SelectedIndex = 0;

        LoadReport();
    }

    private void LoadReport()
    {
        _grid.Rows.Clear();
        int? subjectId = null;
        if (_cmbSubject.SelectedItem is SubjectComboItem item && item.Id.HasValue)
            subjectId = item.Id;

        var records = DatabaseHelper.GetAttendanceReport(subjectId, _dtFrom.Value.Date, _dtTo.Value.Date,
            string.IsNullOrWhiteSpace(_txtRoll.Text) ? null : _txtRoll.Text.Trim());

        foreach (var r in records)
        {
            _grid.Rows.Add(
                r.AttendanceDate.ToString("dd-MM-yyyy"),
                r.AttendanceTime.ToString(@"hh\:mm\:ss"),
                r.RollNo,
                r.StudentName,
                $"{r.SubjectCode} - {r.SubjectName}",
                r.Status);
        }

        var present = records.Count(r => r.Status == "Present");
        _lblSummary.Text = $"Total Records: {records.Count} | Present: {present}";
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        if (_grid.Rows.Count == 0)
        {
            MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"AttendanceReport_{DateTime.Now:yyyyMMdd}.csv"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        var lines = new List<string> { "Date,Time,Roll No,Student,Subject,Status" };
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.IsNewRow) continue;
            lines.Add(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value}\"")));
        }
        File.WriteAllLines(sfd.FileName, lines);
        MessageBox.Show("Report exported successfully.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private sealed class SubjectComboItem(int? id, string text)
    {
        public int? Id { get; } = id;
        public override string ToString() => text;
    }
}
