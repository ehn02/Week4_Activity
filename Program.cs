using Week4_Activity.Students;

namespace Week4_Activity;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        string dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Week4_Activity");
        var repository = new StudentRepository(Path.Combine(dataDirectory, "students.db"));
        Application.Run(new StudentForm(repository));
    }
}
