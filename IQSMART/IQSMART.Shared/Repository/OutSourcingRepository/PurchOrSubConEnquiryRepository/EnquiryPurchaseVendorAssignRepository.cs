using IQSMART.Shared.Data;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchOrSubConRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.OutSourcingRepository.PurchOrSubConEnquiryRepository
{
    public class EnquiryPurchaseVendorAssignRepository : Repository<EnquiryPurchaseVendorAssign>, IEnquiryPurchaseVendorAssignRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public EnquiryPurchaseVendorAssignRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
    }
}

