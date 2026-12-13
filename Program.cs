using ClinicManagementSystem.Forms;

namespace ClinicManagementSystem
{
    internal static class Program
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
            try
            {
                using var login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                Application.Run(new MainForm());
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException)
            {
                MessageBox.Show($"The clinic data files could not be opened: {exception.Message}", "Data error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}