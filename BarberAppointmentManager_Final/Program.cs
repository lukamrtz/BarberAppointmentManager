
namespace BarberAppointmentManager;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        System.Windows.Forms.Application.ThreadException += (_, _) => ShowSafeError();
        AppDomain.CurrentDomain.UnhandledException += (_, _) => ShowSafeError();
        try
        {
            System.Windows.Forms.Application.Run(new DashboardForm());
        }
        catch
        {
            ShowSafeError();
        }
    }

    private static void ShowSafeError() => MessageBox.Show(
        "The application encountered an unexpected problem. Your data is stored locally; restart the app and try again.",
        "Barber Appointment Manager",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
}
