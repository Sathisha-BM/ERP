using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Services.Database_Backup
{
    public interface IDatabaseBackupService
    {
        Task<DatabaseBackupResult> BackupAsync(CancellationToken cancellationToken = default);
    }
}
