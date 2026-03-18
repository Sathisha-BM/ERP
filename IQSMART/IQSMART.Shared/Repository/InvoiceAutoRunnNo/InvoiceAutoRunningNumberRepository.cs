using IQSMART.Shared.Data;
using IQSMART.Shared.Data.InvoiceAutoRunning;
using IQSMART.Shared.Repository.IRepository.IinvoiceRunningNo;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.InvoiceAutoRunnNo
{
    public class InvoiceAutoRunningNumberRepository:Repository<InvoiceAutoRunningNumber>, IInvoiceAutoRunningNumberRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public InvoiceAutoRunningNumberRepository(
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
