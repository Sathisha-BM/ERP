using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.ViewModels.ReportViewModel.POSummaryVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IPOSummaryservice
{
    public interface IPOSummaryService
    {
        Task<List<POSummaryVM>> GetPOSummaryDetails(DateTime Fromdate, DateTime Todate);

        Task<List<Dictionary<string, object>>> GetPoDetailsByCustomer(int Poid);

        Task<List<QuotationDeatilsVM>> GetQuotationDetails(int QuoteId);

      
        Task<List<BalanceDispacthItemVM>> GetDispatchItemDetails(int QuoteId);


        Task<List<Dictionary<string, object>>> GetDispatchLinePODetails(string PoIds, string Type);

        Task UpdateItem(List<int> quoteIds);

    }

}
