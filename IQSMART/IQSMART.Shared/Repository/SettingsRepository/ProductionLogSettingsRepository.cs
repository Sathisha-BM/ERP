using IQSMART.Shared.Data;
using IQSMART.Shared.Data.GeneralSettingsMaster;
using IQSMART.Shared.Repository.IRepository.ISettingsRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SettingsRepository
{
    public class ProductionLogSettingsRepository : Repository<ProductionLogSetting>, IProductionLogSettingRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ProductionLogSettingsRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

    }
}
