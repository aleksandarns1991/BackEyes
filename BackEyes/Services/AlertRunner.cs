using BackEyes.Models;
using BackEyes.Utility;

namespace BackEyes.Services
{
    public class AlertRunner
    {
        private readonly IWebService webService;
        private readonly IFileIOService fileIOService;
        private readonly IRegistryService registryService;
        private readonly IMailService mailService;

        public AlertRunner(IWebService webService, IFileIOService fileIOService, IRegistryService registryService, IMailService mailService)
        {
            this.webService = webService;
            this.fileIOService = fileIOService;
            this.registryService = registryService;
            this.mailService = mailService;
        }

        public async Task SetupAsync(Alert alert)
        {
            if (!string.IsNullOrWhiteSpace(alert.Address))
            {
                var source = await webService.ExtractTextFromSourceAsync(alert.Address);
                alert.Description = $"{alert.Description}{Environment.NewLine}{source}";
            }

            var isWritten = fileIOService.WriteToFile(alert.LogFile!, alert.Description!);

            if (isWritten)
            {
                ProcessRunner.Start(alert.LogFile!);

                if (alert.RunOnStart)
                {
                    registryService.WriteToRegistry(alert.LogFile!);    
                }

                if (alert.Mail != null)
                {
                    await mailService.SendAsync(alert.Mail,alert.Description!);
                }

                await alert.BeepAsync();
            }
        }

        public void Terminate(Alert alert)
        {
            fileIOService.DeleteFile(alert.LogFile!);
            registryService.DeleteRegistry(alert.LogFile!);
        }
    }
}
