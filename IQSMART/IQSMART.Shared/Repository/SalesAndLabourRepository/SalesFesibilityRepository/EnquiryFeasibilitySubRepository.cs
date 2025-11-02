using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.Fesibility;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesFesiblityRepoSitory;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.SalesFesibilityRepository
{
    public class EnquiryFeasibilitySubRepository : Repository<EnquiryFeasibilitySub>, IEnquiryFeasibilitySubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public EnquiryFeasibilitySubRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
    }
}
