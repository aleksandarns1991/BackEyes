namespace BackEyes.Services
{
    public interface IFileIOService
    {
        bool WriteToFile(string path, string content);
        void DeleteFile(string path);
    }
}
