using HotelsSystem;
using HotelsSystems.Auth;
using QuestPDF.Infrastructure;
using Service_Layer.Dtos.Auth;

namespace HotelsSystems
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            ApplicationConfiguration.Initialize();
                Application.Run(new frmLogin());
        }
    }
}