using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using V.SMART.Shared.Data.SalesAndLabour.Fesibility;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesFesiblityRepoSitory;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.Repository.SalesAndLabourRepository.SalesFesibilityRepository
{
    public class FeasibilitystadyMasterRepository : Repository<FeasibilityStudyMaster>,IFeasibilitystadyMasterRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public FeasibilitystadyMasterRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
    }
}
