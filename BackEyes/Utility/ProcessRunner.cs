using System.Diagnostics;

namespace BackEyes.Utility
{
    public static class ProcessRunner
    {
        public static void Start(string path)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true,
                    CreateNoWindow = true,
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Process running error: {ex.Message}"); 
            }
        }
    }
}
