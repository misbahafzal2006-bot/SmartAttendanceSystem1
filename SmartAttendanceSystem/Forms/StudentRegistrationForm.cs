using OpenCvSharp;
using OpenCvSharp.Extensions;
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;
using SmartAttendanceSystem.DAL;
using SmartAttendanceSystem.Helpers;
using SmartAttendanceSystem.Models;
using SmartAttendanceSystem.Services;

namespace SmartAttendanceSystem.Forms;

public class StudentRegistrationForm : Form
{
    private readonly TextBox _txtRoll = new() { Width = 200 };
    private readonly TextBox _txtName = new() { Width = 200 };
    private readonly TextBox _txtEmail = new() { Width = 200 };
    private readonly TextBox _txtPhone = new() { Width = 200 };
    private readonly TextBox _txtDept = new() { Width = 200 };
    private readonly PictureBox _picCamera = new() { Size = new Size(400, 300), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
    private readonly Label _lblSamples = new() { AutoSize = true, ForeColor = UiHelper.Primary };
    private readonly Label _lblStatus = new() { AutoSize = true, ForeColor = Color.DarkGreen };

    private VideoCapture? _camera;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 33 };
    private FaceRecognitionService? _faceService;
    private Mat? _currentFrame;
    private int _faceLabel;
    private int _studentId;
    private int _sampleCount;
    private Button? _btnCapture;

    public StudentRegistrationForm()
    {
        Text = "Student Registration";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(900, 580);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Student Registration", "Register student and train face samples"));

        var left = new Panel { Location = new Point(20, 90), Size = new Size(420, 430), BackColor = Color.White };
        int y = 16;
        void AddField(string label, Control ctrl)
        {
            left.Controls.Add(new Label { Text = label, Location = new Point(16, y), AutoSize = true });
            y += 22;
            ctrl.Location = new Point(16, y);
            left.Controls.Add(ctrl);
            y += 36;
        }

        AddField("Roll Number *", _txtRoll);
        AddField("Full Name *", _txtName);
        AddField("Email", _txtEmail);
        AddField("Phone", _txtPhone);
        AddField("Department", _txtDept);

        var btnSave = new Button { Text = "1. Save Student", Width = 180, Location = new Point(16, y) };
        UiHelper.StylePrimaryButton(btnSave);
        btnSave.Click += BtnSaveStudent_Click;

        _btnCapture = new Button { Text = "2. Capture Face Sample", Width = 180, Location = new Point(210, y), Enabled = false };
        UiHelper.StyleSecondaryButton(_btnCapture);
        _btnCapture.Click += BtnCapture_Click;

        y += 50;
        var btnTrain = new Button { Text = "3. Train Face Model", Width = 374, Location = new Point(16, y) };
        UiHelper.StylePrimaryButton(btnTrain);
        btnTrain.Click += BtnTrain_Click;

        _lblSamples.Location = new Point(16, y + 50);
        _lblStatus.Location = new Point(16, y + 72);
        left.Controls.AddRange(new Control[] { btnSave, _btnCapture, btnTrain, _lblSamples, _lblStatus });

        _picCamera.Location = new Point(460, 100);
        var btnStartCam = new Button { Text = "Start Camera", Location = new Point(460, 410), Width = 120 };
        UiHelper.StyleSecondaryButton(btnStartCam);
        btnStartCam.Click += (_, _) => StartCamera();

        var btnStopCam = new Button { Text = "Stop Camera", Location = new Point(590, 410), Width = 120 };
        UiHelper.StyleSecondaryButton(btnStopCam);
        btnStopCam.Click += (_, _) => StopCamera();

        Controls.AddRange(new Control[] { left, _picCamera, btnStartCam, btnStopCam });

        _timer.Tick += Timer_Tick;
        FormClosing += (_, _) => StopCamera();
        _lblSamples.Text = "Face samples captured: 0 (need at least 15)";
    }

    private void BtnSaveStudent_Click(object? sender, EventArgs e)
    {
        var roll = _txtRoll.Text.Trim();
        var name = _txtName.Text.Trim();
        if (string.IsNullOrEmpty(roll) || string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Roll number and full name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (DatabaseHelper.RollNoExists(roll))
        {
            MessageBox.Show("Roll number already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _faceService ??= new FaceRecognitionService();
            _studentId = DatabaseHelper.InsertStudent(new Student
            {
                RollNo = roll,
                FullName = name,
                Email = string.IsNullOrWhiteSpace(_txtEmail.Text) ? null : _txtEmail.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(_txtPhone.Text) ? null : _txtPhone.Text.Trim(),
                Department = string.IsNullOrWhiteSpace(_txtDept.Text) ? null : _txtDept.Text.Trim(),
                FaceLabel = 0
            });

            _faceLabel = _studentId;
            var photoPath = _faceService.GetTrainingFolder(_faceLabel);
            DatabaseHelper.UpdateStudentFace(_studentId, _faceLabel, photoPath);

            _lblStatus.Text = $"Student saved (ID: {_studentId}). Now capture face samples.";
            if (_btnCapture != null) _btnCapture.Enabled = true;
            StartCamera();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCapture_Click(object? sender, EventArgs e)
    {
        if (_currentFrame == null || _faceService == null || _faceLabel == 0)
        {
            MessageBox.Show("Start camera and save student first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_faceService.CaptureTrainingSample(_currentFrame, _faceLabel))
        {
            _sampleCount++;
            _lblSamples.Text = $"Face samples captured: {_sampleCount} (need at least 15)";
            _lblStatus.Text = "Sample captured. Move head slightly and capture more.";
        }
        else
        {
            _lblStatus.ForeColor = Color.DarkRed;
            _lblStatus.Text = "No face detected. Look at the camera.";
        }
    }

    private void BtnTrain_Click(object? sender, EventArgs e)
    {
        if (_sampleCount < 15)
        {
            MessageBox.Show("Capture at least 15 face samples for better accuracy.", "Training", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _faceService ??= new FaceRecognitionService();
            var count = _faceService.TrainModelFromDatabase();
            MessageBox.Show($"Face model trained with {count} images.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _lblStatus.ForeColor = Color.DarkGreen;
            _lblStatus.Text = "Face model trained successfully!";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Training Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void StartCamera()
    {
        try
        {
            StopCamera();
            _faceService ??= new FaceRecognitionService();
            _camera = new VideoCapture(0);
            if (!_camera.IsOpened())
            {
                MessageBox.Show("Webcam not found.", "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _timer.Start();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
}
