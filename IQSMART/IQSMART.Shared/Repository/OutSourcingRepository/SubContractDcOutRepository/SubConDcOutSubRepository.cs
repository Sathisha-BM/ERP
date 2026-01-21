using IQSMART.Shared.Data;
using IQSMART.Shared.Data.OutSourcing.SubContractDC;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubContractDCOutRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.OutSourcingRepository.SubContractDcOutRepository
{
    public class SubConDcOutSubRepository : Repository<SubConDcOutSub>, ISubConDCOutSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public SubConDcOutSubRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }
}
