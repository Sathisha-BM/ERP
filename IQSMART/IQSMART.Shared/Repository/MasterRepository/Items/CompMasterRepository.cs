using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems;
using IQSMART.Shared.Services;

namespace IQSMART.Shared.Repository.MasterRepository.Items
{
    public class CompMasterRepository : Repository<CompMaster>, ICompMasterRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public CompMasterRepository(ApplicationDbContext db, 
            ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

    }
}
