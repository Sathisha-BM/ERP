using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.Labour_SCN;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ILabourSCN_Repository;
using IQSMART.Shared.Services;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.LabourSCN_Repository
{
    internal class LabourSCNSubRepository: Repository<LabourSCNSub>, ILabourSCNSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public LabourSCNSubRepository(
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
