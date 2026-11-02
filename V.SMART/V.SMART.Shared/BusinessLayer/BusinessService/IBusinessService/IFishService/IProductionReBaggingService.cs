using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService
{
    public interface IProductionReBaggingService
    {
        //Task<List<ProductionLotVM>> GetCompletedProductionLotsAsync();

        //Task SaveReBaggingAsync(
        //    ReBaggingVM model,
        //    List<SelectedProductionLotVM> selectedLots,
        //    List<PackingMaterialVM> packingMaterials);


        //Task<List<RawFishGRNAllocationSubVM>> GetAllAsync();

        Task<List<ProductionReBaggingLotVM>> GetAvailableLotsAsync();

        Task<string> GetNextRBFMNoAsync();

        Task<int> GetScreenCodeByScreenNameAsync(string screenName);

        Task<ProductionReBaggingLotVM?>GetByIdAsync(int id);

        Task<ProductionReBaggingLotVM>SaveAsync(ProductionReBaggingLotVM model, int screenCode);

        Task<ProductionReBaggingLotVM> ModifyAsync(ProductionReBaggingLotVM model);
        Task<(List<ProductionReBaggingLotVM> grnVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
        Task<bool> IsDocumentUploaded(int invId);

        Task<(bool CanDelete, string Message)> DeleteRBFMByIdAsync(int grnId, int screenCode);

    }
}
