namespace SmartAttendanceSystem.Helpers;

public static class SetupHelper
{
    private const string CascadeUrl =
        "https://raw.githubusercontent.com/opencv/opencv/master/data/haarcascades/haarcascade_frontalface_default.xml";

    public static void EnsureHaarCascade()
    {
        var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HaarCascade");
        var path = Path.Combine(dir, "haarcascade_frontalface_default.xml");
        if (File.Exists(path) && new FileInfo(path).Length > 100_000)
            return;

        try
        {
            Directory.CreateDirectory(dir);
            using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
            var bytes = client.GetByteArrayAsync(CascadeUrl).GetAwaiter().GetResult();
            File.WriteAllBytes(path, bytes);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not download face detection file.\n\n" +
                "Run Setup.ps1 from project folder OR place haarcascade_frontalface_default.xml in HaarCascade folder.\n\n" +
                ex.Message,
                "Setup",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
