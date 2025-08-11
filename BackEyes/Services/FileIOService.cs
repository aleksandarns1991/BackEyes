using System.Diagnostics;

namespace BackEyes.Services
{
    public class FileIOService : IFileIOService
    {
        public bool WriteToFile(string path, string content)
        {
            try
            {
                using var writer = new StreamWriter(path,false);
                writer.Write(content);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Writing file error: {ex.Message}");
                return false;
            }
        }

        public void DeleteFile(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Delete file error: {ex.Message}");
            }
        }
    }
}
