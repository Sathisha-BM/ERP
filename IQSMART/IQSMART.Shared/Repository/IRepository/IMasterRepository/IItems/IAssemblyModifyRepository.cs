using IQSMART.Shared.Data.Master.Inventory_module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems
{
    public interface IAssemblyModifyRepository :IRepository<AssemblyModify>
    {
        Task<int> GetNextRecNoAsync(int? assyId);
    }
}
