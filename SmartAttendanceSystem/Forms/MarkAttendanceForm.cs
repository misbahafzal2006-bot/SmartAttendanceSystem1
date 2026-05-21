using OpenCvSharp;
using OpenCvSharp.Extensions;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using SmartAttendanceSystem.DAL;
using SmartAttendanceSystem.Helpers;
using SmartAttendanceSystem.Models;
using SmartAttendanceSystem.Services;

namespace SmartAttendanceSystem.Forms;

public class MarkAttendanceForm : Form
{
    private readonly ComboBox _cmbSubject = new() { Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly PictureBox _picCamera = new() { Size = new Size(480, 360), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
    private readonly Label _lblResult = new() { Font = new Font("Segoe UI", 12F, FontStyle.Bold), AutoSize = true, ForeColor = UiHelper.Primary };
    private readonly Label _lblInfo = new() { AutoSize = true, ForeColor = Color.Gray };
    private readonly DataGridView _gridToday = new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        Height = 180
    };

    private VideoCapture? _camera;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 33 };
    private FaceRecognitionService? _faceService;
    private Mat? _currentFrame;
    private bool _processing;

    public MarkAttendanceForm()
    {
        Text = "Mark Attendance";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1000, 700);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Mark Attendance", "Select subject and scan student face"));

        var lblSub = new Label { Text = "Select Subject:", Location = new Point(24, 88), AutoSize = true };
        _cmbSubject.Location = new Point(130, 84);
        LoadSubjects();

        var btnStart = new Button { Text = "Start Camera", Location = new Point(470, 82), Width = 120 };
        UiHelper.StyleSecondaryButton(btnStart);
        btnStart.Click += (_, _) => StartCamera();

        var btnMark = new Button { Text = "Mark Attendance (Scan Face)", Location = new Point(600, 82), Width = 200 };
        UiHelper.StylePrimaryButton(btnMark);
        btnMark.Click += BtnMark_Click;

        _picCamera.Location = new Point(24, 130);
        _lblResult.Location = new Point(520, 130);
        _lblInfo.Location = new Point(520, 170);
        _lblInfo.MaximumSize = new Size(440, 0);

        _gridToday.Location = new Point(24, 510);
        _gridToday.Width = 940;
        _gridToday.Columns.Add("RollNo", "Roll No");
        _gridToday.Columns.Add("Name", "Student Name");
        _gridToday.Columns.Add("Time", "Time");
        _gridToday.Columns.Add("Status", "Status");

        Controls.AddRange(new Control[] { lblSub, _cmbSubject, btnStart, btnMark, _picCamera, _lblResult, _lblInfo, _gridToday });

        _timer.Tick += Timer_Tick;
        FormClosing += (_, _) => StopCamera();
    }

    private void LoadSubjects()
    {
        _cmbSubject.Items.Clear();
        var teacherId = AppSession.CurrentTeacher!.TeacherId;
        foreach (var s in DatabaseHelper.GetSubjectsByTeacher(teacherId))
        {
            _cmbSubject.Items.Add(new SubjectItem(s));
        }
        if (_cmbSubject.Items.Count > 0) _cmbSubject.SelectedIndex = 0;
    }

    private void BtnMark_Click(object? sender, EventArgs e)
    {
        if (_cmbSubject.SelectedItem is not SubjectItem subItem)
        {
            MessageBox.Show("Please select a subject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_currentFrame == null)
        {
            MessageBox.Show("Start the camera first.", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_processing) return;
        _processing = true;

        try
        {
            _faceService ??= new FaceRecognitionService();
            _faceService.ReloadModel();
            var (success, studentId, name, confidence) = _faceService.Recognize(_currentFrame);

            if (!success)
            {
                _lblResult.ForeColor = Color.DarkRed;
                _lblResult.Text = "Face not recognized";
                _lblInfo.Text = $"Try again. Confidence: {confidence:F1}";
                return;
            }

            if (DatabaseHelper.IsAttendanceMarkedToday(studentId, subItem.Subject.SubjectId))
            {
                _lblResult.ForeColor = Color.OrangeRed;
                _lblResult.Text = $"Already marked: {name}";
                _lblInfo.Text = "Attendance for today already exists for this subject.";
                return;
            }

            var marked = DatabaseHelper.MarkAttendance(studentId, subItem.Subject.SubjectId, AppSession.CurrentTeacher!.TeacherId);
            if (marked)
            {
                _lblResult.ForeColor = Color.ForestGreen;
                _lblResult.Text = $"Present: {name}";
                _lblInfo.Text = $"Roll: {DatabaseHelper.GetStudentById(studentId)?.RollNo} | Confidence: {confidence:F1}";
                _gridToday.Rows.Insert(0, DatabaseHelper.GetStudentById(studentId)?.RollNo, name, DateTime.Now.ToString("HH:mm:ss"), "Present");
            }
            else
            {
                _lblResult.Text = "Could not mark attendance";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _processing = false;
        }
    }

    private void StartCamera()
    {
        try
        {
            StopCamera();
            _faceService = new FaceRecognitionService();
            _camera = new VideoCapture(0);
            if (!_camera.IsOpened())
            {
                MessageBox.Show("Webcam not found.", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _timer.Start();
            _lblInfo.Text = "Camera started. Click 'Mark Attendance' when student is in frame.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void StopCamera()
    {
        _timer.Stop();
        _camera?.Release();
        _camera?.Dispose();
        _camera = null;
        _currentFrame?.Dispose();
        _currentFrame = null;
        _faceService?.Dispose();
        _faceService = null;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_camera == null || !_camera.IsOpened()) return;
        using var frame = new Mat();
        _camera.Read(frame);
        if (frame.Empty()) return;
        _currentFrame?.Dispose();
        _currentFrame = frame.Clone();
        _faceService?.DrawFaceRectangle(_currentFrame, frame);
        _picCamera.Image?.Dispose();
        _picCamera.Image = BitmapConverter.ToBitmap(_currentFrame);
    }

    private sealed class SubjectItem(Subject subject)
    {
        public Subject Subject { get; } = subject;
        public override string ToString() => $"{subject.SubjectCode} - {subject.SubjectName}";
    }
}
