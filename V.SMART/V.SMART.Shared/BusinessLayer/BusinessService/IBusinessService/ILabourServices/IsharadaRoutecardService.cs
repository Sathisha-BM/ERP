using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.Data.Master.Company_Module;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.SharadaRouteCardVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ILabourServices
{
    public interface IsharadaRoutecardService
    {

        Task<List<Dictionary<string, object>>> GetSCNDetailsByCustId(int CustId, int ScreenCode);

        Task<int> GetPendingSCNCountAsync(int CustId);

        Task<SharadaRouteCardVM> UpsertRouteCardAsync(SharadaRouteCardVM routeCardVM, int screenCode);

        Task<bool> DeleteRouteCardByIdAsync(int RcId, int screenCode);

        Task<int> GetScreenCodeByScreenNameAsync(string screenName);

        Task<(List<SharadaRouteCardVM> RouteCards, int TotalCount)> SearchRouteCardWithDynamicFilterAsync(int pageNumber, int pageSize, Dictionary<string, object>? filters);

        Task<Companydetails> GetCompanyDetailsAsync();

        Task<SharadaRouteCardVM?> GetRouteCardByIdAsync(int RcId);

        Task<string> GetLastSCNNumberAsync(string suffix);

        Task<int> GetDecimalPlacesAsync();

        Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText);

        Task<CustomerVM?> GetCustomerByIdAsync(int CustId);

        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);

        Task<IEnumerable<CustomerVM>> SearchCustomersAsync(string searchText);
    }
}
