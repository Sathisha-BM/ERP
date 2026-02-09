using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Maintenance.BreakdownMaintenance;
using IQSMART.Shared.Data.Maintenance.BreakdownMaintenance;
using IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IBreakdownMaintenance;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MaintenanceRepository.BreakdownMaintenanceRepository
{
    public class BreakdownMaintenanceRepository : Repository<BreakdownMaintenance>, IBreakdownMaintenanceRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _loggingService;
        public BreakdownMaintenanceRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db, loggingService)
        {
            _db = db;
            _currentUserService = currentUserService;
            _loggingService = loggingService;
        }

    }
}
