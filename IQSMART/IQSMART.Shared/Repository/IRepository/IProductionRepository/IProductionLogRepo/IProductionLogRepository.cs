using IQSMART.Shared.Data.Production.DailyProductionLog;
using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionLogRepo
{
    public interface IProductionLogRepository : IRepository<ProductionLog>
    {
        Task<string> GetLastLogNoAsync(string suffix);
    }
}
