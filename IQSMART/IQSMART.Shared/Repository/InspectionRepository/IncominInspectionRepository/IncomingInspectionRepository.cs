using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Inspection.IncomingInspection;
using IQSMART.Shared.Repository.IRepository.IInspectionRepository.IIncomingInspectionRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.InspectionRepository.IncominInspectionRepository
{
    public class IncomingInspectionRepository:Repository<IncomingInspection>,IIncomingInspectionRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _loggingService;
        public IncomingInspectionRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
                : base(db, loggingService)
        {
            _db = db;
            _currentUserService = currentUserService;
            _loggingService = loggingService;
        }
    }
}
