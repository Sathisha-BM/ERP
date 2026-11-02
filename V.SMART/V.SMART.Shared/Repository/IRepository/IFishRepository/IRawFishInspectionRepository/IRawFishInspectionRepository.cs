using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.RawFishInspection;
using V.SMART.Shared.Repository.IRepository;

namespace V.SMART.Shared.Repository.IRepository.IFishRepository.IRawFishInspectionRepository
{
    public interface IRawFishInspectionRepository : IRepository<RawFishInspection>
    {
        Task<string> GetLastInspectionNoAsync(string suffix);
    }
}
