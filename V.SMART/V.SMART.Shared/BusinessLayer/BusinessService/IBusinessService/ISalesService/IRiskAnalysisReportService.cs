using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.MfgInvVM;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.RiskAnalysisReportViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService
{
    public interface IRiskAnalysisReportService
    {
        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
        Task<IEnumerable<string>> ToGetActiveUsers();
        Task<IEnumerable<MfgPoVM>> GetAvailableSalesPoAsync(int custId);

        Task<CustomerVM?> GetCustomerByIdAsync(int custId);

        Task<List<RiskAnalysisMasterVM>> GetMasterAsync();
        Task<int?> GetPreviousContractReviewIdAsync();
        Task<string?> GetContractReviewjson(int Id);

        //Task<IEnumerable<RiskAnalysisReporVM>> LoadPoItems(int poid);
        Task<DateTime?> LoadPodetails(int poid);
        //Task<IEnumerable<RiskAnalysisReporVM?>> LoadPodetails(int poid);
        Task<IEnumerable<RiskAnalysisReporSubVM>> LoadPoItems(int poid);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);

        Task<RiskAnalysisReporVM> UpsertRiskReportAsync(RiskAnalysisReporVM vm);

        Task<RiskAnalysisReporVM?> GetRiskAnalysisReportDetailsByRiskIdAsync(int RiskId);

        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);
        Task<bool> DeleteRiskAnalysisAsync(int Riskid);
        Task<(List<RiskAnalysisReporVM> enqFesVMs, int TotalCount)> SearchWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
    }
}
