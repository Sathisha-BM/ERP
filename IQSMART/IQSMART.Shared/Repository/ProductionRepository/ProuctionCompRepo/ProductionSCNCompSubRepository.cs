using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Production.ProductionComponent;
using IQSMART.Shared.Data.Production.ProductionSCNAssembly;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionCompRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionSCNAssyRepo;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProuctionCompRepo
{
    public class ProductionSCNCompSubRepository : Repository<ProductionSCNCompSub>, IProductionSCNCompSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionSCNCompSubRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }
}
