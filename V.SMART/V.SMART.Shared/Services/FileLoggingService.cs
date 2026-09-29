namespace V.SMART.Shared.Services
{
    public class FileLoggingService : ILoggingService
    {
        private readonly string _basePath;

        public FileLoggingService()
        {
            try
            {
                #if ANDROID || IOS || MACCATALYST
                            // Mobile / Mac: use application data directory
                            _basePath = Path.Combine(
                                FileSystem.AppDataDirectory,
                                "App_Data");
                #else
                                // Windows Desktop + Blazor Server
                                // First try beside the application
                                _basePath = Path.Combine(
                                    AppContext.BaseDirectory,
                                    "App_Data");
                #endif

                Directory.CreateDirectory(_basePath);
            }
            catch
            {
                // Final fallback if application directory is not writable
                _basePath = Path.Combine(
                    Path.GetTempPath(),
                    "VSMART",
                    "App_Data");

                try
                {
                    Directory.CreateDirectory(_basePath);
                }
                catch
                {
                    // Do not allow logging to crash application startup
                }
            }
        }


        // =========================================================
        // USER ACTION LOG
        // =========================================================

        public async Task LogUserAction(
            string UserName,
            string Machine,
            string IP_Address,
            string screen,
            string action,
            string additionalInfo = null)
        {
            try
            {
                string logFolder = Path.Combine(
                    _basePath,
                    "Logs",
                    "UserLogs");

                Directory.CreateDirectory(logFolder);

                string safeUserName = MakeSafeFileName(UserName);

                string logFile = Path.Combine(
                    logFolder,
                    $"{DateTime.Today:yyyy-MM-dd}_User_{safeUserName}.txt");

                string logEntry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                    $"| UserName:{UserName} " +
                    $"| Machine:{Machine} " +
                    $"| IP_Address:{IP_Address} " +
                    $"| Screen:{screen} " +
                    $"| Action:{action} " +
                    $"| Info:{additionalInfo}";

                await File.AppendAllTextAsync(
                    logFile,
                    logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                await LogInternalFailure(
                    "LogUserAction",
                    ex);
            }
        }


        // =========================================================
        // DEVELOPER INFO LOG
        // =========================================================

        public async Task LogDeveloperInfo(
            string message,
            string source = null)
        {
            try
            {
                await WriteDeveloperLog(
                    "INFO",
                    message,
                    source);
            }
            catch (Exception ex)
            {
                await LogInternalFailure(
                    "LogDeveloperInfo",
                    ex);
            }
        }


        // =========================================================
        // DEVELOPER ERROR LOG
        // =========================================================

        public async Task LogDeveloperError(
            Exception ex,
            string source = null)
        {
            try
            {
                string message =
                    $"EXCEPTION: {ex.Message}" +
                    $"{Environment.NewLine}" +
                    $"STACKTRACE: {ex.StackTrace}";

                await WriteDeveloperLog(
                    "ERROR",
                    message,
                    source);
            }
            catch (Exception innerEx)
            {
                await LogInternalFailure(
                    "LogDeveloperError",
                    innerEx);
            }
        }


        // =========================================================
        // WRITE DEVELOPER LOG
        // =========================================================

        private async Task WriteDeveloperLog(
            string level,
            string message,
            string source)
        {
            try
            {
                string logFolder = Path.Combine(
                    _basePath,
                    "Logs",
                    "DeveloperLogs");

                Directory.CreateDirectory(logFolder);

                string logFile = Path.Combine(
                    logFolder,
                    $"{DateTime.Today:yyyy-MM-dd}_ErrorLog.txt");

                string logEntry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                    $"| Level:{level} " +
                    $"| Source:{source} " +
                    $"| Message:{message}";

                await File.AppendAllTextAsync(
                    logFile,
                    logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                await LogInternalFailure(
                    "WriteDeveloperLog",
                    ex);
            }
        }


        // =========================================================
        // INTERNAL LOGGING FAILURE
        // =========================================================

        private async Task LogInternalFailure(
            string method,
            Exception ex)
        {
            try
            {
                string tempFolder = Path.Combine(
                    Path.GetTempPath(),
                    "VSMART");

                Directory.CreateDirectory(tempFolder);

                string tempFile = Path.Combine(
                    tempFolder,
                    "LoggingFailure.txt");

                string entry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                    $"| METHOD:{method} " +
                    $"| ERROR:{ex.Message}" +
                    $" | STACKTRACE:{ex.StackTrace}";

                await File.AppendAllTextAsync(
                    tempFile,
                    entry + Environment.NewLine);
            }
            catch
            {
                // Never throw from logging
            }
        }


        // =========================================================
        // SAFE FILE NAME
        // =========================================================

        private static string MakeSafeFileName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "UnknownUser";

            foreach (char invalidChar in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(
                    invalidChar.ToString(),
                    "_");
            }

            return value;
        }
    }

}
