using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesPoRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.SalesPoRepository
{
    public class AssyPOCompTrackerRepository : Repository<AssemblyPoComponentTracker>, IAssyPOCompTrackerRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public AssyPOCompTrackerRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }





    }
}
