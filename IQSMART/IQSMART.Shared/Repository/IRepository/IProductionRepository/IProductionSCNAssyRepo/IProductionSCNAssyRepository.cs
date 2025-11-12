using IQSMART.Shared.Data.Production.ProductionSCNAssembly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionSCNAssyRepo
{
    public interface IProductionSCNAssyRepository : IRepository<ProductionSCNAssy>
    {
        Task<string> GetLastSCNNoAsync(string suffix);
    }
}
