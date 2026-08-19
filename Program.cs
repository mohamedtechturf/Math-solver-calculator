using System;
using System.Windows.Forms;

namespace Math_Solver
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Route any exception that would otherwise crash the app to a
            // friendly dialog instead of a raw .NET error page.
            Application.ThreadException += (s, e) => ShowFatalError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowFatalError(e.ExceptionObject as Exception);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.Run(new Form1());
        }

        private static void ShowFatalError(Exception ex)
        {
            string message = ex != null ? ex.Message : "An unknown error occurred.";
            MessageBox.Show(
                "Math Solver hit an unexpected error and needs to recover:\n\n" + message,
                "Math Solver",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
