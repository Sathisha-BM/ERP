using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.Sales_ExecutorVM;
using V.SMART.Shared.ViewModels.PlanningViewModel.RouteCardViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService.ISalesExecutor
{
	public  interface ISalesExecutorService
	{
		Task<List<CustomerVM>> GetOrderBookingCustomersAsync();

		Task<List<MfgPoVM>> GetPONumbersAsync(int custId);

		Task<List<MfgPoSubVM>> GetMaterialGradesAsync(int RefPoSubId);

		Task<string?> GetWoNoByMaterialGradeAsync(string MaterialCode,int Poid);

		Task<List<RouteCardVM>> AutoGenerateRouteCardsAsync(string woNumbers);


        Task<List<(MfgPoSubVM MfgPoSub, MfgPoVM MfgPo, ItemVM Item, CustomerVM Customer)>> GetMfgposubByWoNoAsync(string fromWoNo, string toWoNo);

        Task<string?> GetWoNoByRemarkAsync(string remark);

        Task<List<HeatTreatmentSubProcessVM>> UpsertHeatTreatmentSubProcessAsync(List<HeatTreatmentSubProcessVM> vm);

        Task<List<MfgPoSubVM>> GetWorkOrderNumbersAsync();
        
        Task<List<HeatTreatmentSubProcessVM>> GetHeatTreatmentSubProcessAsync(int customerId, int poId, string selectedRemark);

        Task<MfgPoSubVM?> GetMfgPoSubByWONOAsync(string woNo);


    }
}
