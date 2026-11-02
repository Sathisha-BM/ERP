using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.PoTrackerViewModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.TrackReportService
{
    public class PotrackerReportService : IPoTrackerReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private object _context;

        private readonly IReportExecutor _report;
        public PotrackerReportService(
           IUnitOfWork unitOfWork,
           CurrentUserService userService,
           ICommonService commonService,
           ILoggingService logs, IReportExecutor report)
        {

            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _unitOfWork = unitOfWork;
            _logs = logs;
            _report = report;
        }
        public async Task<List<PotrackerVM>> GetPotracker()//DateTime Fromdate, DateTime Todate
        {
            try
            {
                var result = await _report.ExecuteAsync<PotrackerVM>("SP_POTraker");

                //var result = await _report.ExecuteAsync<PotrackerVM>(
                //    "SP_POTraker",
                //    new SqlParameter("@FromDate", Fromdate.ToString("yyyy-MM-dd 00:00:000.00")),
                //    new SqlParameter("@ToDate", Todate.ToString("yyyy-MM-dd 23:59:59.00"))


                //);

                return result.ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Failed to load GetViewTallyDcInOutAsync");

                return new List<PotrackerVM>();
            }
        }
        public async Task<List<VendorVM>> GetAllVendors()
        {
            try
            {
                var vendorEntities = await _unitOfWork.Vendors.GetAllAsync();

                List<VendorVM> vendors = vendorEntities
                    .Select(v => new VendorVM
                    {
                        VendorCode = v.VendorCode,
                        VendorName = v.VendorName
                    })
                    .ToList();

                return vendors;
            }
            catch (Exception ex)
            {

                await _logs.LogDeveloperError(ex, "Failed to load Get All Vendors");
                return new List<VendorVM>();

            }
        }
        public async Task<List<PotrackerVM>> GetNooflineItemDetails(string ProjectNo)
        {
            try
            {
                var quotes = await _unitOfWork.MfgQuotes.GetAllAsync();
                var quoteSubs = await _unitOfWork.MfgQuoteSubs.GetAllAsync();
                var items = await _unitOfWork.ItemRepositories.GetAllAsync();

                var quoteId = quotes
                    .Where(x => x.MainRemark == ProjectNo)
                    .Select(x => x.QuoteId)
                    .FirstOrDefault();

                var result = (from qs in quoteSubs
                              join q in quotes on qs.QuoteId equals q.QuoteId
                              join i in items on qs.ItemId equals i.ItemId
                              where qs.QuoteId == quoteId
                              select new PotrackerVM
                              {
                                  QuoteId = q.QuoteId,
                                  ProjectNo = q.MainRemark,
                                  ItemCode = i.ItemCode,
                                  ItemName = i.ItemName
                              })
                              .AsEnumerable()
                              .Select((x, index) =>
                              {
                                  x.SlNo = index + 1;
                                  return x;
                              })
                              .ToList();
               

                return result;

                return result.ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Failed to load GetViewTallyDcInOutAsync");

                return new List<PotrackerVM>();
            }
        }
        public async Task<List<PotrackerVM>> ItemsAssignVendorPODetails(string PONo)
        {
            try
            {
                var PurchasePo = await _unitOfWork.PurchPos.GetAllAsync();
                var PurchaseSub = await _unitOfWork.PurchPoSubs.GetAllAsync();
                var items = await _unitOfWork.ItemRepositories.GetAllAsync();
                var Vendor = await _unitOfWork.Vendors.GetAllAsync();

                var poid = (from po in PurchasePo
                            where PONo.Contains(po.PONo)          
                            select po.PoId).ToList();

                var result = (from psub in PurchaseSub
                              where poid.Contains(psub.PoId)
                              join i in items on psub.ItemId equals i.ItemId
                              join po in PurchasePo on psub.PoId equals po.PoId
                              join v in Vendor on po.VendorCode equals v.VendorCode
                              select new PotrackerVM
                              {
                                  ///SlNo = i.ItemId,
                                  ItemCode = i.ItemCode,
                                  ItemName = i.ItemName,
                                  VendorName = v.VendorName,
                                  VendorPONos = po.PONo,
                                  VendorPODate = po.PODate.ToString(),
                                  PoQty = psub.Qty,
                                  Rate = psub.UnitPrice,
                                  Amount = psub.Qty * psub.UnitPrice,
                                  PurchVal = po.TotalGrossAmount,
                                  createdby = po.CreatedBy,
                                  createddate = po.CreatedDate.ToString(),
                                  Authorised = po.Level1Sign,
                                  IsPurch = po.PurchORSubCon,
                                  PoCancl = po.PoCancl,
                                  ItemCancel = psub.ItemCancel
                              })
                              .AsEnumerable()
                              .Select((x, index) =>
                              {
                                  x.SlNo = index + 1;
                                  return x;
                              })
                              .ToList();
                              
                              

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Failed to load GetViewTallyDcInOutAsync");

                return new List<PotrackerVM>();
            }
        }
        public async Task<List<PotrackerVM>> PendingforAssigningDiff(string ProjectNo)
        {
            try
            {
                var quotes = await _unitOfWork.MfgQuotes.GetAllAsync();
                var quoteSubs = await _unitOfWork.MfgQuoteSubs.GetAllAsync();
                var items = await _unitOfWork.ItemRepositories.GetAllAsync();
                var purchpo = await _unitOfWork.PurchPos.GetAllAsync();
                var purchposub = await _unitOfWork.PurchPoSubs.GetAllAsync();


                var quoteId = quotes
                    .Where(x => x.MainRemark == ProjectNo)
                    .Select(x => x.QuoteId)
                    .FirstOrDefault();

                var result = (from qs in quoteSubs
                              join q in quotes on qs.QuoteId equals q.QuoteId
                              join i in items on qs.ItemId equals i.ItemId
                              where qs.QuoteId == quoteId
                              && !purchposub.Any(pos => pos.ItemId == qs.ItemId)
                              orderby qs.ItemId
                              select new PotrackerVM
                              {
                                  SlNo = i.ItemId,
                                  QuoteId = q.QuoteId,
                                  ProjectNo = q.MainRemark,
                                  ItemCode = i.ItemCode,
                                  ItemName = i.ItemName
                              }).ToList();

                return result;

                return result.ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Failed to load GetViewTallyDcInOutAsync");

                return new List<PotrackerVM>();
            }
        }
        public async Task<List<PotrackerVM>> PendingProjectDetails()//DateTime Fromdate, DateTime Todate
        {
            try
            {
                var result = await _report.ExecuteAsync<PotrackerVM>("SP_PendingProject");
                return result.ToList();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(
                    ex,
                    "Failed to load GetViewTallyDcInOutAsync");

                return new List<PotrackerVM>();
            }
        }


    }
}
