using Microsoft.AspNetCore.Components.Forms;

namespace IQSMART.Shared.Services
{
    public interface IFileUploadService
    {
        Task<string> SaveFileAsync(string fileName, Stream fileStream);
        Task DeleteFileAsync(string fileUrl);
        Task<string> SaveCorresFileAsync(IBrowserFile file, string refType, string docType);

        Task<(string RelativePath, string FullPath)> SaveCorresFileAsync(string filePath, string refType, string docType);
    }
}
