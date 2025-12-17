using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Production.DailyProductionLog;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionLogRepo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProductionLogRepo
{
    public class ProductionLogSubRepository : Repository<ProductionLogSub>, IProductionLogSubRepository
    {

        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionLogSubRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }

    }
}
