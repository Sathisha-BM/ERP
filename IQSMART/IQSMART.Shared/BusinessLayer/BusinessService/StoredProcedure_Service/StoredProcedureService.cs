using DocumentFormat.OpenXml.Wordprocessing;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IStoredProcedure_Service;
using IQSMART.Shared.Data;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.StoredProcedure_Service
{
    public class StoredProcedureService : IStoredProcedureService
    {
        private readonly ApplicationDbContext _db;
        private readonly string _reportFolder;
        private readonly ILoggingService _logs;


        public StoredProcedureService(ApplicationDbContext db, ILoggingService logs)
        {
            _db = db;
            _logs = logs;
            // Determine report folder path
            if (IsWebEnvironment() != false)
            {

                var baseDir = AppContext.BaseDirectory;
                _reportFolder = Path.GetFullPath(
                    Path.Combine(baseDir, @"..\..\..\..\..\IQSMART\IQSMART.Shared\Data\StoredProcedures")
                );
            }
            else
            {
                // Desktop / MAUI / console
                var baseDir = AppContext.BaseDirectory;
                _reportFolder = Path.GetFullPath(
                    Path.Combine(baseDir, @"..\..\..\..\..\IQSMART.Shared\Data\StoredProcedures")
                );
            }
        }
        private static bool IsWebEnvironment()
        {
            try
            {
                return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
            }
            catch
            {
                return false;
            }
        }


        public async Task SyncProceduresAsync()
        {
            try
            {
                if (!Directory.Exists(_reportFolder))
                    throw new Exception("StoredProcedures folder not found!");

                var sqlFiles = Directory.GetFiles(_reportFolder, "*.sql");

                var dbProcedures = await _db.Database
                    .SqlQuery<ProcedureInfo>($@"
                        SELECT 
                            p.name,
                            m.definition
                        FROM sys.procedures p
                        JOIN sys.sql_modules m 
                            ON p.object_id = m.object_id
                    ")
                    .ToListAsync();

                var fileProcedures = new List<string>();

                foreach (var file in sqlFiles)
                {
                    var sql = await File.ReadAllTextAsync(file);
                    var procName = Path.GetFileNameWithoutExtension(file);

                    fileProcedures.Add(procName);

                    var dbProc = dbProcedures
                        .FirstOrDefault(p => p.name == procName);

                    if (dbProc == null)
                    {
                        // CREATE new procedure
                        Console.WriteLine($"Creating SP: {procName}");

                        using var transaction = await _db.Database.BeginTransactionAsync();

                        await _db.Database.ExecuteSqlRawAsync(sql);

                        await transaction.CommitAsync();
                    }
                    else
                    {
                        // Compare hashes
                        var normalizedFileSql = await NormalizeSql(
                            await RemoveHeaders(sql)
                        );

                        var normalizedDbSql = await NormalizeDbDefinition(
                            dbProc.definition
                        );

                        var fileHash = await GetHash(normalizedFileSql);
                        var dbHash = await GetHash(normalizedDbSql);

                        if (fileHash != dbHash)
                        {
                            // UPDATE procedure
                            Console.WriteLine($"Updating SP: {procName}");

                            using var transaction = await _db.Database.BeginTransactionAsync();

                            await _db.Database.ExecuteSqlRawAsync(sql);

                            await transaction.CommitAsync();
                        }
                        else
                        {
                            // SKIP if no change
                            Console.WriteLine($"No change: {procName}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in SyncProceduresAsync");
            }
        }

        // ---------------------- Helper Methods ----------------------
        private async Task <string> RemoveHeaders(string sql)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sql))
                    return string.Empty;

                // Remove SET statements, GO, comments
                sql = Regex.Replace(sql, @"SET\s+ANSI_NULLS\s+ON", "", RegexOptions.IgnoreCase);
                sql = Regex.Replace(sql, @"SET\s+QUOTED_IDENTIFIER\s+ON", "", RegexOptions.IgnoreCase);
                sql = Regex.Replace(sql, @"GO", "", RegexOptions.IgnoreCase);
                sql = Regex.Replace(sql, @"--.*?$", "", RegexOptions.Multiline);
                sql = Regex.Replace(sql, @"/\*.*?\*/", "", RegexOptions.Singleline);

                return sql.Trim();
            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(ex, "Error in RemoveHeaders");
                return null;
            }
           
        }

        private async Task  <string> NormalizeSql(string sql)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sql))
                    return string.Empty;

                sql = Regex.Replace(sql, @"\s+", " ");
                return sql.Trim().ToLower();

            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "Error in NormalizeSql");
                return null;
            }
          
        }

        private async Task <string> NormalizeDbDefinition(string dbDef)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dbDef))
                    return string.Empty;

                dbDef =await RemoveHeaders(dbDef);
                dbDef = Regex.Replace(dbDef, @"\bcreate\s+procedure\b", "create or alter procedure", RegexOptions.IgnoreCase);
                return  await NormalizeSql(dbDef);

            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(ex, "Error in NormalizeDbDefinition");
                return null;
            }
           
        }

        private async Task <string> GetHash(string input)
        {
            try
            {
                using var sha = SHA256.Create();
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return Convert.ToBase64String(bytes);
            }
            catch (Exception ex )
            {
                await _logs.LogDeveloperError(ex, "Error in GetHash");
                return null;
            }
            
        }

        private class ProcedureInfo
        {
            public string name { get; set; }
            public string definition { get; set; }
        }

    }
}
