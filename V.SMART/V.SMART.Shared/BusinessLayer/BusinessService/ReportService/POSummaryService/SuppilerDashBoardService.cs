using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISupplierDashBoardService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using static V.SMART.Shared.ViewModels.SupplierDashboardViewModel.SupplierDashboardVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.SuppilerDashBoardService
{
    public class SuppilerDashBoardService: ISuppilerDashBoardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public SuppilerDashBoardService(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public async Task<List<VendorVM>> GetSuppliersByDateRangeAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var res = await (
             from p in _unitOfWork.PurchPos.GetQueryable()
             join v in _unitOfWork.Vendors.GetQueryable()
                 on p.VendorCode equals v.VendorCode

             where p.PODate >= fromDate
                && p.PODate <= toDate

             select new VendorVM
             {
                 VendorCode = v.VendorCode,
                 VendorName = v.VendorName
             }
                 )
                 .Distinct()
                 .ToListAsync();

                return res;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<SuppDashboardSummaryDto> GetSummaryAsync(
      SuppDashboardFilterDto filter)
        {
            try
            {
                var from = filter.FromDate.Date;
                var to = filter.ToDate.Date.AddDays(1);

                // ─────────────────Total Line Item ─────────────────

                var lineItemCount = await _unitOfWork.PurchPos
                    .GetQueryable()
                    .Where(p =>
                        p.CreatedDate.HasValue &&
                        p.CreatedDate.Value >= from &&
                        p.CreatedDate.Value < to)
                    .SelectMany(p => p.PurchPoSubs)
                    .CountAsync();


                

                var lineItemCommitCount = await _unitOfWork.PurchPoSubs
                        .GetQueryable()
                        .Where(ps =>
                            ps.DueDate >= from &&
                            ps.DueDate < to)
                        .CountAsync();

                var OnTimeitems = await _unitOfWork.PurchaseGRNSubs
                            .GetQueryable()
                            .Include(gs => gs.PurchaseGRN)
                            .Include(gs => gs.PurchPoSub)
                            .Where(gs =>
                                gs.PurchaseGRN != null &&
                                gs.PurchPoSub != null &&

                                gs.PurchaseGRN.CreatedDate.HasValue &&
                                gs.PurchaseGRN.CreatedDate.Value >= from &&
                                gs.PurchaseGRN.CreatedDate.Value < to &&

                                gs.PurchPoSub.DueDate >= gs.PurchaseGRN.GRNDate
                            )
                            .CountAsync();
                var OverDueitems = await _unitOfWork.PurchaseGRNSubs
                            .GetQueryable()
                            .Include(gs => gs.PurchaseGRN)
                            .Include(gs => gs.PurchPoSub)
                            .Where(gs =>
                                gs.PurchaseGRN != null &&
                                gs.PurchPoSub != null &&

                                gs.PurchaseGRN.CreatedDate.HasValue &&
                                gs.PurchaseGRN.CreatedDate.Value >= from &&
                                gs.PurchaseGRN.CreatedDate.Value < to &&

                                gs.PurchPoSub.DueDate < gs.PurchaseGRN.GRNDate
                            )
                            .CountAsync();
                // ─────────────────Total Qty Item ─────────────────

                var totalQty = await _unitOfWork.PurchPos
                    .GetQueryable()
                    .Where(p =>
                        p.CreatedDate.HasValue &&
                        p.CreatedDate.Value >= from &&
                        p.CreatedDate.Value < to)
                    .SelectMany(p => p.PurchPoSubs)
                    .SumAsync(x => x.Qty);

                var totalCommitQty = await _unitOfWork.PurchPoSubs
                     .GetQueryable()
                     .Where(ps =>
                         ps.DueDate >= from &&
                         ps.DueDate < to)
                     .SumAsync(ps => ps.Qty);
                var OnTimeTotalQty = await _unitOfWork.PurchaseGRNSubs
                    .GetQueryable()
                    .Include(gs => gs.PurchaseGRN)
                    .Include(gs => gs.PurchPoSub)
                    .Where(gs =>
                        gs.PurchaseGRN != null &&
                        gs.PurchPoSub != null &&
                        gs.PurchaseGRN.CreatedDate.HasValue &&
                        gs.PurchaseGRN.CreatedDate.Value >= from &&
                        gs.PurchaseGRN.CreatedDate.Value < to &&
                        gs.PurchPoSub.DueDate >= gs.PurchaseGRN.GRNDate
                    )
                    .SumAsync(gs => gs.Qty);

                var OverdueTotalQty = await _unitOfWork.PurchaseGRNSubs
                    .GetQueryable()
                    .Include(gs => gs.PurchaseGRN)
                    .Include(gs => gs.PurchPoSub)
                    .Where(gs =>
                        gs.PurchaseGRN != null &&
                        gs.PurchPoSub != null &&
                        gs.PurchaseGRN.CreatedDate.HasValue &&
                        gs.PurchaseGRN.CreatedDate.Value >= from &&
                        gs.PurchaseGRN.CreatedDate.Value < to &&
                        gs.PurchPoSub.DueDate < gs.PurchaseGRN.GRNDate
                    )
                    .SumAsync(gs => gs.Qty);
                // ─────────────────Total Purchase value ─────────────────


                var totalPurchase = await _unitOfWork.PurchPos
                    .GetQueryable()
                    .Where(p =>
                        p.CreatedDate.HasValue &&
                        p.CreatedDate.Value >= from &&
                        p.CreatedDate.Value < to)
                    .SumAsync(p => p.GrandTotal);
                // ─────────────────Total OTD ─────────────────

                decimal totalOTD = totalCommitQty > 0
                  ? Math.Round((OnTimeTotalQty / totalCommitQty) * 100m, 2)
                  : 0m;
                //-------------------- Total Rej/Rew Qty  --------------------
                var purchaseResult = await _unitOfWork.PurchaseSCNs
                    .GetQueryable()
                    .Where(x => x.CreatedDate >= from
                             && x.CreatedDate < to)
                    .SelectMany(x => x.PurchaseSCNSubs)
                    .GroupBy(x => 1)
                    .Select(g => new
                    {
                        ReworkQty = g.Sum(x => x.ReworkQty),
                        RejectQty = g.Sum(x => x.RejectQty)
                    })
                    .FirstOrDefaultAsync();





                var totalReworkQty =
                    (purchaseResult?.ReworkQty ?? 0);
                   

                var totalRejectQty =
                    (purchaseResult?.RejectQty ?? 0);
                    
                //-------------------- Total Rej/Rew %  --------------------

                var purchaseRes = await _unitOfWork.PurchaseSCNs
                        .GetQueryable()
                        .Where(x =>
                            x.CreatedDate >= from &&
                            x.CreatedDate < to)
                        .SelectMany(x => x.PurchaseSCNSubs)
                        .GroupBy(x => 1)
                        .Select(g => new
                        {
                            ReworkQty = g.Sum(x => x.ReworkQty),
                            RejectQty = g.Sum(x => x.RejectQty),
                            Qty = g.Sum(x =>
                                x.AcceptQty +
                                x.RejectQty +
                                x.ReworkQty)
                        })
                        .FirstOrDefaultAsync();
                
                var totalQtyForRejRew =
                    (purchaseRes?.Qty ?? 0);
               
                var totalReworkQtyForRejRew =
                    (purchaseRes?.ReworkQty ?? 0);
               
                var totalRejectQtyForRejRew =
                    (purchaseRes?.RejectQty ?? 0);
                

                // Rework Percentage
                var reworkPer = totalQtyForRejRew > 0
                    ? (totalReworkQtyForRejRew / totalQtyForRejRew) * 100m
                    : 0m;

                // Reject Percentage
                var rejectPer = totalQtyForRejRew > 0
                    ? (totalRejectQtyForRejRew / totalQtyForRejRew) * 100m
                    : 0m;


                // ───────────────── SUMMARY CARD ─────────────────

                var lineItem = new SupSummaryCardDto
                {
                    V1 = lineItemCount.ToString(),
                    V2 = lineItemCommitCount.ToString(),
                    V3 = OnTimeitems.ToString(),
                    V4 = OverDueitems.ToString()
                };

                 var Total_Qty = new SupSummaryCardDto
                {
                    V1 = totalQty.ToString(),
                    V2 = totalCommitQty.ToString(),
                    V3 = OnTimeTotalQty.ToString(),
                    V4 = OverdueTotalQty.ToString()
                 };
                var Total_Purchase = new SupSummaryCardDto
                {
                    V1 = totalPurchase.ToString(),
                    V2 = "0",
                    V3 = "0",
                    V4 = "0"
                };

                var OTD = new SupSummaryCardDto
                {
                    V1 = totalOTD.ToString("0.00") + "%",
                    V2 = "0",
                    V3 = "0",
                    V4 = "0"
                };
                var Rej_Rew_Qty = new SupSummaryCardDto
                {
                    V1 = totalRejectQty.ToString(),
                    V2 = totalReworkQty.ToString(),
                    V3 = "0",
                    V4 = "0"
                };
                 var Rej_RewPer = new SupSummaryCardDto
                {
                    V1 = rejectPer.ToString("0.00") + "%",
                    V2 = reworkPer.ToString("0.00") + "%",
                    V3 = "0",
                    V4 = "0"
                };


                // ───────────────── RETURN ─────────────────

                return new SuppDashboardSummaryDto
                {
                    Total_Line_Item = lineItem,
                    Total_Qty = Total_Qty,
                    Total_Purchase = Total_Purchase,
                    OTD = OTD,
                    Rej_Rew_Qty = Rej_Rew_Qty,
                    Rej_RewPer = Rej_RewPer
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Error occurred while loading dashboard summary.");

                throw;
            }
        }

        #region  Not OVERVIEW TAB
        public async Task<OverviewDto> GetOverviewAsync(SuppDashboardFilterDto filter)
        {
            try
            {
                var from = filter.FromDate.Date;
                var to = filter.ToDate.Date.AddDays(1);

                var tab = filter.Tab;
                var vendorCode = filter.vendcode;

                List<ChartDataDto> y1 = new();
                List<ChartDataDto> y2 = new();
                List<ChartDataDto> y3 = new();
                List<ChartDataDto> y4 = new();
                double TotalY1 = 0;
                double TotalY2 = 0;
                double TotalY3 = 0;
                double TotalY4 = 0;

                switch (tab)
                {
                    case "Total Line Item":
                        // 1. Total Line Items
                        y1 = await _unitOfWork.PurchPos
                            .GetQueryable()
                            .Where(p =>
                                p.CreatedDate.HasValue &&
                                p.CreatedDate.Value >= from &&
                                p.CreatedDate.Value < to &&
                                p.VendorCode == vendorCode)
                            .SelectMany(p => p.PurchPoSubs.Select(x => new ChartDataDto
                            {
                                Date = p.CreatedDate!.Value,
                                Value = 1m
                            }))
                            .ToListAsync();
                        TotalY1 = (double)y1.Sum(x => x.Value);

                        // 2. Committed Line Items
                        y2 = await _unitOfWork.PurchPos
                        .GetQueryable()
                        .Where(p => p.VendorCode == vendorCode)
                        .SelectMany(p => p.PurchPoSubs
                            .Where(x =>
                                x.DueDate >= from &&
                                x.DueDate < to)
                            .Select(x => new ChartDataDto
                            {
                                Date = x.DueDate,
                                Value = 1m
                            }))
                        .ToListAsync();
                        TotalY2 = (double)y2.Sum(x => x.Value);
                        // 3. On-Time Line Items
                        y3 = await _unitOfWork.PurchaseGRNSubs
                            .GetQueryable()
                            .Include(gs => gs.PurchaseGRN)
                            .Include(gs => gs.PurchPoSub)
                            .Where(gs =>
                                gs.PurchaseGRN != null &&
                                gs.PurchPoSub != null &&
                                gs.PurchaseGRN.CreatedDate.HasValue &&
                                gs.PurchaseGRN.CreatedDate.Value >= from &&
                                gs.PurchaseGRN.CreatedDate.Value < to &&
                                gs.PurchaseGRN.VendorCode == vendorCode &&
                                gs.PurchPoSub.DueDate >= gs.PurchaseGRN.GRNDate)
                            .Select(gs => new ChartDataDto
                            {
                                Date = gs.PurchaseGRN!.CreatedDate!.Value,
                                Value = 1m
                            })
                            .ToListAsync();
                        TotalY3 = (double)y3.Sum(x => x.Value);
                        // 4. Overdue Line Items
                        y4 = await _unitOfWork.PurchaseGRNSubs
                            .GetQueryable()
                            .Include(gs => gs.PurchaseGRN)
                            .Include(gs => gs.PurchPoSub)
                            .Where(gs =>
                                gs.PurchaseGRN != null &&
                                gs.PurchPoSub != null &&
                                gs.PurchaseGRN.CreatedDate.HasValue &&
                                gs.PurchaseGRN.CreatedDate.Value >= from &&
                                gs.PurchaseGRN.CreatedDate.Value < to &&
                                gs.PurchaseGRN.VendorCode == vendorCode &&
                                gs.PurchPoSub.DueDate < gs.PurchaseGRN.GRNDate)
                            .Select(gs => new ChartDataDto
                            {
                                Date = gs.PurchaseGRN!.CreatedDate!.Value,
                                Value = 1m
                            })
                            .ToListAsync();
                        TotalY4 = (double)y4.Sum(x => x.Value);
                        break;
                    case "Total Qty":
                        // 1. Total Qty
                        y1 = await _unitOfWork.PurchPos
                           .GetQueryable()
                           .Where(p =>
                               p.CreatedDate.HasValue &&
                               p.CreatedDate.Value >= from &&
                               p.CreatedDate.Value < to &&
                               p.VendorCode == vendorCode)
                           .SelectMany(p => p.PurchPoSubs.Select(x => new ChartDataDto
                           {
                               Date = p.CreatedDate!.Value,
                               Value = p.PurchPoSubs.Sum(x => x.Qty)
                           }))
                           .ToListAsync();

                        TotalY1 = (double)y1.Sum(x => x.Value);

                        y2 = await _unitOfWork.PurchPos
                       .GetQueryable()
                       .Where(p => p.VendorCode == vendorCode)
                       .SelectMany(p => p.PurchPoSubs
                           .Where(x =>
                               x.DueDate >= from &&
                               x.DueDate < to)
                           .Select(x => new ChartDataDto
                           {
                               Date = x.DueDate,
                               Value = p.PurchPoSubs.Sum(x => x.Qty)
                           }))
                       .ToListAsync();
                        TotalY2 = (double)y2.Sum(x => x.Value);


                        y3 = await _unitOfWork.PurchaseGRNSubs
                                .GetQueryable()
                                .Include(gs => gs.PurchaseGRN)
                                .Include(gs => gs.PurchPoSub)
                                .Where(gs =>
                                    gs.PurchaseGRN != null &&
                                    gs.PurchPoSub != null &&
                                    gs.PurchaseGRN.CreatedDate.HasValue &&
                                    gs.PurchaseGRN.CreatedDate.Value >= from &&
                                    gs.PurchaseGRN.CreatedDate.Value < to &&
                                    gs.PurchaseGRN.VendorCode == vendorCode &&
                                    gs.PurchPoSub.DueDate >= gs.PurchaseGRN.GRNDate)
                                .GroupBy(gs => gs.PurchaseGRN!.CreatedDate!.Value.Date)
                                .Select(g => new ChartDataDto
                                {
                                    Date = g.Key,
                                    Value = g.Sum(x => x.Qty)
                                })
                                .ToListAsync();

                        TotalY3 = (double)y3.Sum(x => x.Value);


                        y4 = await _unitOfWork.PurchaseGRNSubs
                                .GetQueryable()
                                .Include(gs => gs.PurchaseGRN)
                                .Include(gs => gs.PurchPoSub)
                                .Where(gs =>
                                    gs.PurchaseGRN != null &&
                                    gs.PurchPoSub != null &&
                                    gs.PurchaseGRN.CreatedDate.HasValue &&
                                    gs.PurchaseGRN.CreatedDate.Value >= from &&
                                    gs.PurchaseGRN.CreatedDate.Value < to &&
                                    gs.PurchaseGRN.VendorCode == vendorCode &&
                                    gs.PurchPoSub.DueDate < gs.PurchaseGRN.GRNDate)
                                .GroupBy(gs => gs.PurchaseGRN!.CreatedDate!.Value.Date)
                                .Select(g => new ChartDataDto
                                {
                                    Date = g.Key,
                                    Value = g.Sum(x => x.Qty)
                                })
                                .ToListAsync();
                        break;
                    case "Total Purchase":
                        // 3. Total Purchase
                        y1 = await _unitOfWork.PurchPos
                           .GetQueryable()
                           .Where(p =>
                               p.CreatedDate.HasValue &&
                               p.CreatedDate.Value >= from &&
                               p.CreatedDate.Value < to &&
                               p.VendorCode == vendorCode)
                           .Select(p => new ChartDataDto
                           {
                               Date = p.CreatedDate!.Value,
                               Value = p.GrandTotal
                           })
                           .ToListAsync();

                        TotalY1 = (double)y1.Sum(x => x.Value);

                        break;

                    case "OTD":

                        // Total Committed Quantity by Due Date
                        var totalcommittqty = await _unitOfWork.PurchPos
                            .GetQueryable()
                            .Where(p => p.VendorCode == vendorCode)
                            .SelectMany(p => p.PurchPoSubs
                                .Where(x =>
                                    x.DueDate >= from &&
                                    x.DueDate < to)
                                .Select(x => new ChartDataDto
                                {
                                    Date = x.DueDate.Date,
                                    Value = x.Qty
                                }))
                            .GroupBy(x => x.Date)
                            .Select(g => new ChartDataDto
                            {
                                Date = g.Key,
                                Value = g.Sum(x => x.Value)
                            })
                            .OrderBy(x => x.Date)
                            .ToListAsync();


                        // Total On-Time Quantity by GRN Date
                        var totalOntimeQty = await _unitOfWork.PurchaseGRNSubs
                            .GetQueryable()
                            .Include(gs => gs.PurchaseGRN)
                            .Include(gs => gs.PurchPoSub)
                            .Where(gs =>
                                gs.PurchaseGRN != null &&
                                gs.PurchPoSub != null &&
                                gs.PurchaseGRN.CreatedDate.HasValue &&
                                gs.PurchaseGRN.CreatedDate.Value >= from &&
                                gs.PurchaseGRN.CreatedDate.Value < to &&
                                gs.PurchaseGRN.VendorCode == vendorCode &&
                                gs.PurchPoSub.DueDate >= gs.PurchaseGRN.GRNDate)
                            .GroupBy(gs => gs.PurchaseGRN!.CreatedDate!.Value.Date)
                            .Select(g => new ChartDataDto
                            {
                                Date = g.Key,
                                Value = g.Sum(x => x.Qty)
                            })
                            .OrderBy(x => x.Date)
                            .ToListAsync();


                        // Calculate OTD %
                        y1 = totalcommittqty
                            .Select(committed =>
                            {
                                var ontimeQty = totalOntimeQty
                                    .Where(x => x.Date.Date == committed.Date.Date)
                                    .Sum(x => x.Value);

                                var otd = committed.Value > 0
                                    ? (ontimeQty / committed.Value) * 100m
                                    : 0m;

                                return new ChartDataDto
                                {
                                    Date = committed.Date.Date,
                                    Value = Math.Round(otd, 2)
                                };
                            })
                            .OrderBy(x => x.Date)
                            .ToList();
                        TotalY1 = (double)y1.Sum(x => x.Value);

                        break;
                    case "Rej & Rew Qty":

                        var purchaseRejectQty = await _unitOfWork.PurchaseSCNs
                            .GetQueryable()
                            .Where(p =>
                                p.CreatedDate.HasValue &&
                                p.CreatedDate.Value >= from &&
                                p.CreatedDate.Value < to &&
                                p.VendorCode == vendorCode)
                            .SelectMany(p => p.PurchaseSCNSubs
                                .Where(x => x.RejectQty > 0)
                                .Select(x => new ChartDataDto
                                {
                                    Date = p.CreatedDate.Value.Date,
                                    Value = x.RejectQty
                                }))
                            .GroupBy(x => x.Date)
                            .Select(g => new ChartDataDto
                            {
                                Date = g.Key,
                                Value = g.Sum(x => x.Value)
                            })
                            .OrderBy(x => x.Date)
                            .ToListAsync();



                        


                        y1 = purchaseRejectQty
                            //.Concat(subConRejectQty)
                            .GroupBy(x => x.Date)
                            .Select(g => new ChartDataDto
                            {
                                Date = g.Key,
                                Value = g.Sum(x => x.Value)
                            })
                            .OrderBy(x => x.Date)
                            .ToList();
                        TotalY1 = (double)y1.Sum(x => x.Value);

                        var purchaseReworkQty = await _unitOfWork.PurchaseSCNs
                            .GetQueryable()
                            .Where(p =>
                                p.CreatedDate.HasValue &&
                                p.CreatedDate.Value >= from &&
                                p.CreatedDate.Value < to &&
                                p.VendorCode == vendorCode)
                            .SelectMany(p => p.PurchaseSCNSubs
                                .Where(x => x.ReworkQty > 0)
                                .Select(x => new ChartDataDto
                                {
                                    Date = p.CreatedDate.Value.Date,
                                    Value = x.ReworkQty
                                }))
                            .GroupBy(x => x.Date)
                            .Select(g => new ChartDataDto
                            {
                                Date = g.Key,
                                Value = g.Sum(x => x.Value)
                            })
                            .OrderBy(x => x.Date)
                            .ToListAsync();


                        


                        // =========================================================
                        // 6. Combine Purchase SCN + SubCon Rework
                        // =========================================================
                        y2 = purchaseReworkQty
                            //.Concat(subConReworkQty)
                            .GroupBy(x => x.Date)
                            .Select(g => new ChartDataDto
                            {
                                Date = g.Key,
                                Value = g.Sum(x => x.Value)
                            })
                            .OrderBy(x => x.Date)
                            .ToList();
                        TotalY2 = (double)y2.Sum(x => x.Value);
                        break;
                    case "Rej & Rew %":
                        var purchaseReject = await _unitOfWork.PurchaseSCNs
                           .GetQueryable()
                           .Where(p =>
                               p.CreatedDate.HasValue &&
                               p.CreatedDate.Value >= from &&
                               p.CreatedDate.Value < to &&
                               p.VendorCode == vendorCode)
                           .SelectMany(p => p.PurchaseSCNSubs
                               .Where(x => x.RejectQty > 0)
                               .Select(x => new ChartDataDto
                               {
                                   Date = p.CreatedDate.Value.Date,
                                   Value = x.RejectQty
                               }))
                           .GroupBy(x => x.Date)
                           .Select(g => new ChartDataDto
                           {
                               Date = g.Key,
                               Value = g.Sum(x => x.Value)
                           })
                           .OrderBy(x => x.Date)
                           .ToListAsync();



                        


                        var rejectQty = purchaseReject
                                //.Concat(subConReject)
                                .GroupBy(x => x.Date)
                                .Select(g => new ChartDataDto
                                {
                                    Date = g.Key,
                                    Value = g.Sum(x => x.Value)
                                })
                                .OrderBy(x => x.Date)
                                .ToList();





                        var purchaseRework = await _unitOfWork.PurchaseSCNs
                            .GetQueryable()
                            .Where(p =>
                                p.CreatedDate.HasValue &&
                                p.CreatedDate.Value >= from &&
                                p.CreatedDate.Value < to &&
                                p.VendorCode == vendorCode)
                            .SelectMany(p => p.PurchaseSCNSubs
                                .Where(x => x.ReworkQty > 0)
                                .Select(x => new ChartDataDto
                                {
                                    Date = p.CreatedDate.Value.Date,
                                    Value = x.ReworkQty
                                }))
                            .GroupBy(x => x.Date)
                            .Select(g => new ChartDataDto
                            {
                                Date = g.Key,
                                Value = g.Sum(x => x.Value)
                            })
                            .OrderBy(x => x.Date)
                            .ToListAsync();



                        var reworkQty = purchaseRework
                           //.Concat(subConRework)
                           .GroupBy(x => x.Date)
                           .Select(g => new ChartDataDto
                           {
                               Date = g.Key,
                               Value = g.Sum(x => x.Value)
                           })
                           .OrderBy(x => x.Date)
                           .ToList();




                        var totalPurchaseQty = await _unitOfWork.PurchaseSCNs
                              .GetQueryable()
                              .Where(p =>
                                  p.CreatedDate.HasValue &&
                                  p.CreatedDate.Value >= from &&
                                  p.CreatedDate.Value < to &&
                                  p.VendorCode == vendorCode)
                              .SelectMany(p => p.PurchaseSCNSubs
                                  .Select(x => new ChartDataDto
                                  {
                                      Date = p.CreatedDate.Value.Date,
                                      Value = x.AcceptQty + x.RejectQty + x.ReworkQty
                                  }))
                              .GroupBy(x => x.Date)
                              .Select(g => new ChartDataDto
                              {
                                  Date = g.Key,
                                  Value = g.Sum(x => x.Value)
                              })
                              .ToListAsync();



                        

                        var totalQty = totalPurchaseQty
                           //.Concat(totalSubConQty)
                           .GroupBy(x => x.Date)
                           .Select(g => new ChartDataDto
                           {
                               Date = g.Key,
                               Value = g.Sum(x => x.Value)
                           })
                           .OrderBy(x => x.Date)
                           .ToList();

                        y1 = totalQty
                           .Select(x =>
                           {
                               var reject = rejectQty
                                   .FirstOrDefault(r => r.Date == x.Date)?.Value ?? 0;

                               var rejectPer = x.Value > 0
                                   ? (reject / x.Value) * 100m
                                   : 0m;

                               return new ChartDataDto
                               {
                                   Date = x.Date,
                                   Value = Math.Round(rejectPer, 2)
                               };
                           })
                           .OrderBy(x => x.Date)
                           .ToList();

                        TotalY1 = (double)y1.Sum(x => x.Value);
                        y2 = totalQty
                           .Select(x =>
                           {
                               var rework = reworkQty
                                   .FirstOrDefault(r => r.Date == x.Date)?.Value ?? 0;

                               var reworkPer = x.Value > 0
                                   ? (rework / x.Value) * 100m
                                   : 0m;

                               return new ChartDataDto
                               {
                                   Date = x.Date,
                                   Value = Math.Round(reworkPer, 2)
                               };
                           })
                           .OrderBy(x => x.Date)
                           .ToList();
                        TotalY2 = (double)y2.Sum(x => x.Value);

                        break;

                    default:
                        break;
                }



                var slots = BuildSlots(from, to, filter.GroupBy);

                string GetSlotKey(DateTime dt) => filter.GroupBy switch
                {
                    "Hour" => $"{dt:yyyy-MM-dd} {dt.Hour:00}",
                    "Day" => dt.ToString("ddd"),
                    "Week" => $"W{GetWeekNumber(dt, from)}",
                    "Month" => dt.ToString("MMM"),
                    _ => dt.Date.ToString("yyyy-MM-dd")
                };

                List<ChartPointDto> BuildSeries(
                    IEnumerable<ChartDataDto> source)
                {
                    var grouped = source
                        .GroupBy(x => GetSlotKey(x.Date))
                        .ToDictionary(
                            g => g.Key,
                            g => g.Sum(x => x.Value));

                    return slots
                        .Select(slot => new ChartPointDto
                        {
                            Label = slot.Label,
                            Value = grouped.TryGetValue(
                                slot.Key,
                                out var value)
                                ? value
                                : 0m
                        })
                        .ToList();
                }


                List<ChartSeriesDto> salesTrend = new();

                switch (tab)
                {
                    case "Total Line Item":
                        salesTrend = new List<ChartSeriesDto>
                 {
                    new ChartSeriesDto { Name = "Sum of Total Line Items :" +TotalY1, Data = BuildSeries(y1)},
                    new ChartSeriesDto { Name = "Sum of Committed Line Items :" +TotalY2, Data = BuildSeries(y2) },
                    new ChartSeriesDto { Name = "Sum of On-Time Line Items :" +TotalY3, Data = BuildSeries(y3) },
                    new ChartSeriesDto { Name = "Sum of Overdue Line Items :" +TotalY4, Data = BuildSeries(y4) }
                  };
                        break;
                    case "Total Qty":
                        salesTrend = new List<ChartSeriesDto>
                 {
                    new ChartSeriesDto { Name = "Sum of Total Qty :" +TotalY1, Data = BuildSeries(y1)},
                    new ChartSeriesDto { Name = "Sum of Committed Qty :" +TotalY2, Data = BuildSeries(y2) },
                    new ChartSeriesDto { Name = "Sum of On-Time Qty :" +TotalY3, Data = BuildSeries(y3) },
                    new ChartSeriesDto { Name = "Sum of Overdue Qty :" +TotalY4, Data = BuildSeries(y4) }
                 };
                        break;
                    case "Total Purchase":
                        salesTrend = new List<ChartSeriesDto>
                 {
                   new ChartSeriesDto { Name = "Sum of Total Purchase :" +TotalY1, Data = BuildSeries(y1)}
                 };
                        break;

                    case "OTD":
                        salesTrend = new List<ChartSeriesDto>
                 { new ChartSeriesDto {Name = "OTD % :" +TotalY1+"%",Data = BuildSeries(y1)}
                 };
                        break;

                    case "Rej & Rew Qty":
                        salesTrend = new List<ChartSeriesDto>
                 {
                     new ChartSeriesDto { Name = "Sum of Total Rejection Qty :"+TotalY1, Data = BuildSeries(y1)},
                     new ChartSeriesDto { Name = "Sum of Total Rework Qty :"+TotalY2, Data = BuildSeries(y2) }
                 };
                        break;
                    case "Rej & Rew %":
                        salesTrend = new List<ChartSeriesDto>
                 {
                     new ChartSeriesDto { Name = "Rejection % :" +TotalY1+"%", Data = BuildSeries(y1)},
                     new ChartSeriesDto { Name = "Rework % :" +TotalY2+"%", Data = BuildSeries(y2) }
                  };

                        break;

                    default:
                        salesTrend = new List<ChartSeriesDto>();
                        break;

                }

                return new OverviewDto
                {
                    SalesTrend = salesTrend
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex,
                    "Error occurred while loading dashboard overview.");

                return new OverviewDto
                {
                    SalesTrend = new List<ChartSeriesDto>()
                };
            }
        }
        #endregion OVERVIEW TAB

        private static List<(string Key, string Label)> BuildSlots(
           DateTime from, DateTime to, string groupBy)
        {
            var slots = new List<(string Key, string Label)>();

            switch (groupBy)
            {
                case "Hour":
                    // 24 hours of the selected day (or starting day for multi-day)
                    for (int h = 0; h < 24; h++)
                    {
                        var dt = from.AddHours(h);
                        var key = $"{from:yyyy-MM-dd} {h:00}";
                        var lbl = dt.ToString("hh tt", CultureInfo.InvariantCulture); // 12 AM … 11 PM
                        slots.Add((key, lbl));
                    }
                    break;

                case "Day":
                    // One slot per distinct day-of-week in the range (Mon, Tue, …)
                    var daysSeen = new HashSet<string>();
                    for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
                    {
                        var key = d.ToString("ddd");
                        if (daysSeen.Add(key))
                            slots.Add((key, key)); // Label = "Mon", "Tue" …
                    }
                    break;

                case "Week":
                    // Week 1 = days 0-6 from 'from', Week 2 = days 7-13, …
                    var weekStart = from.Date;
                    int wNum = 1;
                    while (weekStart <= to.Date)
                    {
                        slots.Add(($"W{wNum}", $"Week {wNum}"));
                        weekStart = weekStart.AddDays(7);
                        wNum++;
                    }
                    break;

                case "Month":
                    // One slot per calendar month in the range
                    var month = new DateTime(from.Year, from.Month, 1);
                    while (month <= to)
                    {
                        var key = month.ToString("MMM");
                        slots.Add((key, key)); // Label = "Jan", "Feb" …
                        month = month.AddMonths(1);
                    }
                    break;

                default:
                    // Daily fallback — "01 May", "02 May" …
                    for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
                        slots.Add((d.ToString("yyyy-MM-dd"), d.ToString("dd MMM")));
                    break;
            }

            return slots;
        }

        private static int GetWeekNumber(DateTime dt, DateTime from)
           => (int)Math.Floor((dt.Date - from.Date).TotalDays / 7) + 1;
    }
}
