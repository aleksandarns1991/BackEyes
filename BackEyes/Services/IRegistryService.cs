namespace BackEyes.Services
{
    public interface IRegistryService
    {
        void WriteToRegistry(string path); 
        void DeleteRegistry(string path);
    }
}
