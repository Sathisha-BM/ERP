using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Maintanence;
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


        public async Task<List<BreakdownMaintenance>> GetAllBreakdownMaintenance()
        {
            try
            {
                return await _db.BreakdownMaintenance
                     .Include(b => b.Machine)
                     .ToListAsync();

            }
            catch (Exception ex)
            {
                _loggingService.LogDeveloperError(ex, "Error retrieving breakdown maintenance records");
                return new List<BreakdownMaintenance>();
            }
        }


        public async Task<bool> ExistsByMachineAndDateAsync(int machineId, DateTime breakdownDate, int? excludeId = null)
        {
            return await _db.BreakdownMaintenance
                .AnyAsync(b => b.MachineId == machineId
                               && b.BreakdownDate.Date == breakdownDate.Date
                               && (excludeId == null || b.BreakdownId != excludeId));
        }

    }
}
