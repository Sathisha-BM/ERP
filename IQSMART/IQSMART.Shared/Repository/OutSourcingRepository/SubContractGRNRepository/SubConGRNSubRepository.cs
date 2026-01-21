using IQSMART.Shared.Data;
using IQSMART.Shared.Data.OutSourcing.SubContractGRN;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubContractGRNRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.OutSourcingRepository.SubContractGRNRepository
{
    public class SubConGRNSubRepository : Repository<SubConGRNSub>, ISubConGRNSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public SubConGRNSubRepository(ApplicationDbContext db, ILoggingService logs) : base(db, logs)
        {
            _db = db;
            _logs = logs;
        }
    }
}
