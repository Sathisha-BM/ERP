using IQSMART.Shared.Data;
using IQSMART.Shared.Data.OutSourcing.Purchase_Invoice;
using IQSMART.Shared.Data.OutSourcing.PurchaseGRN;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseGRN_Repository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseInvoice_Repository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.OutSourcingRepository.PurchaseInvoice_Repository
{
    public class PurchaseInvoiceSubRepository: Repository<PurchaseInvoiceSub>,IPurchaseInvoiceSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public PurchaseInvoiceSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }


        public async Task<List<PurchaseInvoiceSub>> GetPurchaseINVSubDataByInvId(int InvId)
        {
            return await _db.PurchaseInvoiceSub
                .Where(s => s.InvId == InvId)
                .ToListAsync();
        }
    }
}
