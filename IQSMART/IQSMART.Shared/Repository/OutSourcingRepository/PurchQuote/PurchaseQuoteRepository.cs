using IQSMART.Shared.Data;
using IQSMART.Shared.Data.PurchaseAndSubcontract.Purchase_Quote;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository.IPurchaseAndSubConRepository.IPurchQuote;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgQuotation;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.PurchaseAndSubConRepository.PurchaseQuotation
{
    public class PurchaseQuoteRepository : Repository<PurchaseQuote>, IPurchaseQuoteRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public PurchaseQuoteRepository(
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
