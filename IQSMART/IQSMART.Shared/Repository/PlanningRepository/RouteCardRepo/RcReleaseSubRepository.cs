using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using IQSMART.Shared.Repository.IRepository.IPlanningRepository.IRouteCardRepo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.PlanningRepository.RouteCardRepo
{
    public class RcReleaseSubRepository : Repository<RouteCardReleaseSub>, IRcReleaseSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public RcReleaseSubRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }

}
