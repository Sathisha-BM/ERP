using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.FishModel.RawFishProduction;
using V.SMART.Shared.ViewModels.FishViewModel.RawFishViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService.IFishProductionService
{
    public interface IRawFishProductionService
    {
        Task<List<FishProductionPlanVM>> GetRawFishProductionByIdAsync();

        Task<int> SaveProductionAsync(FishProduction request, int screenCode);

        Task<string> GetProductionNumberAsync(string suffix);

        Task<(List<FishProduction> fishProductionVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

        Task<FishProduction?> GetProductionForEditAsync(int productionId);

        Task<bool> DeleteProductionAsync(int productionId, int screenCode);

        Task<int> GetScreenCodeByScreenNameAsync(string screenName);

        Task<decimal> GetStockForItemsAsync(string itemcode);

    }
}
