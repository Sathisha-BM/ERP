using IQSMART.Shared.Data.Production.ProductionComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionCompRepo
{
    public interface IProductionReturnCompRepository : IRepository<ProductionReturnComp>
    {
        Task<string> GetLastReturnNoAsync(string suffix);
    }
}
