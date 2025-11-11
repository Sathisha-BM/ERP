using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionReturnAssyRepo
{
    public interface IProductionReturnAssyRepository : IRepository<ProductionReturnAssy>
    {
        Task<string> GetLastReturnNoAsync(string suffix);
    }
}
