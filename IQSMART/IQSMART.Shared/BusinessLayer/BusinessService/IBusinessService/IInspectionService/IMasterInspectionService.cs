using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InspectionViewModel.MasterInspectionVM;
using IQSMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.QuotationVM;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesDCVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInspectionService
{
    public interface IMasterInspectionService
    {
        //Common Services for Inspection Module
        Task<List<ItemVM>> GetAllInstrumentsAsync();

        Task<int> GetNoOfSamples();

        Task<List<DefectInfo>> GetAllActiveDefectsAsync();

        Task<List<CostCenterVM>> GetAllCostCenterDetails();

        Task<List<ItemVM>> GetAllComponentsAsync();

        Task<List<Staff>> GetAllStaffAsync();

        Task<List<InspectionRowVM>> GetInspectionRowVMsAsync(int ItemId, int ProcessId);

        Task<IEnumerable<Process>> GetAllProcessAsync();

        //Developer Services for Master Inspection Module
        Task<MasterInspectionVM?> GetInspectionByIdAsync(int inspectionId);
        Task<MasterInspectionVM> UpsertInspectAsync(MasterInspectionVM quote);
        Task<bool> DeleteInspectionByIdAsync(int inspectionId);

        Task<(List<MasterInspectionVM> FinalInspectionVMs, int TotalCount)>
         SearchFinalInspectionAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);
        
        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);

        Task<string> GenerateNewInspectionNoAsync();
    }
}
