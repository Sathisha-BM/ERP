using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.LabourGRN;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ILabourGRN_Repository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.LabourGRN_Repository
{
    public class LabourGRNSubRepository: Repository<LabourGRNSub>, ILabourGRNSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public LabourGRNSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
    }
}
