using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Planning.AssyJobOrder;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Repository.IRepository.IPlanningRepository.IJobOrderRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionIssueWOAssyRepo;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProductionIssueWOAssyRepo
{
    public class ProductionIssueAssyRepository : Repository<ProductionIssueAssy>, IProductionIssueAssyRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionIssueAssyRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }

        public async Task<string> GetLastIssueNoAsync(string suffix)
        {
            var lastNumberStr = await _db.ProductionIssueAssy
                .FromSqlRaw(@"
            SELECT TOP 1 * 
            FROM ProductionIssueAssy WITH (UPDLOCK, ROWLOCK)
            WHERE Suffix = {0}
            ORDER BY TRY_CAST(IssueNo AS INT) DESC", suffix)
                .Select(q => q.IssueNo)
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrWhiteSpace(lastNumberStr) &&
                int.TryParse(lastNumberStr, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }

            return nextNumber.ToString();
        }

    }
}