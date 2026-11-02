using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.FishViewModel.MasterViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IFishService
{
    public interface IUnitAndTankLinkService
    {
        Task<UnitAndTankLinkVM?> GetUnitAndTankLinkAsync(int code);

        
        Task<UnitAndTankLinkVM> CreateUnitAndTankLinkAsync(UnitAndTankLinkVM model);

        Task<UnitAndTankLinkVM> UpdateUnitAndTankLinkAsync(UnitAndTankLinkVM model);

        Task<bool> IsDuplicateUnitAndTankLinkAsync(string unitCode, string tankCode,int? excludeCode = null);

        Task DeleteUnitAndTankLinkAsync(int unitAndTankLinkCode);

        Task<List<UnitAndTankLinkVM>> GetAllAsync();


        //list

        Task<(bool CanDelete, string Message)> CanDeleteGRNAsync(int grnId, int screenCode);

        Task<bool> IsDocumentUploaded(int invId);


        Task<int> GetScreenCodeByScreenNameAsync(string screenName);


        Task<bool> DeletePurchaseGRNByIdAsync(int GRNId, int screenCode);


        Task<(List<UnitAndTankLinkVM> grnVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

    }
}
