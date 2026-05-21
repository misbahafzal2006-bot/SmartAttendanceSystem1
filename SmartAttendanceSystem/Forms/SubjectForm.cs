using SmartAttendanceSystem.DAL;
using SmartAttendanceSystem.Helpers;
using SmartAttendanceSystem.Models;

namespace SmartAttendanceSystem.Forms;

public class SubjectForm : Form
{
    private readonly TextBox _txtCode = new() { Width = 200 };
    private readonly TextBox _txtName = new() { Width = 280 };
    private readonly DataGridView _grid = new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White
    };

    public SubjectForm()
    {
        Text = "Manage Subjects";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(720, 520);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Manage Subjects", "Add subjects for attendance"));

        var panel = new Panel { Location = new Point(20, 90), Size = new Size(660, 80), BackColor = Color.White };
        panel.Controls.Add(new Label { Text = "Subject Code:", Location = new Point(12, 16), AutoSize = true });
        _txtCode.Location = new Point(12, 36);
        panel.Controls.Add(_txtCode);
        panel.Controls.Add(new Label { Text = "Subject Name:", Location = new Point(230, 16), AutoSize = true });
        _txtName.Location = new Point(230, 36);
        panel.Controls.Add(_txtName);

        var btnAdd = new Button { Text = "Add Subject", Location = new Point(530, 32), Width = 110 };
        UiHelper.StylePrimaryButton(btnAdd);
        btnAdd.Click += BtnAdd_Click;
        panel.Controls.Add(btnAdd);

        _grid.Location = new Point(20, 185);
        _grid.Size = new Size(660, 280);
        _grid.Columns.Add("Id", "ID");
        _grid.Columns.Add("Code", "Code");
        _grid.Columns.Add("Name", "Subject Name");
        _grid.Columns["Id"].Visible = false;

        var btnDelete = new Button { Text = "Remove Selected", Location = new Point(20, 475), Width = 140 };
        UiHelper.StyleSecondaryButton(btnDelete);
        btnDelete.Click += BtnDelete_Click;

        Controls.AddRange(new Control[] { panel, _grid, btnDelete });
        LoadGrid();
    }

    private void LoadGrid()
    {
        _grid.Rows.Clear();
        foreach (var s in DatabaseHelper.GetSubjectsByTeacher(AppSession.CurrentTeacher!.TeacherId))
        {
            _grid.Rows.Add(s.SubjectId, s.SubjectCode, s.SubjectName);
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        var code = _txtCode.Text.Trim();
        var name = _txtName.Text.Trim();
        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Enter subject code and name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            DatabaseHelper.InsertSubject(new Subject
            {
                SubjectCode = code,
                SubjectName = name,
                TeacherId = AppSession.CurrentTeacher!.TeacherId
            });
            _txtCode.Clear();
            _txtName.Clear();
            LoadGrid();
            MessageBox.Show("Subject added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow == null) return;
        var id = (int)_grid.CurrentRow.Cells["Id"].Value;
        if (MessageBox.Show("Remove this subject?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        DatabaseHelper.DeleteSubject(id);
        LoadGrid();
    }
}
