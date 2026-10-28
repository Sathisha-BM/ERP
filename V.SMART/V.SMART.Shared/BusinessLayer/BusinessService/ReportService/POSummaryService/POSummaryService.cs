using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IPOSummaryservice;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.ReportViewModel.POSummaryVM;
using ZXing;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.POSummaryService
{
    public class POSummaryService : IPOSummaryService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly IReportExecutor _report;

        string filteredData;
        public POSummaryService(IUnitOfWork unitOfWork, ICommonService commonService, CurrentUserService userService, ILoggingService logs, IMapper mapper, IReportExecutor report)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
            _report = report;
        }

        public async Task<List<BalanceDispacthItemVM>> GetDispatchItemDetails(int QuoteId)
        {
            try
            {
                var data = await (
                    from q in _unitOfWork.MfgQuotes.GetQueryable()

                    join qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                        on q.QuoteId equals qs.QuoteId

                    join i in _unitOfWork.ItemRepositories.GetQueryable()
                        on qs.ItemId equals i.ItemId

                    join ps in _unitOfWork.PurchPoSubs.GetQueryable()
                        on qs.ItemId equals ps.ItemId

                    join p in _unitOfWork.PurchPos.GetQueryable()
                        on ps.PoId equals p.PoId

                    join mfs in _unitOfWork.MfgPoSubs.GetQueryable()
                        on i.ItemId equals mfs.ItemId

                    join mf in _unitOfWork.MfgPos.GetQueryable()
                        on mfs.PoId equals mf.PoId

                    join v in _unitOfWork.Vendors.GetQueryable()
                        on p.VendorCode equals v.VendorCode

                    where q.QuoteId == QuoteId
                          && mfs.BalQty > 0
                          && v.VendorName != null
                          && ps.ItemCancel == false
                          && p.PoCancl == false && p.VendorCode != 134

                    select new
                    {
                        VendorName = v.VendorName,
                        PONo = p.PONo,
                        ItemId = qs.ItemId
                    }
                ).ToListAsync();

                var result = data
                    .GroupBy(x => x.VendorName)
                    .Select(g => new BalanceDispacthItemVM
                    {
                        VendorName = g.Key,

                        NoOfLineItems = g
                            .Select(x => x.ItemId)
                            .Distinct()
                            .Count(),

                        PONumbers = string.Join(
                            ", ",
                            g.Select(x => x.PONo)
                             .Where(x => !string.IsNullOrWhiteSpace(x))
                             .Distinct()
                        ),
                        Type = "OutSource"

                    })
                    .ToList();

                var data1 = await (
                   from q in _unitOfWork.MfgQuotes.GetQueryable()

                   join qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                       on q.QuoteId equals qs.QuoteId

                   join i in _unitOfWork.ItemRepositories.GetQueryable()
                       on qs.ItemId equals i.ItemId



                   join mfs in _unitOfWork.MfgPoSubs.GetQueryable()
                       on i.ItemId equals mfs.ItemId

                   join mf in _unitOfWork.MfgPos.GetQueryable()
                       on mfs.PoId equals mf.PoId

                   join ps in _unitOfWork.ProductionIssueCompSubs.GetQueryable()
                  on qs.ItemId equals ps.ItemId

                   join p in _unitOfWork.ProductionIssueComps.GetQueryable()
                       on ps.IssueId equals p.IssueId


                   where q.QuoteId == QuoteId
                         && mfs.BalQty > 0
                         && p.IssueToWhom != null
                         && p.Cancel == false && ps.TransType == "In"

                   select new
                   {
                       VendorName = p.IssueToWhom,
                       PONo = p.IssueNo,
                       ItemId = qs.ItemId
                   }
               ).ToListAsync();

                var result1 = data1
                    .GroupBy(x => x.VendorName)
                    .Select(g => new BalanceDispacthItemVM
                    {
                        VendorName = g.Key,

                        NoOfLineItems = g
                            .Select(x => x.ItemId)
                            .Distinct()
                            .Count(),

                        PONumbers = string.Join(
                            ", ",
                            g.Select(x => x.PONo)
                             .Where(x => !string.IsNullOrWhiteSpace(x))
                             .Distinct()
                        ),
                        Type = "In-House"

                    })
                    .ToList();



                //return result;
                var finalResult = result
                .Concat(result1)
                .ToList();
                return finalResult;
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<Dictionary<string, object>>> GetDispatchLinePODetails(string PoIds, string type)
        {
            try
            {

                List<int> poIds = PoIds
                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(x => int.Parse(x.Trim()))
                     .ToList();

                if (type == "In-House")
                {
                    var data = await (
                        from ps in _unitOfWork.ProductionIssueCompSubs.GetQueryable()

                        join q in _unitOfWork.ProductionIssueComps.GetQueryable()
                            on ps.IssueId equals q.IssueId

                        join i in _unitOfWork.ItemRepositories.GetQueryable()
                            on ps.ItemId equals i.ItemId

                        join mfs in _unitOfWork.MfgPoSubs.GetQueryable()
                            on i.ItemId equals mfs.ItemId

                        where poIds.Contains(q.IssueId)
                              && mfs.BalQty > 0 && ps.TransType == "In"

                        orderby q.IssueNo, i.ItemName

                        select new
                        {

                            IssueNo = q.IssueNo + " " + q.Suffix,
                            IssueDate = q.IssueDate.ToString("dd/MM/yyyy hh:mm tt"),
                            Qty = ps.Qty,
                            ItemCode = i.ItemCode,
                            ItemId = i.ItemId,
                            CreatedBy = q.CreatedBy,
                            Level1Sign = "",
                            IsPurch = "",
                            Cancl = ""
                        }
                    ).ToListAsync();
                    return data
                    .Select((r, index) => new Dictionary<string, object>
                    {
                        ["SlNo"] = index + 1,

                        ["Type"] = "In-House",

                        ["DocNo"] = r.IssueNo ?? string.Empty,

                        ["DocumentDate"] = r.IssueDate,

                        ["Qty"] = r.Qty,

                        ["ItemCode"] = r.ItemCode ?? string.Empty,

                        ["ItemId"] = r.ItemId,

                        ["CreatedBy"] = r.CreatedBy ?? string.Empty,

                        ["Level1Sign"] = r.Level1Sign ?? string.Empty,

                        ["IsPurch"] = r.IsPurch ?? string.Empty,

                        ["Cancl"] = r.Cancl


                    })
                    .ToList();
                }
                else
                {
                    var data = await (
                       from ps in _unitOfWork.PurchPoSubs.GetQueryable()

                       join p in _unitOfWork.PurchPos.GetQueryable()
                           on ps.PoId equals p.PoId

                       join i in _unitOfWork.ItemRepositories.GetQueryable()
                           on ps.ItemId equals i.ItemId

                       join mfs in _unitOfWork.MfgPoSubs.GetQueryable()
                           on i.ItemId equals mfs.ItemId

                       where poIds.Contains(p.PoId)
                             && ps.ItemCancel == false
                             && mfs.BalQty > 0

                       orderby p.PONo, i.ItemName

                       select new
                       {

                           PONo = p.PONo + " " + p.Suffix,
                           PODate = p.PODate.ToString("dd/MM/yyyy hh:mm tt"),
                           Qty = ps.Qty,
                           ItemCode = i.ItemCode,
                           ItemId = i.ItemId,
                           CreatedBy = p.CreatedBy,
                           Level1Sign = p.Level1Sign,
                           IsPurch = p.PurchORSubCon == true ? "Purch" : "Subcon",
                           Cancl = ps.ItemCancel
                       }
                   ).ToListAsync();

                    return data
                    .Select((r, index) => new Dictionary<string, object>
                    {
                        ["SlNo"] = index + 1,

                        ["Type"] = "OutSource",

                        ["DocNo"] = r.PONo ?? string.Empty,

                        ["DocumentDate"] = r.PODate,

                        ["Qty"] = r.Qty,

                        ["ItemCode"] = r.ItemCode ?? string.Empty,

                        ["ItemId"] = r.ItemId,

                        ["CreatedBy"] = r.CreatedBy ?? string.Empty,

                        ["Level1Sign"] = r.Level1Sign ?? string.Empty,

                        ["IsPurch"] = r.IsPurch ?? string.Empty,

                        ["Cancl"] = r.Cancl


                    })
                    .ToList();

                }




            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<List<Dictionary<string, object>>> GetPoDetailsByCustomer(int POId)
        {
           
            try
            {
                var result =
                    from mpo in _unitOfWork.MfgPos.GetQueryable()

                    join mposubData in _unitOfWork.MfgPoSubs.GetQueryable()
                        on mpo.PoId equals mposubData.PoId into mposubGroup
                    from mposub in mposubGroup.DefaultIfEmpty()

                    join qsData in _unitOfWork.MfgQuoteSubs.GetQueryable()
                        on mposub.ItemId equals qsData.ItemId into qsGroup
                    from qs in qsGroup.DefaultIfEmpty()

                    join qData in _unitOfWork.MfgQuotes.GetQueryable()
                        on qs.QuoteId equals qData.QuoteId into qGroup
                    from q in qGroup.DefaultIfEmpty()

                    join iData in _unitOfWork.ItemRepositories.GetQueryable()
                        on qs.ItemId equals iData.ItemId into itemGroup
                    from i in itemGroup.DefaultIfEmpty()

                    join cmData in _unitOfWork.CompMasters.GetQueryable()
                        on i.ItemId equals cmData.CompItemId into cmGroup
                    from cm in cmGroup.DefaultIfEmpty()

                    join rmData in _unitOfWork.ItemRepositories.GetQueryable()
                        on cm.RMId equals rmData.ItemId into rmGroup
                    from rm in rmGroup.DefaultIfEmpty()

                    join msData in _unitOfWork.MaterialReqSubs.GetQueryable()
                        on i.ItemId equals msData.ItemId into msGroup
                    from ms in msGroup.DefaultIfEmpty()

                    join mrData in _unitOfWork.MaterialReqs.GetQueryable()
                        on ms.MreqId equals mrData.MreqId into mrGroup
                    from mr in mrGroup.DefaultIfEmpty()

                        // Purchase PO for Component Item OR Raw Material
                    from ps in _unitOfWork.PurchPoSubs
                        .GetQueryable()
                        .Where(x =>
                            x.ItemId == i.ItemId ||
                            x.ItemId == rm.ItemId)
                        .DefaultIfEmpty()

                    join pData in _unitOfWork.PurchPos.GetQueryable()
                        on ps.PoId equals pData.PoId into pGroup
                    from p in pGroup.DefaultIfEmpty()

                    join vData in _unitOfWork.Vendors.GetQueryable()
                        on p.VendorCode equals vData.VendorCode into vGroup
                    from v in vGroup.DefaultIfEmpty()

                    join mfsData in _unitOfWork.MfgPoSubs.GetQueryable()
                        on i.ItemId equals mfsData.ItemId into mfsGroup
                    from mfs in mfsGroup.DefaultIfEmpty()

                    join mfData in _unitOfWork.MfgPos.GetQueryable()
                        on mfs.PoId equals mfData.PoId into mfGroup
                    from mf in mfGroup.DefaultIfEmpty()

                    join dsData in _unitOfWork.MfgInvSubs.GetQueryable()
                        on i.ItemId equals dsData.ItemId into dsGroup
                    from ds in dsGroup.DefaultIfEmpty()

                    join dData in _unitOfWork.MfgInvs.GetQueryable()
                        on ds.InvId equals dData.InvId into dGroup
                    from d in dGroup.DefaultIfEmpty()

                    where mpo.PoId == POId

                    select new
                    {
                        SalesPono = mpo.PONo + " " + mpo.Suffix,

                        ProjectNo = q != null
                            ? q.MainRemark
                            : null,

                        SalesQty = mfs != null
                            ? mfs.Qty
                            : 0,

                        SalesRate = mfs != null
                            ? mfs.UnitPrice
                            : 0,

                        SalesAmount = mfs != null
                            ? mfs.Qty * mfs.UnitPrice
                            : 0,

                        ItemName = i != null
                            ? i.ItemCode
                            : null,

                        ComponentItemid = i != null
                            ? i.ItemId
                            : 0,

                        AssignRawMaterial = rm != null
                            ? rm.ItemCode
                            : null,

                        RawMaterialItemid = rm != null
                            ? rm.ItemId
                            : 0,

                        PurchacePo = p != null
                            ? p.PONo + " " + p.Suffix
                            : null,

                        PurchaceItemid = ps != null
                            ? ps.ItemId
                            : 0,

                        PendingQty = ps != null
                            ? ps.BalQty
                            : 0,

                        Qty = ps != null
                            ? ps.Qty
                            : 0,

                        UnitPrice = ps != null
                            ? ps.UnitPrice
                            : 0,

                        Amount = ps != null
                            ? (ps.Qty - ps.BalQty) * ps.UnitPrice
                            : 0,

                        VendorName = v != null
                            ? v.VendorName
                            : null,

                        Status = mposub == null
                            ? "Pending"
                            : mposub.BalQty == 0
                                ? "Completed"
                                : mposub.BalQty > 0
                                    ? "Pending"
                                    : "Over Dispatched"
                    };

                var data = result
                    .AsEnumerable()
                    .Select((r, index) => new Dictionary<string, object>
                    {
                        ["SlNo"] = index + 1,

                        ["SalesPono."] = r.SalesPono ?? string.Empty,

                        ["ProjectNo"] = r.ProjectNo ?? string.Empty,

                        ["SalesQty"] = r.SalesQty,

                        ["SalesRate"] = r.SalesRate,

                        ["SalesAmount"] = r.SalesAmount,

                        ["ItemName"] = r.ItemName ?? string.Empty,

                        ["ComponentItemid"] = r.ComponentItemid,

                        ["AssignRawMaterial"] = r.AssignRawMaterial ?? string.Empty,

                        ["RawMaterialItemid"] = r.RawMaterialItemid,

                        ["PurchacePo"] = r.PurchacePo ?? string.Empty,

                        ["PurchaceItemid"] = r.PurchaceItemid,

                        ["PendingQty"] = r.PendingQty,

                        ["Qty"] = r.Qty,

                        ["UnitPrice"] = r.UnitPrice,

                        ["Amount"] = r.Amount,

                        ["VendorName"] = r.VendorName ?? string.Empty,

                        ["Status"] = r.Status ?? string.Empty
                    })
                    .ToList();

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<Dictionary<string, object>>();
            }
        }

        public async Task<List<POSummaryVM>> GetPOSummaryDetails(DateTime Fromdate, DateTime Todate)
        {
            try
            {
                var result = await _report.ExecuteAsync<POSummaryVM>(
                    "Sp_GetPoSummaryReport",
                    new SqlParameter("@FromDate", Fromdate.ToString("yyyy-MM-dd 00:00:000.00")),
                    new SqlParameter("@ToDate", Todate.ToString("yyyy-MM-dd 23:59:59.00"))


                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Failed to load GetViewTallyDcInOutAsync");

                return new List<POSummaryVM>();
            }
        }

        public async Task<List<QuotationDeatilsVM>> GetQuotationDetails(int QuoteId)
        {
            try
            {
                var result = await _report.ExecuteAsync<QuotationDeatilsVM>(
                    "SP_GetQuotation_Analysis",
                    new SqlParameter("@Quoteid", QuoteId.ToString())
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Failed to load GetViewTallyDcInOutAsync");

                return new List<QuotationDeatilsVM>();
            }
        }
        public async Task UpdateItem(List<int> quoteIds)
        {
            try
            {
                var itemIds = await _unitOfWork.MfgQuoteSubs.GetQueryable()
               .Where(qs => quoteIds.Contains(qs.QuoteId))
               .Select(qs => qs.ItemId)
               .Distinct()
               .ToListAsync();
                if (!itemIds.Any())
                {
                    return;
                }

                var items = await _unitOfWork.ItemRepositories.GetQueryable()
                .Where(i => itemIds.Contains(i.ItemId))
                .ToListAsync();
                foreach (var item in items)
                {
                    item.Hide = true;
                }
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(
                   ex,
                   "Failed to UpdateItem");
            }
        }

    }
}
