using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data;
using V.SMART.Shared.Data.FishModel.RawFishInspection;
using V.SMART.Shared.Repository.IRepository.IFishRepository.IRawFishInspectionRepository;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.Repository.FishRepository.RawFishInspectionRepository
{
    public class RawFishInspectionRepository : Repository<RawFishInspection>,IRawFishInspectionRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public RawFishInspectionRepository(ApplicationDbContext db,ILoggingService loggingService,CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<string> GetLastInspectionNoAsync(string suffix)
        {
            var lastNumberStr = await _db.RawFishInspections
                .FromSqlRaw(@"
                SELECT TOP 1 * 
                FROM Rawfishinspections WITH (UPDLOCK, ROWLOCK) 
                WHERE suffix = {0} 
                ORDER BY TRY_CAST(InspectionNo AS INT) DESC", suffix)
                .Select(d => d.InspectionNo)
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            // Ensure null safety before parsing
            if (!string.IsNullOrWhiteSpace(lastNumberStr) && int.TryParse(lastNumberStr, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }

            return nextNumber.ToString();
            return null;
        }
    }
}
