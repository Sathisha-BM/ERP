using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Production.ProductionSCNAssembly;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionSCNAssyRepo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProductionSCNAssyRepo
{
    public class ProductionSCNAssySubRepository : Repository<ProductionSCNAssySub>, IProductionSCNAssySubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionSCNAssySubRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }
}
