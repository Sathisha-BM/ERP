using IQSMART.Shared.Services;
using IQSMART.Shared.Services.Extensions;
using IQSMART.Shared.Services.MultiCompanyService;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace IQSMART.Web.Services
{
    public class WebFileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILoggingService _loggingService;
        private readonly IJSRuntime _jsRuntime;
        private readonly ITenantProvider _tenantProvider;

        public WebFileUploadService(
            IWebHostEnvironment env,
            ILoggingService loggingService,
            IJSRuntime jsRuntime,
           ITenantProvider tenantProvider)
        {
            _env = env;
            _loggingService = loggingService;
            _jsRuntime = jsRuntime;
            _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
        }

        /// <summary>
        /// Save a file using a stream (generic uploads).
        /// </summary>
        public async Task<string> SaveFileAsync(string fileName, Stream fileStream)
        {
            try
            {
                var rootPath = _env.WebRootPath ?? "wwwroot";
                var uploadsFolder = Path.Combine(rootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueName = Guid.NewGuid() + Path.GetExtension(fileName);
                var filePath = Path.Combine(uploadsFolder, uniqueName);

                await using var fs = new FileStream(filePath, FileMode.Create);
                await fileStream.CopyToAsync(fs);

                var webPath = $"/uploads/{uniqueName}";
                return $"{webPath}|{filePath}";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "WebFileUploadService.SaveFileAsync(Stream)");
                throw;
            }
        }

        /// <summary>
        /// Save a browser file under /uploads/Correspondences/{refType}/
        /// </summary>
        public async Task<string> SaveCorresFileAsync(IBrowserFile file, string refType, string docType)
        {
            try
            {
                var tenant = _tenantProvider.GetCurrentTenant();
                string companyName = tenant.Hostname;
                // Use default values if null or empty

                companyName = string.IsNullOrWhiteSpace(companyName) ? "DefaultCompany" : companyName.Trim();
                refType = string.IsNullOrWhiteSpace(refType) ? "ManualUpload" : refType.Trim();

                var safeCompany = string.Concat(companyName.Where(c => !Path.GetInvalidFileNameChars().Contains(c))).ToLower();
                var safeRefType = string.Concat(refType.Where(c => !Path.GetInvalidFileNameChars().Contains(c))).ToLower();

                var rootPath = _env.WebRootPath ?? "wwwroot";
                var fileName = $"{Guid.NewGuid()}_{file.Name}";

                string baseFolder = docType?.Trim().ToLower() switch
                {
                    "drawing" => "uploads/drawings",
                    _ => "uploads/correspondences"
                };

                var relativePath = Path.Combine(baseFolder, safeCompany, safeRefType, fileName);
                var fullPath = Path.Combine(rootPath, relativePath);

                var directory = Path.GetDirectoryName(fullPath);
                if (!Directory.Exists(directory!))
                    Directory.CreateDirectory(directory!);

                // Use OpenReadStream and FileStream properly for binary content
                await using var fileStream = File.Create(fullPath);
                await using var inputStream = file.OpenReadStream(20 * 1024 * 1024); // 20 MB max
                await inputStream.CopyToAsync(fileStream);

                return "/" + relativePath.Replace("\\", "/");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "WebFileUploadService.SaveFileAsync(BrowserFile)");
                await _jsRuntime.ToastrError("File upload failed.");
                return string.Empty;
            }
        }

        public async Task<(string RelativePath, string FullPath)> SaveCorresFileAsync(string filePath, string refType, string docType)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                    return (string.Empty, string.Empty);

                var tenant = _tenantProvider.GetCurrentTenant();
                string companyName = tenant.Hostname;

                companyName = string.IsNullOrWhiteSpace(companyName) ? "DefaultCompany" : companyName.Trim();
                refType = string.IsNullOrWhiteSpace(refType) ? "ManualUpload" : refType.Trim();

                var safeCompany = string.Concat(companyName.Where(c => !Path.GetInvalidFileNameChars().Contains(c))).ToLower();
                var safeRefType = string.Concat(refType.Where(c => !Path.GetInvalidFileNameChars().Contains(c))).ToLower();

                var rootPath = _env.WebRootPath ?? "wwwroot";

                var originalFileName = Path.GetFileName(filePath);
                var fileName = $"{Guid.NewGuid()}_{originalFileName}";

                string baseFolder = docType?.Trim().ToLower() switch
                {
                    "drawing" => "uploads/drawings",
                    _ => "uploads/correspondences"
                };

                var relativePath = Path.Combine(baseFolder, safeCompany, safeRefType, fileName);
                var fullPath = Path.Combine(rootPath, relativePath);

                var directory = Path.GetDirectoryName(fullPath);
                if (!Directory.Exists(directory!))
                    Directory.CreateDirectory(directory!);

                await using var sourceStream = File.OpenRead(filePath);
                await using var destinationStream = File.Create(fullPath);
                await sourceStream.CopyToAsync(destinationStream);

                return ("/" + relativePath.Replace("\\", "/"), fullPath);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "WebFileUploadService.SaveFileAsync(FilePath)");
                await _jsRuntime.ToastrError("File upload failed.");
                return (string.Empty, string.Empty);
            }
        }

        /// <summary>
        /// Delete file from web path or absolute path.
        /// </summary>
        public Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
                return Task.CompletedTask;

            try
            {
                string path;

                if (fileUrl.Contains("uploads/") && !fileUrl.Contains(":\\") && !fileUrl.Contains(":/"))
                {
                    var rootPath = _env.WebRootPath ?? "wwwroot";
                    var relativePath = fileUrl.Replace("/", Path.DirectorySeparatorChar.ToString()).TrimStart(Path.DirectorySeparatorChar);
                    path = Path.Combine(rootPath, relativePath);
                }
                else
                {
                    path = fileUrl;
                }

                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception ex)
            {
                _loggingService.LogDeveloperError(ex, "WebFileUploadService.DeleteFileAsync").ConfigureAwait(false);
                Console.Error.WriteLine($"Error deleting file: {ex.Message}");
            }

            return Task.CompletedTask;
        }


    }
}
