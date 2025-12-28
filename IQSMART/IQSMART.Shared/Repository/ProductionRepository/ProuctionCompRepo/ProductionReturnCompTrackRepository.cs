using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Production.ProductionComponent;
using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionCompRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionReturnAssyRepo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProuctionCompRepo
{
    public class ProductionReturnCompTrackRepository : Repository<ProductionReturnCompTrack>, IProductionReturnCompTrackRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionReturnCompTrackRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }
}
