using System;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Forms;

namespace RecruitmentManagementSystem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (sender, args) =>
            {
                MessageBox.Show(
                    "An unexpected application error occurred:\n\n" + args.Exception.Message,
                    "Recruitment Management System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            try
            {
                DbConnectionFactory.EnsureDatabaseInitialized();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "MySQL database initialization notice:\n" + ex.Message +
                    "\n\nEnsure MySQL Server (localhost:3306) is running and verify credentials in App.config.",
                    "MySQL Connection Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.AuthenticatedUser != null)
                {
                    Application.Run(new MainForm(loginForm.AuthenticatedUser));
                }
            }
        }
    }
}
