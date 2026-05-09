using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IDashboardService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.DashboadrViewModel;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;

namespace V.SMART.Shared.BusinessLayer.BusinessService.DashboardService
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public DashboardService(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<DashBordSummaryVM> GetSummaryAsync()
        {
            var result = new DashBordSummaryVM();

            // =====================================================
            // CUSTOMER SECTION
            // =====================================================
            result.TotalCustomers = await _unitOfWork.Customers
                .GetQueryable()
                .CountAsync();

            result.ActiveCustomers = await _unitOfWork.Customers
                .GetQueryable()
                .CountAsync(x => !x.Inactive);

            result.InActiveCustomers = await _unitOfWork.Customers
                .GetQueryable()
                .CountAsync(x => x.Inactive);

            result.LastCustomers = await _unitOfWork.Customers
                .GetQueryable()
                .OrderByDescending(x => x.CustId)
                .Take(5)
                .Select(x => new CustomerVM
                {
                    CustName = x.CustName,
                    CustAddr = x.CustAddr
                })
                .ToListAsync();


            // =====================================================
            // VENDOR SECTION
            // =====================================================
            result.TotalVendors = await _unitOfWork.Vendors
                .GetQueryable()
                .CountAsync();

            result.ActiveVendors = await _unitOfWork.Vendors
                .GetQueryable()
                .CountAsync(x => !x.Inactive);

            result.InActiveVendors = await _unitOfWork.Vendors
                .GetQueryable()
                .CountAsync(x => x.Inactive);

            result.LastVendors = await _unitOfWork.Vendors
                .GetQueryable()
                .OrderByDescending(x => x.VendorCode)
                .Take(5)
                .Select(x => new VendorVM
                {
                    VendorName = x.VendorName,
                    VendorAddress = x.VendorAddress
                })
                .ToListAsync();


            // =====================================================
            // ITEM SECTION
            // =====================================================
            result.TotalItems = await _unitOfWork.ItemRepositories
                .GetQueryable()
                .CountAsync();

            result.ActiveItems = await _unitOfWork.ItemRepositories
                .GetQueryable()
                .CountAsync(x => !x.Hide);

            result.InActiveItems = await _unitOfWork.ItemRepositories
                .GetQueryable()
                .CountAsync(x => x.Hide);

            result.LastItems = await _unitOfWork.ItemRepositories
                .GetQueryable()
                .OrderByDescending(x => x.ItemId)
                .Take(5)
                .Select(x => new ItemVM
                {
                    ItemCode = x.ItemCode,
                    ItemName = x.ItemName
                })
                .ToListAsync();


            // =====================================================
            // SALES THIS MONTH
            // =====================================================
            //var firstDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            //var lastDay = firstDay.AddMonths(1).AddDays(-1);

            //result.SalesThisMonth = await _unitOfWork.SalesInvoices
            //    .GetQueryable()
            //    .Where(x => x.InvoiceDate >= firstDay && x.InvoiceDate <= lastDay)
            //    .SumAsync(x => (decimal?)x.NetAmount) ?? 0;

            //result.PurchaseThisMonth = await _unitOfWork.PurchaseInvoices
            //    .GetQueryable()
            //    .Where(x => x.InvoiceDate >= firstDay && x.InvoiceDate <= lastDay)
            //    .SumAsync(x => (decimal?)x.NetAmount) ?? 0;


            // =====================================================
            // OTHER KPI
            // =====================================================
            //result.PendingOrders = await _unitOfWork.SalesOrders
            //    .GetQueryable()
            //    .CountAsync(x => x.Status == "Pending");

            //result.LowStockItems = await _unitOfWork.Items
            //    .GetQueryable()
            //    .CountAsync(x => x.CurrentStock <= x.MinStock);

            return result;
        }



    }
}
