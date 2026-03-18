using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.Credit_Note;
using IQSMART.Shared.Data.SalesAndLabour.SalesInvoice;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ICreditNote_Repository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgInvoice;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.CreditNote_Repository
{
    public class CreditNoteSubRepository : Repository<CreditNoteSub>, ICreditNoteSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public CreditNoteSubRepository(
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
