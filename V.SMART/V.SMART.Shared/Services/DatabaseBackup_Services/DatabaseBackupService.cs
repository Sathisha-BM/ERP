using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;

namespace V.SMART.Shared.Services.Database_Backup
{
    public sealed class DatabaseBackupService : IDatabaseBackupService
    {
        private readonly string _connectionString;
        private readonly IOptions<DatabaseBackupOptions> _options;
        // private readonly ApplicationDbContext _context;
        private readonly IServiceScopeFactory _scopeFactory;
        public DatabaseBackupService(IConfiguration configuration,IOptions<DatabaseBackupOptions> options, IServiceScopeFactory scopeFactory)
        {

            _scopeFactory = scopeFactory;
            //_connectionString =_context.Database.GetConnectionString() ?? throw new InvalidOperationException("DefaultConnection is not configured.");
            _options = options;
        }

        public async Task<DatabaseBackupResult> BackupAsync(CancellationToken cancellationToken = default)
        {
            var completedAt = DateTime.Now;

            try
            {
                if (!_options.Value.Enabled)
                {
                    return new DatabaseBackupResult
                    {
                        Success = true,
                        Message = "Database backup is disabled.",
                        CompletedAt = completedAt
                    };
                }
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var connectionString =context.Database.GetConnectionString();

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        "Database connection string is missing.");
                }

                var connectionStringBuilder = new SqlConnectionStringBuilder(connectionString);

                var databaseName =connectionStringBuilder.InitialCatalog;

                if (string.IsNullOrWhiteSpace(databaseName))
                {
                    throw new InvalidOperationException("Database name is missing from the connection string.");
                }

                var backupFolder = GetBackupFolder();

                Directory.CreateDirectory(backupFolder);

                var safeDatabaseName =MakeSafeFileName(databaseName);

                var fileName =$"{safeDatabaseName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";

                var backupFile = Path.Combine(backupFolder,fileName);

                await BackupDatabaseAsync(databaseName,backupFile,cancellationToken, connectionString);

                if (_options.Value.DeleteOldBackups)
                {
                    CleanupOldBackups(backupFolder,safeDatabaseName,5);
                }

                return new DatabaseBackupResult
                {
                    Success = true,
                    Message = $"Database backup completed successfully.",
                    BackupFile = backupFile,
                    CompletedAt = DateTime.Now
                };
            }
            catch (OperationCanceledException)
            {
                return new DatabaseBackupResult
                {
                    Success = false,
                    Message = "Database backup was cancelled.",
                    CompletedAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                return new DatabaseBackupResult
                {
                    Success = false,
                    Message =
                        $"Database backup failed: {ex.Message}",
                    CompletedAt = DateTime.Now
                };
            }
        }

        private async Task BackupDatabaseAsync(string databaseName,string backupFile, CancellationToken cancellationToken,string connectionString)
        {
            try
            {
                await using var connection =new SqlConnection(connectionString);

                await connection.OpenAsync(cancellationToken);

                var commandText = $""" BACKUP DATABASE [{databaseName}] TO DISK = @BackupFile WITH INIT,FORMAT, CHECKSUM, STATS = 10; """;

                await using var command = new SqlCommand(commandText, connection);

                command.CommandTimeout = 0;

                command.Parameters.Add( new SqlParameter("@BackupFile", System.Data.SqlDbType.NVarChar, 4000)
                {
                    Value = backupFile
                });

                await command.ExecuteNonQueryAsync(cancellationToken);

            }
            catch (Exception ex) 
            {

                throw;
            }
        }

        private string GetBackupFolder()
        {
            if (!string.IsNullOrWhiteSpace(_options.Value.BackupFolder))
            {
                return Environment.ExpandEnvironmentVariables(_options.Value.BackupFolder);
            }

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),"VSMART","DatabaseBackups");
        }

        private static string MakeSafeFileName(
            string value)
        {
            foreach (var invalidChar in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalidChar,'_');
            }

            return value;
        }

        private static void CleanupOldBackups(string backupFolder,string databaseName, int keepLastBackups)
        {
            if (keepLastBackups <= 0)
                return;

            var files = Directory.EnumerateFiles(backupFolder, $"{databaseName}_*.bak", SearchOption.TopDirectoryOnly)
                .Select(x => new FileInfo(x))
                .OrderByDescending(x => x.CreationTimeUtc)
                .ToList();

            foreach (var file in files.Skip(keepLastBackups))
            {
                try
                {
                    file.Delete();
                }
                catch
                {
                    // Do not make a successful backup fail
                    // because an old backup could not be deleted.
                }
            }
        }
    }
}
