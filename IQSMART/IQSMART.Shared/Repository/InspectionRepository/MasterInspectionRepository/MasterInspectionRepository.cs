using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Inspection.MasterInspection;
using IQSMART.Shared.Repository.IRepository.IInspectionRepository.IMasterInspection;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.InspectionRepository.MasterInspectionRepository
{
    public class MasterInspectionRepository : Repository<MasterInspection>,IMasterInspectionRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _loggingService;
        public MasterInspectionRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
                : base(db, loggingService)
        {
            _db = db;
            _currentUserService = currentUserService;
            _loggingService = loggingService;
        }

    }
}
