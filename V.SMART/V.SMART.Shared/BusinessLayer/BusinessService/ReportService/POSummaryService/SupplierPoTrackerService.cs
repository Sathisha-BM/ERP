using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.IProductionSummaryService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels.ReportViewModel.ProductionSummaryVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.ProductionSummaryService
{
	public  class SupplierPoTrackerService : ISupplierPoTrackerService
	{

		private readonly IReportExecutor _report;
		private readonly ICommonService _commonService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILoggingService _logs;

		public SupplierPoTrackerService(IReportExecutor report, ICommonService commonService, IUnitOfWork unitOfWork, ILoggingService logs)
		{
			_report = report;
			_commonService = commonService;
			_unitOfWork = unitOfWork;
			_logs = logs;

		}

		public async Task<List<Dictionary<string, object>>> GetLineItemDetails(string poids, string vendorName)
		
		{
			if (string.IsNullOrWhiteSpace(poids))
				return new List<Dictionary<string, object>>();

			var poIds = poids
	.Split(',')
	.Select(x => x.Trim().Trim('\''))
	.Where(x => int.TryParse(x, out _))
	.Select(int.Parse)
	.Distinct()
	.ToList();

			if (!poIds.Any())
				return new List<Dictionary<string, object>>();

			var vendorCode = await _unitOfWork.Vendors
				.GetQueryable()
				.Where(v => v.VendorName == vendorName)
				.Select(v => v.VendorCode)
				.FirstOrDefaultAsync();

			if (vendorCode == 0)
				return new List<Dictionary<string, object>>();

			var records = await (
				from p in _unitOfWork.PurchPos.GetQueryable()

				join ps in _unitOfWork.PurchPoSubs.GetQueryable()
					on p.PoId equals ps.PoId

				join v in _unitOfWork.Vendors.GetQueryable()
					on p.VendorCode equals v.VendorCode

				join i in _unitOfWork.ItemRepositories.GetQueryable()
					on ps.ItemId equals i.ItemId

				join mps in _unitOfWork.MfgPoSubs.GetQueryable()
					on ps.ItemId equals mps.ItemId

				where poIds.Contains(p.PoId)
					  && p.VendorCode == vendorCode
					  && mps.BalQty > 0
					  && p.PoTally == false
					  && ps.BalQty > 0

				orderby p.PODate, p.PONo, ps.ItemId

				select new
				{
					p.PoId,
					v.VendorName,
					i.ItemCode,
					i.ItemName,
					PONo = p.PONo + (p.Suffix ?? ""),
					p.PODate,
					ps.Qty,
					ps.UnitPrice,
					Amount = ps.Qty * ps.UnitPrice,
					p.TotalTaxable,
					p.CreatedBy,
					p.CreatedDate,
					Authorised = p.Authorized,
					p.PurchORSubCon
				}
			).ToListAsync();

			return records.Select((x, index) => new Dictionary<string, object>
			{
				["SrNo"] = index + 1,
				["Vendor Name"] = x.VendorName,
				["Item Code"] = x.ItemCode,
				["Item Name"] = x.ItemName,
				["PONo"] = x.PONo,
				["PODate"] = x.PODate,
				["Qty"] = x.Qty,
				["Rate"] = x.UnitPrice,
				["Amount"] = x.Amount,
				["Purchase Value"] = x.TotalTaxable,
				["Created By"] = x.CreatedBy,
				["Created Date"] = x.CreatedDate,
				["Authorised"] = x.Authorised,
				["Is Purch"] = x.PurchORSubCon
			}).ToList();
		}

		public async  Task<List<SupplierPoTrackerVM>> GetSupplierTrack()
		{

			//var result = await _report.ExecuteAsync<PotrackerVM>("SP_POTraker");


			var result = await _report.ExecuteAsync<SupplierPoTrackerVM>("SP_SupplierTracker");

			return result.ToList();
			//return result ?? new List<SupplierPoTrackerVM>();
		}
		public async Task<List<Dictionary<string, object>>> GetVendorDetails(string vendorname)
		{
			try
			{
				// =========================================================
				// 1. Pending Projects
				// =========================================================
				var pendingProjects =
					from mpo in _unitOfWork.MfgPos.GetQueryable()

					join mposub in _unitOfWork.MfgPoSubs.GetQueryable()
						on mpo.PoId equals mposub.PoId

					where !mpo.PoCancl

					group mposub by new
					{
						mpo.PoId,
						mpo.PONo
					}
					into g

					where g.Sum(x => x.BalQty) > 0

					select new
					{
						PoId = g.Key.PoId,
						PONo = g.Key.PONo
					};


				// =========================================================
				// 2. Vendor Items
				// =========================================================
				var vendorItems =
					from pp in pendingProjects

					join mposub in _unitOfWork.MfgPoSubs.GetQueryable()
						on pp.PoId equals mposub.PoId

					join qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
						on mposub.ItemId equals qs.ItemId

					join q in _unitOfWork.MfgQuotes.GetQueryable()
						on qs.QuoteId equals q.QuoteId

					join pos in _unitOfWork.PurchPoSubs.GetQueryable()
						on qs.ItemId equals pos.ItemId

					join po in _unitOfWork.PurchPos.GetQueryable()
						on pos.PoId equals po.PoId

					join v in _unitOfWork.Vendors.GetQueryable()
						on po.VendorCode equals v.VendorCode

					where mposub.BalQty > 0
					   && !po.PoCancl
					   && !pos.ItemCancel
					   && !po.PoTally
					   && pos.BalQty > 0
					   && v.VendorName == vendorname

					select new
					{
						VendorName = v.VendorName,
						ItemId = mposub.ItemId,
						BalQty = mposub.BalQty,
						ProjectNo = q.MainRemark,
						PurchasePONo = po.PONo,
						PurchasePOId = po.PoId,
						Suffix = po.Suffix
					};


				// =========================================================
				// 3. Execute query
				// =========================================================
				var vendorData = vendorItems.ToList();


				// =========================================================
				// 4. Group and create final result
				// =========================================================
				var result = vendorData
					.GroupBy(x => new
					{
						x.VendorName,
						x.ProjectNo
					})
					.Where(g => g.Sum(x => x.BalQty) > 0)
					.OrderBy(g => g.Key.ProjectNo)
					.Select((g, index) => new Dictionary<string, object>
					{
						// ROW_NUMBER()
						["slno"] = index + 1,

						// Vendor Name
						["Vendor Name"] =
							g.Key.VendorName ?? "",

						// Project No
						["Project No"] =
							g.Key.ProjectNo ?? "",

						// Purchase PO Nos
						["Purchase PO Nos"] =
							string.Join(
								", ",
								g.Select(x => $"{x.PurchasePONo}{x.Suffix}")
								 .Where(x => !string.IsNullOrEmpty(x))
								 .Distinct()
								 .Select(x => $"'{x}'")
							),


						["Purchase PO Ids"] =
							string.Join(
								", ",
								g.Select(x => x.PurchasePOId)
								 .Where(x => x != null)
								 .Distinct()
								 .Select(x => $"'{x}'")
							),
						// COUNT(DISTINCT ItemId)
						["No Of Line Items"] =
							g.Select(x => x.ItemId)
							 .Distinct()
							 .Count(),

						// SUM(BalQty)
						["Total Quantity"] =
							g.Sum(x => x.BalQty)
					})
					.ToList();


				return result;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public async Task<List<Dictionary<string, object>>> GetVendorDetailsOfTotalNoOfLineItems(string vendorNames)
		{
			try
			{
				// 1. Pending Projects
				var pendingProjects =
					from mpo in _unitOfWork.MfgPos.GetQueryable()
					join mposub in _unitOfWork.MfgPoSubs.GetQueryable()
						on mpo.PoId equals mposub.PoId
					where !mpo.PoCancl
					group mposub by new
					{
						mpo.PoId,
						mpo.PONo
					}
					into g
					where g.Sum(x => x.BalQty) > 0
					select new
					{
						PoId = g.Key.PoId,
						PONo = g.Key.PONo
					};

				// 2. Vendor Items
				var vendorItems =
					from pp in pendingProjects

					join mposub in _unitOfWork.MfgPoSubs.GetQueryable()
						on pp.PoId equals mposub.PoId

					join qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
						on mposub.ItemId equals qs.ItemId into qsGroup
					from qs in qsGroup.DefaultIfEmpty()

					join q in _unitOfWork.MfgQuotes.GetQueryable()
						on qs.QuoteId equals q.QuoteId into qGroup
					from q in qGroup.DefaultIfEmpty()

					join pos in _unitOfWork.PurchPoSubs.GetQueryable()
						on qs.ItemId equals pos.ItemId into posGroup
					from pos in posGroup.DefaultIfEmpty()

					join po in _unitOfWork.PurchPos.GetQueryable()
						on pos.PoId equals po.PoId into poGroup
					from po in poGroup.DefaultIfEmpty()

					join v in _unitOfWork.Vendors.GetQueryable()
						on po.VendorCode equals v.VendorCode into vGroup
					from v in vGroup.DefaultIfEmpty()

					join i in _unitOfWork.ItemRepositories.GetQueryable()
						on mposub.ItemId equals i.ItemId into iGroup
					from i in iGroup.DefaultIfEmpty()

					where v != null
					   && v.VendorName == vendorNames
					   && mposub.BalQty > 0
					   && (po == null || !po.PoCancl)
					   && (pos == null || !pos.ItemCancel)
					   && (po == null || !po.PoTally)
					   && (pos == null || pos.BalQty > 0)

					select new
					{
						VendorName = v.VendorName,
						ProjectNo = q.MainRemark,

						PurchasePONo = po.PONo,
						PurchasePODate = po.PODate,
						PurchORSubCon = po.PurchORSubCon,
						PoCancl = po.PoCancl,
						PoTally = po.PoTally,

						PurchaseBalQty = pos.BalQty,
						ItemwiseCancel = pos.ItemCancel,

						ItemId = mposub.ItemId,
						MfgBalQty = mposub.BalQty,

						ItemName = i.ItemName,
						ItemCode = i.ItemCode,

						FinalQty = pos.Qty,
						Rate = pos.UnitPrice,
						Amount = pos.Qty * pos.UnitPrice,

						PurchasePOId = po.PoId
					};

				var vendorData = await vendorItems.ToListAsync();

				// 3. Final result
				var result = vendorData
					.OrderBy(x => x.ProjectNo)
					.ThenBy(x => x.PurchasePONo)
					.Select((x, index) => new Dictionary<string, object>
					{
						["slno"] = index + 1,

						["Vendor Name"] =
							x.VendorName ?? "",

						["Project No"] =
							x.ProjectNo ?? "",

						["Purchase PO No"] =
							x.PurchasePONo ?? "",

						["Purchase PO Date"] =
							x.PurchasePODate,

						["Purch OR SubCon"] =
							x.PurchORSubCon,

						["PoCancl"] =
							x.PoCancl,

						["ItemwiseCancel"] =
							x.ItemwiseCancel,

						["ItemCode"] =
							x.ItemCode ?? "",

						["ItemName"] =
							x.ItemName ?? "",

						["Quantity"] =
							x.FinalQty,

						["Rate"] =
							x.Rate,

						["Amount"] =
							x.Amount,

						["Purchase PO Id"] =
							x.PurchasePOId
					})
					.ToList();

				return result;
			}
			catch (Exception)
			{
				throw;
			}
		}


        public async Task<List<Dictionary<string, object>>> GetRejectionAnalysis()
        {
            try
            {
                var vendorData = await (
                        from q in _unitOfWork.MfgQuotes.GetQueryable()
                        join qs in _unitOfWork.MfgQuoteSubs.GetQueryable()
                            on q.QuoteId equals qs.QuoteId

                        join ps in _unitOfWork.PurchPoSubs.GetQueryable()
                            on qs.ItemId equals ps.ItemId into psGroup
                        from ps in psGroup.DefaultIfEmpty()

                        join p in _unitOfWork.PurchPos.GetQueryable()
                            on ps.PoId equals p.PoId into pGroup
                        from p in pGroup.DefaultIfEmpty()

                        join v in _unitOfWork.Vendors.GetQueryable()
                            on p.VendorCode equals v.VendorCode into vGroup
                        from v in vGroup.DefaultIfEmpty()

                        join ds in _unitOfWork.SubConDCOutSubs.GetQueryable()
                            on qs.ItemId equals ds.ItemId into dsGroup
                        from ds in dsGroup.DefaultIfEmpty()

                        join d in _unitOfWork.SubConDCOuts.GetQueryable()
                            on ds.DcId equals d.DcId into dGroup
                        from d in dGroup.DefaultIfEmpty()

                        join v1 in _unitOfWork.Vendors.GetQueryable()
                            on d.VendorCode equals v1.VendorCode into v1Group
                        from v1 in v1Group.DefaultIfEmpty()

                        join mfs in _unitOfWork.MfgPoSubs.GetQueryable()
                            on qs.ItemId equals mfs.ItemId into mfsGroup
                        from mfs in mfsGroup.DefaultIfEmpty()

                        where mfs.BalQty > 0
                          && (ds.ProcessId == 6 || ds.ProcessId == 7)
                          && (
                                (p != null && p.PurchORSubCon)
                                || (ds != null && ds.DcId != null)
                             )

                        select new
                        {
                            VendorName = v.VendorName ?? v1.VendorName,
                            ProjectNo = q.MainRemark,
                            ItemId = qs.ItemId
                        }
                    ).ToListAsync();

                var validData = vendorData
                    .Where(x => !string.IsNullOrWhiteSpace(x.VendorName))
                    .ToList();

                var result = new List<Dictionary<string, object>>();

                var vendors = validData
                    .Select(x => x.VendorName)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                int slNo = 1;

                foreach (var vendorName in vendors)
                {
                    var vendorRows = validData
                        .Where(x => x.VendorName == vendorName)
                        .ToList();

                    var projectNos = vendorRows
                        .Select(x => x.ProjectNo)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct()
                        .ToList();

                    var dcNos = await (
                        from d in _unitOfWork.SubConDCOuts.GetQueryable()
                        join ds in _unitOfWork.SubConDCOutSubs.GetQueryable()
                            on d.DcId equals ds.DcId
                        join v in _unitOfWork.Vendors.GetQueryable()
                            on d.VendorCode equals v.VendorCode
                        join mfs in _unitOfWork.MfgPoSubs.GetQueryable()
                            on ds.ItemId equals mfs.ItemId

                        where v.VendorName == vendorName
                        && (ds.ProcessId == 5 || ds.ProcessId == 20)
                        && mfs.BalQty > 0

                        select d.DcNo
                    )
                    .Distinct()
                    .ToListAsync();

                    var poNos = await (
                        from p in _unitOfWork.PurchPos.GetQueryable()
                        join ps in _unitOfWork.PurchPoSubs.GetQueryable()
                            on p.PoId equals ps.PoId
                        join ds in _unitOfWork.SubConDCOutSubs.GetQueryable()
                            on ps.ItemId equals ds.ItemId
                        join v in _unitOfWork.Vendors.GetQueryable()
                            on p.VendorCode equals v.VendorCode
                        join mfs in _unitOfWork.MfgPoSubs.GetQueryable()
                            on ps.ItemId equals mfs.ItemId

                        where v.VendorName == vendorName
                          && (ds.ProcessId == 6 || ds.ProcessId == 7)
                          && p.PurchORSubCon
                          && mfs.BalQty > 0

                        select p.PONo
                    )
                    .Distinct()
                    .ToListAsync();

                    result.Add(new Dictionary<string, object>
                    {
                        ["SlNo"] = slNo++,
                        ["VendorName"] = vendorName,
                        ["DcNos"] = string.Join(", ", dcNos),
                        ["No Of Projects"] = projectNos.Count,
                        ["ProjectNos"] = string.Join(", ", projectNos),
                        ["PoNos"] = string.Join(", ", poNos)
                    });
                }

                return result;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
	
}

