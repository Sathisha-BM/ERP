using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.Export;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IExportInvoiceRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.ExportInvoiceRepository
{
    public class ExpInvSubRepository : Repository<ExpInvSub>, IExpInvSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public ExpInvSubRepository(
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
