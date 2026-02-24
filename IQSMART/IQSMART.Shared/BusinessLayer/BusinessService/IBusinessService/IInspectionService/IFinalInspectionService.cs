using IQSMART.Shared.Data.Inspection.FinalInspection;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InspectionViewModel.FinalInspectionVM;
using IQSMART.Shared.ViewModels.InspectionViewModel.MasterInspectionVM;
using IQSMART.Shared.ViewModels.MasterViewModel.AccountsViewModel;
using IQSMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesDCVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInspectionService
{
    public interface IFinalInspectionService
    {
        //common Services for Inspection Module
        Task<List<ItemVM>> GetAllInstrumentsAsync();

        Task<int> GetNoOfSamples();

        Task<List<CustomerVM>> GetAllActiveCustomersAsync();

        Task<List<DefectInfo>> GetAllActiveDefectsAsync();

        Task<List<CostCenterVM>> GetAllCostCenterDetails();

         Task<IEnumerable<MfgDcVM>> GetAllDcDetailsAsync();

         Task<List<ItemVM>> GetAllComponentsAsync();

         Task<List<Staff>> GetAllStaffAsync();

        Task<List<InspectionRowVM>> GetInspectionRowVMsAsync(int ItemId);




        //Developer Services for Final Inspection Module
        Task<string> GenerateNewInspectionNoAsync(String Screen);

        Task<FinalInspectionVM> UpsertInspectAsync(FinalInspectionVM inspectVM);

        Task<FinalInspectionVM> GetInspectionByIdAsync(int inspectionId);

        Task<bool> DeleteInspectionByIdAsync(int inspectionId);

        Task<bool> CheckDuplicateRandom(string inspNo,String Screen, string suffix);


        Task<(List<FinalInspectionVM> FinalInspectionVMs, int TotalCount)>
         SearchFinalInspectionAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

        Task<FinalInspectionVM> ClearInspection(FinalInspectionVM FinalInspectionVM);
    }
}
