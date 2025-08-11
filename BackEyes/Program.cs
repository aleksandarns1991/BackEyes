using BackEyes.Forms;
using BackEyes.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BackEyes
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

            var service = new ServiceCollection();
            service.AddSingleton<IFileIOService,FileIOService>();
            service.AddSingleton<IMailService,MailService>();
            service.AddSingleton<IRegistryService,RegistryService>();
            service.AddSingleton<IWebService, WebService>();
            service.AddSingleton<MonitoringService>();
            service.AddSingleton<AlertRunner>();
            service.AddSingleton<MainForm>();

            var provider = service.BuildServiceProvider();
            var form = provider.GetService<MainForm>(); 

            Application.Run(form!);
        }
    }
}