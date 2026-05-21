using OpenCvSharp;
using OpenCvSharp.Face;
using SmartAttendanceSystem.DAL;

namespace SmartAttendanceSystem.Services;

public class FaceRecognitionService : IDisposable
{
    private readonly CascadeClassifier _faceDetector;
    private readonly LBPHFaceRecognizer _recognizer;
    private readonly string _modelPath;
    private readonly string _trainingRoot;
    private readonly string _cascadePath;
    private Dictionary<int, int> _labelToStudentId = new();

    public FaceRecognitionService()
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        _cascadePath = Path.Combine(baseDir, "HaarCascade", "haarcascade_frontalface_default.xml");
        _modelPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SmartAttendanceSystem", "lbph_model.yml");
        _trainingRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SmartAttendanceSystem", "FaceTraining");

        Directory.CreateDirectory(Path.GetDirectoryName(_modelPath)!);
        Directory.CreateDirectory(_trainingRoot);

        if (!File.Exists(_cascadePath))
            throw new FileNotFoundException("Haar cascade file missing. Place haarcascade_frontalface_default.xml in HaarCascade folder.", _cascadePath);

        _faceDetector = new CascadeClassifier(_cascadePath);
        _recognizer = LBPHFaceRecognizer.Create(1, 8, 8, 8, 100.0);
        ReloadModel();
    }

    public void ReloadModel()
    {
        _labelToStudentId = DatabaseHelper.GetFaceLabelMap();
        if (File.Exists(_modelPath))
        {
            _recognizer.Read(_modelPath);
        }
    }

    public Mat? DetectLargestFace(Mat frame)
    {
        using var gray = new Mat();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.EqualizeHist(gray, gray);
        var faces = _faceDetector.DetectMultiScale(gray, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(80, 80));
        if (faces.Length == 0) return null;
        var face = faces.OrderByDescending(f => f.Width * f.Height).First();
        return new Mat(gray, face);
    }

    public void DrawFaceRectangle(Mat frame, Mat faceGray)
    {
        // Re-detect for drawing on color frame
        using var gray = new Mat();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        var faces = _faceDetector.DetectMultiScale(gray, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(80, 80));
        if (faces.Length == 0) return;
        var face = faces.OrderByDescending(f => f.Width * f.Height).First();
        Cv2.Rectangle(frame, face, Scalar.LimeGreen, 2);
    }

    public bool CaptureTrainingSample(Mat frame, int faceLabel)
    {
        var face = DetectLargestFace(frame);
        if (face == null) return false;

        var studentDir = Path.Combine(_trainingRoot, faceLabel.ToString());
        Directory.CreateDirectory(studentDir);
        var fileName = Path.Combine(studentDir, $"{DateTime.Now:yyyyMMddHHmmssfff}.png");
        Cv2.ImWrite(fileName, face);
        face.Dispose();
        return true;
    }

    public int TrainModelFromDatabase()
    {
        var images = new List<Mat>();
        var labels = new List<int>();

        foreach (var student in DatabaseHelper.GetAllStudents())
        {
            if (student.FaceLabel <= 0) continue;
            var dir = Path.Combine(_trainingRoot, student.FaceLabel.ToString());
            if (!Directory.Exists(dir)) continue;
            foreach (var file in Directory.GetFiles(dir, "*.png"))
            {
                var img = Cv2.ImRead(file, ImreadModes.Grayscale);
                if (img.Empty()) continue;
                Cv2.Resize(img, img, new OpenCvSharp.Size(200, 200));
                images.Add(img);
                labels.Add(student.FaceLabel);
            }
        }

        if (images.Count == 0) return 0;

        _recognizer.Train(images, labels);
        _recognizer.Write(_modelPath);
        foreach (var img in images) img.Dispose();
        ReloadModel();
        return images.Count;
    }

    public (bool Success, int StudentId, string StudentName, double Confidence) Recognize(Mat frame)
    {
        if (!File.Exists(_modelPath) || _labelToStudentId.Count == 0)
            return (false, 0, "", 0);

        var face = DetectLargestFace(frame);
        if (face == null) return (false, 0, "", 0);

        Cv2.Resize(face, face, new OpenCvSharp.Size(200, 200));
        _recognizer.Predict(face, out var label, out var confidence);
        face.Dispose();

        // LBPH: lower confidence = better match (typical threshold < 80)
        if (confidence > 85 || !_labelToStudentId.TryGetValue(label, out var studentId))
            return (false, 0, "", confidence);

        var student = DatabaseHelper.GetStudentById(studentId);
        if (student == null) return (false, 0, "", confidence);

        return (true, studentId, student.FullName, confidence);
    }

    public string GetTrainingFolder(int faceLabel) => Path.Combine(_trainingRoot, faceLabel.ToString());

    public void Dispose()
    {
        _faceDetector.Dispose();
        _recognizer.Dispose();
    }
}
