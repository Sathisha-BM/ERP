using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Maintanence;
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


        public async Task<String> LatestMaintenanceDate(int MachId)
        {
            var latestDate = await _db.MaintenanceProcess
           .Where(mp => mp.MachineId == MachId)
           .MaxAsync(mp => (DateTime?)mp.MaintenanceDate);
            return latestDate.HasValue ? latestDate.Value.ToString("dd-MM-yyyy") : "Not Done yet";
        }
        public async Task<List<MaintenanceProcess>> GetAllHistory(int MachId)
        {
            return await _db.MaintenanceProcess
                   .Where(mp => mp.MachineId == MachId)
                   .OrderByDescending(mp => mp.Id)
                   .ToListAsync();
        }
        public async Task<List<MaintenanceProcess>> GetMaintenanceProcessesById(int machId, int mainId, int ScheduleId, DateTime selecteddate)
        {

            return await _db.MaintenanceProcess
                   .Where(mp => mp.MachineId == machId && mp.MaintenanceId == mainId && mp.ScheduleId == ScheduleId && mp.ModifiedDate.Value.Day == selecteddate.Day)
                   .ToListAsync();
        }
        public async Task<bool> FindStatus(int machId, int mainId, int ScheduleId, DateTime selecteddate)
        {
            var status = await _db.MaintenanceProcess
                .Where(mp => mp.MachineId == machId && mp.MaintenanceId == mainId && mp.ScheduleId == ScheduleId && mp.ModifiedDate.Value.Day == selecteddate.Day)
                .Select(mp => mp.MaintenanceStatus)
                .FirstOrDefaultAsync();
            return status ?? false;
        }
        public async Task UpdateStatus(int machId, int mainId, int ScheduleId, DateTime selecteddate)
        {
            var itemToRemove = await _db.MaintenanceProcess.FirstOrDefaultAsync(mp =>
                 mp.MachineId == machId &&
                 mp.MaintenanceId == mainId &&
                 mp.ScheduleId == ScheduleId &&
                 mp.ModifiedDate.HasValue &&
                 mp.ModifiedDate.Value.Year == selecteddate.Year &&
                 mp.ModifiedDate.Value.Month == selecteddate.Month &&
                 mp.ModifiedDate.Value.Day == selecteddate.Day
             );

            if (itemToRemove != null)
            {
                _db.MaintenanceProcess.Remove(itemToRemove);
                await _db.SaveChangesAsync();
            }

        }

        public async Task DeleteByScheduleId(int ScheduleId)
        {
            var itemsToRemove = await _db.MaintenanceProcess
                .Where(mp => mp.ScheduleId == ScheduleId)
                .ToListAsync();
            if (itemsToRemove.Any())
            {
                _db.MaintenanceProcess.RemoveRange(itemsToRemove);
                await _db.SaveChangesAsync();
            }
        }
    }
}
