using System;
using System.IO;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        string connStr = LoadConnectionString();
        if (string.IsNullOrWhiteSpace(connStr))
        {
            MessageBox.Show(
                "Missing dbconfig.txt.\nCopy dbconfig.example.txt to dbconfig.txt and enter your MySQL credentials.",
                "Database Configuration Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        var authService = new AuthService(connStr);
        IHabitRepository repository = new HabitRepository(connStr);
        var analytics = new HabitAnalyticsService();

        while (true)
        {
            try
            {
                using var loginForm = new LoginForm(authService);
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.CurrentSession == null)
                    break;

                using var dashboard = new DashboardForm(repository, analytics, loginForm.CurrentSession);
                Application.Run(dashboard);

                if (!dashboard.SignOutRequested)
                    break;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to MySQL:\n{ex.Message}", "Connection Error");
                break;
            }
        }
    }

    // Reads connection string from environment variable or local dbconfig.txt
    private static string LoadConnectionString()
    {
        string? envConn = Environment.GetEnvironmentVariable("HABIT_TRACKER_CONN");
        if (!string.IsNullOrWhiteSpace(envConn))
            return envConn.Trim();

        string[] searchPaths =
        {
            Path.Combine(AppContext.BaseDirectory, "dbconfig.txt"),
            Path.Combine(Directory.GetCurrentDirectory(), "dbconfig.txt"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "dbconfig.txt"))
        };

        foreach (string path in searchPaths)
        {
            if (File.Exists(path))
                return File.ReadAllText(path).Trim();
        }

        return string.Empty;
    }
}