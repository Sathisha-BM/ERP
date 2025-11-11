using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionReturnAssyRepo;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProductionReturnAssyRepo
{
    public class ProductionReturnAssyRepository : Repository<ProductionReturnAssy>, IProductionReturnAssyRepository
    {

        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionReturnAssyRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }

        public async Task<string> GetLastReturnNoAsync(string suffix)
        {
            var lastNumberStr = await _db.ProductionReturnAssy
                .FromSqlRaw(@"
            SELECT TOP 1 * 
            FROM ProductionReturnAssy WITH (UPDLOCK, ROWLOCK)
            WHERE Suffix = {0}
            ORDER BY TRY_CAST(ReturnNo AS INT) DESC", suffix)
                .Select(q => q.ReturnNo)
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
