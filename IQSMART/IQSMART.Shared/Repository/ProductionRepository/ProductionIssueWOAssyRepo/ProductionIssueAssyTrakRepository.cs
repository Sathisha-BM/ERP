using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionIssueWOAssyRepo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.ProductionRepository.ProductionIssueWOAssyRepo
{
    public class ProductionIssueAssyTrakRepository : Repository<ProductionIssueAssyTrack>, IProductionIssueAssyTrackRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public ProductionIssueAssyTrakRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }
}
