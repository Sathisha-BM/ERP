using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Maintanence;
using IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.ICalibrationHistoryAndMaintenance;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MaintenanceRepository.CalibrationHistoryAndMaintenanceRepository
{
    public class CalibrationHistoryRepository : Repository<CalibrationHistory>, ICalibrationHistoryRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _loggingService;
        public CalibrationHistoryRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db, loggingService)
        {
            _db = db;
            _currentUserService = currentUserService;
            _loggingService = loggingService;
        }
        public async Task<List<CalibrationHistory>> GetAllCalibrationHistories()
        {
            try
            {
                return await _db.CalibrationHistory.Include(c => c.Instrument).ToListAsync();
            }
            catch (Exception ex)
            {
                _loggingService.LogDeveloperError(ex, "Error retrieving calibration history records");
                return new List<CalibrationHistory>();
            }
        }
    }
}
