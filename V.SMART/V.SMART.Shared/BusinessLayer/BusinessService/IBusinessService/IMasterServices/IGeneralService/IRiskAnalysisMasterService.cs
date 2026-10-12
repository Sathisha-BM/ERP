using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.General_Module;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService
{
    public interface IRiskAnalysisMasterService
    {
        Task<RiskAnalysisMaster?> GetLatestMasterAsync();
        Task<bool> ExistsByDescriptionAsync(string description);
        Task UpdateReviewHeadersForAllAsync(string? reviewHeaders);
        Task<RiskAnalysisMaster> UpsertContractMasterAsync(RiskAnalysisMaster master);

        Task<(List<RiskAnalysisMasterVM> RiskAnalysisMasterServiceVM, int TotalCount)> 
            SearchWithDynamicReviewMasterFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

        Task<RiskAnalysisMaster?> GetMasterBySlNoAsync(int slNo);

        Task<(bool CanDelete, string Message)> CanDeleteReviewMasterAsync(int RiskMasterId);
        Task<bool> DeleteRiskMasterByIdAsync(int Id);
        Task<List<string>> GetLockedHeadersAsync();


    }
}
