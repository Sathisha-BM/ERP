using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.ContractReview;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IContractReviewRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgQuotation;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.ContractReviewRepository
{
    public class ContractReviewRepository: Repository<ContractReview>, IContractReviewRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public ContractReviewRepository(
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
