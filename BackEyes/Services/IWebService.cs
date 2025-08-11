namespace BackEyes.Services
{
    public interface IWebService
    {
        Task<string> ExtractTextFromSourceAsync(string source);
    }
}
