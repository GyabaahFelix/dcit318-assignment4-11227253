using System;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ✅ Startup form
            Application.Run(new MainForm());
            Application.Run(new AddAppointmentForm());
            Application.Run(new ManageAppointmentsForm());
        }
    }
}
