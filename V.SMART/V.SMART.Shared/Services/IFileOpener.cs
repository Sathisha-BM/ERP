namespace V.SMART.Shared.Services
{
    public interface IFileOpener
    {
        Task<bool> OpenAsync(string path);
    }
}
