using IQSMART.Shared.Data.OutSourcing.SubContractDC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubContractDCOutRepository
{
    public interface ISubConDCOutRepository : IRepository<SubConDcOut>
    {
        Task<string> GetLastDcNoAsync(string suffix);
    }
}
