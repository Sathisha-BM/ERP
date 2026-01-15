using IQSMART.Shared.Data;
using IQSMART.Shared.Data.OutSourcing.PurchaseGRN;
using IQSMART.Shared.Data.SalesAndLabour.SalesDC;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseGRN_Repository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesDCRepoditory;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.OutSourcingRepository.PurchaseGRN_Repository
{
    public class PurchaseGRNSubRepository : Repository<PurchaseGRNSub>, IPurchaseGRNSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public PurchaseGRNSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }


        public async Task<List<PurchaseGRNSub>> GetPurchaseGrnSubDataByDcId(int GRNId)
        {
            return await _db.PurchaseGRNSub
                .Where(s => s.GRNId == GRNId)
                .ToListAsync();
        }
    }
}
