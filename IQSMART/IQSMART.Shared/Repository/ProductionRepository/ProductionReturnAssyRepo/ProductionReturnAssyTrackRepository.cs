using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionReturnAssyRepo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProductionReturnAssyRepo
{
    public class ProductionReturnAssyTrackRepository : Repository<ProductionReturnAssyTrack> , IProductionReturnAssyTrackRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionReturnAssyTrackRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }
}
