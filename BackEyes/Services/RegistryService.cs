using Microsoft.Win32;
using System.Diagnostics;

namespace BackEyes.Services
{
    public class RegistryService : IRegistryService
    {
        private readonly string subKey; 

        public RegistryService()
        {
            subKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        }

        public void WriteToRegistry(string path)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(subKey, true);
                key?.SetValue(Path.GetFileNameWithoutExtension(path), path);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Registry write error: {ex.Message}");
            }
        }

        public void DeleteRegistry(string path)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(subKey, true);
                key?.DeleteValue(Path.GetFileNameWithoutExtension(path));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Registry delete error: {ex.Message}");
            }
        }
    }
}
