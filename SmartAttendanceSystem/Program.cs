namespace SmartAttendanceSystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Helpers.SetupHelper.EnsureHaarCascade();
        Application.Run(new Forms.LoginForm());
    }
}
