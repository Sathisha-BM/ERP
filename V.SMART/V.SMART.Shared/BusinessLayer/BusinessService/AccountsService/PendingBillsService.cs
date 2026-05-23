using DocumentFormat.OpenXml.Presentation;
using FastReport;
using Microsoft.Data.SqlClient;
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
using V.SMART.Shared.ViewModels.ReportViewModel.TrakReportsViewModel.LabourTrackViewModel;


namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.TrackReportService
{
    public class PendingBillsService : IPendingBillsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IReportExecutor _report;


        public PendingBillsService(
            IUnitOfWork unitOfWork,
            ICommonService commonService,
            CurrentUserService userService,
            ILoggingService logs,
            IReportExecutor report)
        {
            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _report = report;

        }

        public async Task<List<PendingBillVM>> GetPendingBills(string? billType,DateTime? fromDate,DateTime? toDate)
        {
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@BillType", billType ?? (object)DBNull.Value),
                    new SqlParameter("@FromDate", fromDate ?? (object)DBNull.Value),
                    new SqlParameter("@ToDate", toDate ?? (object)DBNull.Value)
                };

                var result = await _report.ExecuteAsync<PendingBillVM>(
                    "SP_BillPending",
                    parameters
                );

                return result ?? new List<PendingBillVM>();
            }
            catch (Exception ex)
            {
                _logs.LogDeveloperError(
                    ex,
                    "Error executing stored procedure SP_BillPending"
                );

                return new List<PendingBillVM>();
            }
        }

        //public async Task<List<PendingBillVM>> GetPendingCustomers(List<PendingBillVM> allData)
        //{
        //    try
        //    {
        //        if (allData == null || !allData.Any())
        //            return new List<PendingBillVM>();

        //        var customers = allData
        //            .Where(x => x.BillType == "Sales" && x.Balance > 0)
        //            .GroupBy(x => new { x.CustId, x.CustomerName })
        //            .Select(g => new PendingBillVM
        //            {
        //                CustId = g.Key.CustId,
        //                CustomerName = g.Key.CustomerName
        //            })
        //            .OrderBy(x => x.CustomerName)
        //            .ToList();

        //        return await Task.FromResult(customers);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public async Task<List<CustomerVM>> GetPendingCustomers(string docType)
        //{
        //    try
        //    {
        //        List<CustomerVM> customers = new List<CustomerVM>();

        //        if (docType == "Sales")
        //        {
        //            customers = (await _unitOfWork.MfgInvs.GetAllAsync())
        //                .Where(i =>
        //                    i.Balance > 0 &&
        //                    i.Customer != null
        //                )
        //                .GroupBy(i => new
        //                {
        //                    i.CustId,
        //                    CustName = i.Customer.CustName
        //                })
        //                .Select(g => new CustomerVM
        //                {
        //                    CustId = g.Key.CustId ?? 0,
        //                    CustName = g.Key.CustName
        //                })
        //                .OrderBy(x => x.CustName)
        //                .ToList();
        //        }
        //        else if (docType == "Labour")
        //        {
        //            customers = (await _unitOfWork.LabInvs.GetAllAsync())
        //                .Where(i =>
        //                    i.Balance > 0 &&
        //                    i.Customer != null
        //                )
        //                .GroupBy(i => new
        //                {
        //                    i.CustId,
        //                    CustName = i.Customer.CustName
        //                })
        //                .Select(g => new CustomerVM
        //                {
        //                    CustId = g.Key.CustId ?? 0,
        //                    CustName = g.Key.CustName
        //                })
        //                .OrderBy(x => x.CustName)
        //                .ToList();
        //        }

        //        return customers;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //    public async Task<List<PendingBillVM>> GetPendingBills(
        // DateTime? fromDate,
        //DateTime? toDate,
        //List<PendingBillVM> allData,
        //int? customerId)
        //    {
        //        try
        //        {


        //            if (allData == null || !allData.Any())
        //                return new List<PendingBillVM>();

        //            // Apply customer filter if selected
        //            if (customerId.HasValue)
        //            {
        //                allData = allData
        //                    .Where(x => x.CustId == customerId.Value)
        //                    .ToList();
        //            }

        //            // Only pending sales bills
        //            var result = allData
        //                .Where(x => x.BillType == "Sales" && x.Balance > 0)
        //                .OrderByDescending(x => x.InvDate)
        //                .ToList();

        //            return result;
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //    }

    //    public async Task<List<PendingBillVM>> GetPendingBills(
    //DateTime? fromDate,
    //DateTime? toDate,
    //List<PendingBillVM> allData,
    //int? customerId)
    //    {
    //        try
    //        {
    //            if (allData == null || !allData.Any())
    //                return new List<PendingBillVM>();

    //            // Apply customer filter if selected
    //            if (customerId.HasValue)
    //            {
    //                allData = allData
    //                    .Where(x => x.CustId == customerId.Value)
    //                    .ToList();
    //            }

    //            // Only pending Sales + Labour bills
    //            var result = allData
    //                .Where(x =>
    //                    (x.BillType == "Sales" || x.BillType == "Labour")
    //                    && x.Balance > 0
    //                )
    //                .OrderByDescending(x => x.InvDate)
    //                .ToList();

    //            return result;
    //        }
    //        catch (Exception)
    //        {
    //            throw;
    //        }
    //    }
    }
}


