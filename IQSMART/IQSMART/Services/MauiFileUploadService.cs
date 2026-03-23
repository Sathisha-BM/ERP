using IQSMART.Shared.Services;
using IQSMART.Shared.Services.Extensions;
using IQSMART.Shared.Services.MultiCompanyService;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace IQSMART.Services
{
    public class MauiFileUploadService : IFileUploadService
    {
        private readonly IJSRuntime _jsRuntime;
        private readonly ILoggingService _loggingService;
        private readonly ITenantProvider _tenantProvider;

        public MauiFileUploadService(IJSRuntime jsRuntime, ILoggingService loggingService, ITenantProvider tenantProvider)
        {
            _jsRuntime = jsRuntime;
            _loggingService = loggingService;
            _tenantProvider = tenantProvider;
        }

        // For image (logo) upload
        public async Task<string> SaveFileAsync(string fileName, Stream fileStream)
        {
            try
            {
                var logoPath = _tenantProvider.GetTenantLogoPath();

                if (string.IsNullOrEmpty(logoPath))
                {
                    await _jsRuntime.ToastrError("Logo path not configured.");
                    return string.Empty;
                }

                if (!Directory.Exists(logoPath))
                    Directory.CreateDirectory(logoPath);

                var uniqueName = Guid.NewGuid() + Path.GetExtension(fileName);
                var filePath = Path.Combine(logoPath, uniqueName);

                using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(fs);

                var ext = Path.GetExtension(filePath).TrimStart('.').ToLower();
                var bytes = await File.ReadAllBytesAsync(filePath);

                // Return base64 string with full path (used for image preview)
                return $"data:image/{ext};base64,{Convert.ToBase64String(bytes)}|{filePath}";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.SaveFileAsync");
                await _jsRuntime.ToastrError("Error while saving the image file.");
                return string.Empty;
            }
        }

        // For general file uploads (correspondence, attachments)
        public async Task<string> SaveCorresFileAsync(IBrowserFile file, string refType, string docType)
        {
            try
            {
                var basePath = _tenantProvider.GetTenantCorrespondenceUploadPath(); // e.g., C:\TenantData\Uploads
                if (string.IsNullOrWhiteSpace(basePath))
                {
                    await _jsRuntime.ToastrError("Storage path not configured.");
                    return string.Empty;
                }

                refType = string.IsNullOrWhiteSpace(refType) ? "ManualUpload" : refType.Trim();
                var safeRefType = refType.Replace(" ", "").ToLower();

                string subfolder = docType?.Trim().ToLower() switch
                {
                    "drawing" => "drawings",
                    _ => "correspondences" // includes null, empty, and "correspondence"
                };

                // Final save path: basePath\subfolder\refType\
                var savePath = Path.Combine(basePath, subfolder, safeRefType);

                if (!Directory.Exists(savePath))
                    Directory.CreateDirectory(savePath);

                var fileName = $"{Guid.NewGuid()}_{file.Name}";
                var fullPath = Path.Combine(savePath, fileName);

                await using var stream = File.Create(fullPath);
                await file.OpenReadStream(maxAllowedSize: 20 * 1024 * 1024).CopyToAsync(stream); // 20 MB max

                // If you want to return the relative path to store in DB, do that here
                return new Uri(fullPath).AbsoluteUri; // Or return relative if needed
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.SaveFileAsync");
                await _jsRuntime.ToastrError("File upload failed.");
                return string.Empty;
            }
        }


        public async Task<(string RelativePath, string FullPath)> SaveCorresFileAsync(string filePath, string refType, string docType)
        {
            try
            {
                // 1️⃣ Validate source file
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                    return (string.Empty, string.Empty);

                // 2️⃣ Get tenant-specific base folder
                var basePath = _tenantProvider.GetTenantCorrespondenceUploadPath(); // e.g., C:\TenantData\Uploads
                if (string.IsNullOrWhiteSpace(basePath))
                    return (string.Empty, string.Empty);

                // 3️⃣ Prepare safe folder names
                refType = string.IsNullOrWhiteSpace(refType) ? "ManualUpload" : refType.Trim();
                var safeRefType = string.Concat(refType.Where(c => !Path.GetInvalidFileNameChars().Contains(c))).ToLower();

                string subfolder = docType?.Trim().ToLower() switch
                {
                    "drawing" => "drawings",
                    _ => "correspondences"
                };

                var savePath = Path.Combine(basePath, subfolder, safeRefType);

                // 4️⃣ Ensure destination folder exists
                if (!Directory.Exists(savePath))
                    Directory.CreateDirectory(savePath);

                // 5️⃣ Generate unique filename
                var originalFileName = Path.GetFileName(filePath);
                var fileName = $"{Guid.NewGuid()}_{originalFileName}";
                var fullPath = Path.Combine(savePath, fileName);

                // 6️⃣ Validate file size
                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 20 * 1024 * 1024)
                    return (string.Empty, string.Empty);

                // 7️⃣ Validate allowed extensions
                var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".pdf" };
                if (!allowedExtensions.Contains(Path.GetExtension(filePath).ToLower()))
                    return (string.Empty, string.Empty);

                // 8️⃣ Copy file to tenant folder
                await using var sourceStream = File.OpenRead(filePath);
                await using var destinationStream = File.Create(fullPath);
                await sourceStream.CopyToAsync(destinationStream);

                // 9️⃣ Return relative path (for DB) and full path (for reading into byte[])
                var relativePath = "/" + Path.Combine(subfolder, safeRefType, fileName).Replace("\\", "/");
                return (relativePath, fullPath);
            }
            catch (Exception ex)
            {
                // Log error in MAUI
                Console.WriteLine($"File upload failed: {ex.Message}");
                return (string.Empty, string.Empty);
            }
        }


        public async Task DeleteFileAsync(string filePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePath))
                {
                    var localPath = new Uri(filePath).LocalPath;
                    if (File.Exists(localPath))
                        File.Delete(localPath);
                }
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.DeleteFileAsync");
            }
        }
    }
}
