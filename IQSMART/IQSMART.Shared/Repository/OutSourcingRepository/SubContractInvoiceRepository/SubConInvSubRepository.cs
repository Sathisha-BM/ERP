using IQSMART.Shared.Data;
using IQSMART.Shared.Data.OutSourcing.SubContractInvoice;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubConINVoiceRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.OutSourcingRepository.SubContractInvoiceRepository
{
    public class SubConInvSubRepository : Repository<SubConInvSub>, ISubConInvSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public SubConInvSubRepository(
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
