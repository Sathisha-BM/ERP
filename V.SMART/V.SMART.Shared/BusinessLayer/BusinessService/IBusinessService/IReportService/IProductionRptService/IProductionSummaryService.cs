using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IProductionReportService
{
    public interface IProductionSummaryService
    {
        Task<DataTable> Getproduction(string Doctype, DateTime? fromDate, DateTime? toDate);
    }
}
