using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Maintenance.Maintenance_Process;
using IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IMaintenanceProcess;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MaintenanceRepository.MaintenanceProcessRepository
{
    public class MaintenanceProcessRepository : Repository<MaintenanceProcess>, IMaintenanceProcessRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _loggingService;

        public MaintenanceProcessRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db, loggingService)
        {
            _db = db;
            _currentUserService = currentUserService;
            _loggingService = loggingService;
        }

    }
}
