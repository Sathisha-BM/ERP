using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IAnalysisReportService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.AnalysisReportService
{
    public class SummaryGraphService: ISummaryGraphService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IReportExecutor _report;

        public SummaryGraphService(IUnitOfWork unitOfWork,ICommonService commonService,CurrentUserService userService,ILoggingService logs,IMapper mapper,IReportExecutor report)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
            _report = report;
        }

        //public async Task<List<Dictionary<string, object>>> GetGraphReportAsync(string topic, string category,  DateTime fromDate, DateTime toDate)
        //{
        //    string sql = "";

        //    switch (topic)
        //    {
        //        case "Manufacturing(Tax & Export)":
        //            sql = GetManufacturingSql(fromDate, toDate);
        //            break;

        //        case "Labour Work":
        //            sql = GetLabourSql(fromDate, toDate);
        //            break;

        //        case "Manufacturing & Labour Work":
        //            sql = GetManufacturingLabourSql(fromDate, toDate);
        //            break;

        //        case "Purchase":
        //            sql = GetPurchaseSql(fromDate, toDate);
        //            break;

        //        case "Sub Contract":
        //            sql = GetSubContractSql(fromDate, toDate);
        //            break;

        //        case "Rejections - Mfg":
        //            sql = GetRejectionMfgSql(category, fromDate, toDate);
        //            break;

        //        case "Rejections - Labour":
        //            sql = GetRejectionLabourSql(category, fromDate, toDate);
        //            break;

        //        case "Rejections - Mfg & Labour":
        //            sql = GetRejectionMfgLabourSql(category, fromDate, toDate);
        //            break;

        //        case "Rejections - Vendor":
        //            sql = GetRejectionVendorSql(category, fromDate, toDate);
        //            break;

        //        case "Rejections - Supplier":
        //            sql = GetRejectionSupplierSql(category, fromDate, toDate);
        //            break;

        //        case "Expense - All":
        //            sql = GetExpenseSql(fromDate, toDate, false);
        //            break;

        //        case "Income - All":
        //            sql = GetIncomeSql(fromDate, toDate, false);
        //            break;

        //        case "Expense - Cash Only":
        //            sql = GetExpenseSql(fromDate, toDate, true);
        //            break;

        //        case "Income - Cash Only":
        //            sql = GetIncomeSql(fromDate, toDate, true);
        //            break;
        //    }

        //    var data = await _report.ExecuteDictionaryAsync(sql);

        //    data = AddTotalRow(data);

        //    return data;
        //}

        //public async Task<List<Dictionary<string, object>>> GetManufacturingReport(DateTime fromDate, DateTime toDate)
        //{
        //    var data = await (
        //        from dc in _unitOfWork.MfgInvs.GetQueryable()
        //        join c in _unitOfWork.Customers.GetQueryable()
        //            on dc.CustId equals c.CustId
        //        where (dc.IsCancel == false || dc.IsCancel == null)
        //           && (dc.PoShortClose == false || dc.PoShortClose == null)
        //           && dc.InvDateNow >= fromDate
        //           && dc.InvDateNow <= toDate
        //        group dc by new
        //        {
        //            c.CustName,
        //            Month = dc.InvDateNow.Month,
        //            Year = dc.InvDateNow.Year
        //        }
        //        into g
        //        select new
        //        {
        //            g.Key.CustName,
        //            MonthYear = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(g.Key.Month)}_{g.Key.Year}",
        //            Amount = Math.Round(g.Sum(x => x.GrandTotal * x.TodayVal), 0)
        //        })
        //        .ToListAsync();

        //    return PivotHelper.ToPivot(data);
        //}
    }
}
