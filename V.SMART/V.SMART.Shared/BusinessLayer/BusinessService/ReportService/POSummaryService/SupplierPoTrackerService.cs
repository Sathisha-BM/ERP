using DocumentFormat.OpenXml.InkML;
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
using V.SMART.Shared.ViewModels.DashboadrViewModel;
using V.SMART.Shared.ViewModels.ReportViewModel.ProductionSummaryVM;

namespace V.SMART.Shared.BusinessLayer.BusinessService.ReportService.ProductionSummaryService
{
	public class SupplierPoTrackerService : ISupplierPoTrackerService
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

		public async Task<List<SupplierPoTrackerVM>> GetSupplierTrack()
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


		public async Task<List<string>> GetMainRemarksAsync()
		{
			return await _unitOfWork.MfgQuotes.GetQueryable()
				 .Where(x => !string.IsNullOrEmpty(x.MainRemark))
					.Select(x => x.MainRemark)
					  .Distinct()
					.ToListAsync();
		}

		public async Task<IEnumerable<string>> GetMainRemarksAsyncByDate(DateTime? fromDate, DateTime? toDate)
		{
			if (!fromDate.HasValue || !toDate.HasValue)
				return Enumerable.Empty<string>();

			var from = fromDate.Value.Date;
			var to = toDate.Value.Date.AddDays(1);

			return await _unitOfWork.MfgQuotes
				.GetQueryable()
				.Where(x => x.QuoteDate >= from &&
							x.QuoteDate < to &&
							x.MainRemark != null)
				.Select(x => x.MainRemark!)
				.Distinct()
				.ToListAsync();
		}

		public async Task<IEnumerable<PurchaseValueChartVM>> GetPurchaseValueChartAsync(string mainRemark,DateTime fromDate,DateTime toDate)
		{
			var from = fromDate.Date;
			var to = toDate.Date.AddDays(1);

			var result = await _unitOfWork.PurchPos
				.GetQueryable()
				.Where(p =>
					p.PurchORSubCon == true)
				.Join(
					_unitOfWork.PurchPoSubs.GetQueryable(),
					p => p.PoId,
					ps => ps.PoId,
					(p, ps) => new
					{
						p,
						ps
					})
				.Join(
					_unitOfWork.MfgQuoteSubs.GetQueryable(),
					x => x.ps.ItemId,
					qs => qs.ItemId,
					(x, qs) => new
					{
						x.p,
						qs
					})
				.Join(
					_unitOfWork.MfgQuotes.GetQueryable(),
					x => x.qs.QuoteId,
					q => q.QuoteId,
					(x, q) => new
					{
						x.p,
						q
					})
				.Where(x =>
					x.q.MainRemark == mainRemark &&
					x.q.QuoteDate >= from &&
					x.q.QuoteDate < to)
				.Select(x => new
				{
					x.p.PoId,
					x.p.GrandTotal,
					x.q.QuoteDate
				})
				.Distinct()
				.GroupBy(x => new
				{
					x.QuoteDate.Year,
					x.QuoteDate.Month
				})
				.Select(g => new PurchaseValueChartVM
				{
					Year = g.Key.Year,
					Month = g.Key.Month,
					MonthName = new DateTime(
						g.Key.Year,
						g.Key.Month,
						1).ToString("MMM"),
					PurchaseValue = g.Sum(x => x.GrandTotal)
				})
				.OrderBy(x => x.Year)
				.ThenBy(x => x.Month)
				.ToListAsync();

			return result;
		}

		
		public async Task<IEnumerable<PurchaseValueChartVM>> GetAllPurchaseValueChartAsync(
		DateTime fromDate,
		DateTime toDate)
		{
			var from = fromDate.Date;
			var to = toDate.Date.AddDays(1);

			var result = await _unitOfWork.PurchPos
				.GetQueryable()
				.Where(p => p.PurchORSubCon == true)
				.Join(
					_unitOfWork.PurchPoSubs.GetQueryable(),
					p => p.PoId,
					ps => ps.PoId,
					(p, ps) => new
					{
						p,
						ps
					})
				.Join(
					_unitOfWork.MfgQuoteSubs.GetQueryable(),
					x => x.ps.ItemId,
					qs => qs.ItemId,
					(x, qs) => new
					{
						x.p,
						qs
					})
				.Join(
					_unitOfWork.MfgQuotes.GetQueryable(),
					x => x.qs.QuoteId,
					q => q.QuoteId,
					(x, q) => new
					{
						x.p,
						q
					})
				.Where(x =>
					x.q.QuoteDate >= from &&
					x.q.QuoteDate < to)
				.Select(x => new
				{
					MainRemark = x.q.MainRemark,
					PoId = x.p.PoId,
					QuoteDate = x.q.QuoteDate,
					GrandTotal = x.p.GrandTotal
				})
				.Distinct()
				.GroupBy(x => new
				{
					Year = x.QuoteDate.Year,
					Month = x.QuoteDate.Month
				})
				.Select(g => new PurchaseValueChartVM
				{
					Year = g.Key.Year,
					Month = g.Key.Month,

					MonthName = new DateTime(
						g.Key.Year,
						g.Key.Month,
						1)
						.ToString("MMMM"),

					PurchaseValue = g.Sum(x => x.GrandTotal)
				})
				.OrderBy(x => x.Year)
				.ThenBy(x => x.Month)
				.ToListAsync();

			return result;
		}



		public async Task<IEnumerable<ProjectDashboardChartVM>> GetProjectDashboardAsync(
			DateTime fromDate,
			DateTime toDate)
		{
			// ============================================================
			// DATE RANGE
			// ============================================================

			var from = new DateTime(
				fromDate.Year,
				fromDate.Month,
				1);

			var to = new DateTime(
				toDate.Year,
				toDate.Month,
				1)
				.AddMonths(1);


			// ============================================================
			// PROJECTS RELEASED - MONTH WISE
			// ============================================================

			var projectsReleased =
				await _unitOfWork.MfgQuotes
					.GetQueryable()
					.Where(q =>
						q.QuoteDate >= from &&
						q.QuoteDate < to)
					.GroupBy(q => new
					{
						q.QuoteDate.Year,
						q.QuoteDate.Month
					})
					.Select(g => new
					{
						Year = g.Key.Year,
						Month = g.Key.Month,

						Count = g
							.Select(x => x.QuoteId)
							.Distinct()
							.Count()
					})
					.ToListAsync();


			// ============================================================
			// PROJECTS USED IN PURCHASE PO - MONTH WISE
			//
			// MfgQuote
			//      ↓ QuoteId
			// MfgQuoteSub
			//      ↓ ItemId
			// PurchPoSub
			//      ↓ PoId
			// PurchPo
			//
			// Only Purchase PO:
			// PurchORSubCon = true
			// ============================================================

			var projectsUsed =
				await _unitOfWork.MfgQuotes
					.GetQueryable()

					// ----------------------------------------------------
					// MfgQuote date filter
					// ----------------------------------------------------

					.Where(q =>
						q.QuoteDate >= from &&
						q.QuoteDate < to)

					// ----------------------------------------------------
					// MfgQuote → MfgQuoteSub
					// ----------------------------------------------------

					.Join(
						_unitOfWork.MfgQuoteSubs.GetQueryable(),

						q => q.QuoteId,

						qs => qs.QuoteId,

						(q, qs) => new
						{
							q.QuoteId,
							q.QuoteDate,
							qs.ItemId
						})

					// ----------------------------------------------------
					// MfgQuoteSub → PurchPoSub
					// ----------------------------------------------------

					.Join(
						_unitOfWork.PurchPoSubs.GetQueryable(),

						x => x.ItemId,

						ps => ps.ItemId,

						(x, ps) => new
						{
							x.QuoteId,
							x.QuoteDate,
							ps.PoId
						})

					// ----------------------------------------------------
					// PurchPoSub → PurchPo
					// ----------------------------------------------------

					.Join(
						_unitOfWork.PurchPos.GetQueryable(),

						x => x.PoId,

						p => p.PoId,

						(x, p) => new
						{
							x.QuoteId,
							x.QuoteDate,

							PurchORSubCon = p.PurchORSubCon
						})

					// ----------------------------------------------------
					// ONLY PURCHASE PO
					//
					// PurchORSubCon is bool
					// true = Purchase
					// false = Subcontract
					// ----------------------------------------------------

					.Where(x => x.PurchORSubCon)

					// ----------------------------------------------------
					// GROUP BY YEAR + MONTH
					// ----------------------------------------------------

					.GroupBy(x => new
					{
						x.QuoteDate.Year,
						x.QuoteDate.Month
					})

					// ----------------------------------------------------
					// COUNT DISTINCT PROJECTS
					// ----------------------------------------------------

					.Select(g => new
					{
						Year = g.Key.Year,
						Month = g.Key.Month,

						Count = g
							.Select(x => x.QuoteId)
							.Distinct()
							.Count()
					})

					.ToListAsync();


			// ============================================================
			// BUILD COMPLETE MONTH-WISE RESULT
			//
			// This is important:
			//
			// If a month has no data, we still return that month
			// with value 0.
			// ============================================================

			var result =
				new List<ProjectDashboardChartVM>();


			var currentMonth = from;


			while (currentMonth < to)
			{
				// --------------------------------------------------------
				// Find released projects for current month
				// --------------------------------------------------------

				var released =
					projectsReleased
						.FirstOrDefault(x =>
							x.Year == currentMonth.Year &&
							x.Month == currentMonth.Month);


				// --------------------------------------------------------
				// Find projects used in Purchase PO for current month
				// --------------------------------------------------------

				var used =
					projectsUsed
						.FirstOrDefault(x =>
							x.Year == currentMonth.Year &&
							x.Month == currentMonth.Month);


				// --------------------------------------------------------
				// Add month to chart
				// --------------------------------------------------------

				result.Add(
					new ProjectDashboardChartVM
					{
						Category =
							currentMonth.ToString("MMM"),

						MonthName =
							currentMonth.ToString("MMM"),

						ReleasedCount =
							released?.Count ?? 0,

						UsedCount =
							used?.Count ?? 0
					});


				// --------------------------------------------------------
				// Next month
				// --------------------------------------------------------

				currentMonth =
					currentMonth.AddMonths(1);
			}


			return result;
		}


		public async Task<IEnumerable<QuantityDashboardChartVM>> GetQuantityDashboardAsync(
			DateTime fromDate,
			DateTime toDate)
		{
			// ============================================================
			// DATE RANGE
			// ============================================================

			var from = new DateTime(
				fromDate.Year,
				fromDate.Month,
				1);

			var to = new DateTime(
				toDate.Year,
				toDate.Month,
				1)
				.AddMonths(1);


			// ============================================================
			// PURCHASE QTY - MONTH WISE
			// ============================================================

			var purchaseQty =
				await _unitOfWork.MfgQuotes
					.GetQueryable()
					.Where(q =>
						q.QuoteDate >= from &&
						q.QuoteDate < to)

					.Join(
						_unitOfWork.MfgQuoteSubs.GetQueryable(),
						q => q.QuoteId,
						ms => ms.QuoteId,
						(q, ms) => new
						{
							q.QuoteDate,
							ms.ItemId
						})

					.Join(
						_unitOfWork.PurchPoSubs.GetQueryable(),
						x => x.ItemId,
						ps => ps.ItemId,
						(x, ps) => new
						{
							x.QuoteDate,
							ps.PoId,
							ps.Qty
						})

					.Join(
						_unitOfWork.PurchPos.GetQueryable(),
						x => x.PoId,
						p => p.PoId,
						(x, p) => new
						{
							x.QuoteDate,
							x.Qty,
							p.PurchORSubCon
						})

					// Purchase PO only
					.Where(x => x.PurchORSubCon)

					.GroupBy(x => new
					{
						Year = x.QuoteDate.Year,
						Month = x.QuoteDate.Month
					})

					.Select(g => new
					{
						Year = g.Key.Year,
						Month = g.Key.Month,

						PurchaseQty = g.Sum(x => x.Qty)
					})

					.ToListAsync();


			// ============================================================
			// RELEASED QTY - MONTH WISE
			// ============================================================

			var releasedQty =
				await _unitOfWork.MfgQuotes
					.GetQueryable()
					.Where(q =>
						q.QuoteDate >= from &&
						q.QuoteDate < to)

					.Join(
						_unitOfWork.MfgQuoteSubs.GetQueryable(),
						q => q.QuoteId,
						ms => ms.QuoteId,
						(q, ms) => new
						{
							q.QuoteDate,
							ms.Qty
						})

					.GroupBy(x => new
					{
						Year = x.QuoteDate.Year,
						Month = x.QuoteDate.Month
					})

					.Select(g => new
					{
						Year = g.Key.Year,
						Month = g.Key.Month,

						ReleasedQty = g.Sum(x => x.Qty)
					})

					.ToListAsync();


			// ============================================================
			// BUILD MONTHS
			// ============================================================

			var result =
				new List<QuantityDashboardChartVM>();


			var currentMonth = from;


			while (currentMonth < to)
			{
				// --------------------------------------------------------
				// PURCHASE
				// --------------------------------------------------------

				var purchase =
					purchaseQty.FirstOrDefault(x =>
						x.Year == currentMonth.Year &&
						x.Month == currentMonth.Month);


				// --------------------------------------------------------
				// RELEASED
				// --------------------------------------------------------

				var released =
					releasedQty.FirstOrDefault(x =>
						x.Year == currentMonth.Year &&
						x.Month == currentMonth.Month);


				// --------------------------------------------------------
				// ADD MONTH
				// --------------------------------------------------------

				result.Add(
					new QuantityDashboardChartVM
					{
						Category =
							currentMonth.ToString("MMM"),

						MonthName =
							currentMonth.ToString("MMM"),

						PurchaseQty =
							purchase?.PurchaseQty ?? 0,

						ReleasedQty =
							released?.ReleasedQty ?? 0
					});


				// --------------------------------------------------------
				// NEXT MONTH
				// --------------------------------------------------------

				currentMonth =
					currentMonth.AddMonths(1);
			}


			return result;
		}

		public async Task<IEnumerable<LineItemDashboardChartVM>> GetLineItemDashboardAsync(
	DateTime fromDate,
	DateTime toDate)
		{
			// ============================================================
			// DATE RANGE
			// ============================================================

			var from = new DateTime(
				fromDate.Year,
				fromDate.Month,
				1);

			var to = new DateTime(
				toDate.Year,
				toDate.Month,
				1)
				.AddMonths(1);


			// ============================================================
			// RELEASED LINE ITEMS - MONTH WISE
			//
			// Count MfgQuoteSub rows
			// ============================================================

			var releasedLineItems =
				await _unitOfWork.MfgQuotes
					.GetQueryable()
					.Where(q =>
						q.QuoteDate >= from &&
						q.QuoteDate < to)
					.Join(
						_unitOfWork.MfgQuoteSubs.GetQueryable(),

						q => q.QuoteId,

						qs => qs.QuoteId,

						(q, qs) => new
						{
							q.QuoteDate,
							qs.ItemId
						})
					.GroupBy(x => new
					{
						x.QuoteDate.Year,
						x.QuoteDate.Month
					})
					.Select(g => new
					{
						Year = g.Key.Year,
						Month = g.Key.Month,

						Count = g.Count()
					})
					.ToListAsync();


			// ============================================================
			// PURCHASE PO LINE ITEMS - MONTH WISE
			//
			// Count PurchPoSub rows
			//
			// MfgQuote
			//      ↓ QuoteId
			// MfgQuoteSub
			//      ↓ ItemId
			// PurchPoSub
			//      ↓ PoId
			// PurchPo
			//
			// Only Purchase PO:
			// PurchOrSubCon = true
			// ============================================================

			var purchaseLineItems =
				await _unitOfWork.MfgQuotes
					.GetQueryable()
					.Where(q =>
						q.QuoteDate >= from &&
						q.QuoteDate < to)

					// ----------------------------------------------------
					// MfgQuote → MfgQuoteSub
					// ----------------------------------------------------

					.Join(
						_unitOfWork.MfgQuoteSubs.GetQueryable(),

						q => q.QuoteId,

						qs => qs.QuoteId,

						(q, qs) => new
						{
							q.QuoteDate,
							qs.ItemId
						})

					// ----------------------------------------------------
					// MfgQuoteSub → PurchPoSub
					// ----------------------------------------------------

					.Join(
						_unitOfWork.PurchPoSubs.GetQueryable(),

						x => x.ItemId,

						ps => ps.ItemId,

						(x, ps) => new
						{
							x.QuoteDate,
							ps.PoId
						})

					// ----------------------------------------------------
					// PurchPoSub → PurchPo
					// ----------------------------------------------------

					.Join(
						_unitOfWork.PurchPos.GetQueryable(),

						x => x.PoId,

						p => p.PoId,

						(x, p) => new
						{
							x.QuoteDate,
							p.PurchORSubCon
						})

					// ----------------------------------------------------
					// ONLY PURCHASE PO
					// ----------------------------------------------------
					
					.Where(x => x.PurchORSubCon)

					// ----------------------------------------------------
					// GROUP BY YEAR + MONTH
					// ----------------------------------------------------

					.GroupBy(x => new
					{
						x.QuoteDate.Year,
						x.QuoteDate.Month
					})

					.Select(g => new
					{
						Year = g.Key.Year,
						Month = g.Key.Month,

						Count = g.Count()
					})
					.ToListAsync();


			// ============================================================
			// BUILD COMPLETE MONTH-WISE RESULT
			// ============================================================

			var result =
				new List<LineItemDashboardChartVM>();


			var currentMonth = from;


			while (currentMonth < to)
			{
				// --------------------------------------------------------
				// Released line items
				// --------------------------------------------------------

				var released =
					releasedLineItems
						.FirstOrDefault(x =>
							x.Year == currentMonth.Year &&
							x.Month == currentMonth.Month);


				// --------------------------------------------------------
				// Purchase PO line items
				// --------------------------------------------------------

				var purchase =
					purchaseLineItems
						.FirstOrDefault(x =>
							x.Year == currentMonth.Year &&
							x.Month == currentMonth.Month);


				// --------------------------------------------------------
				// Add month
				// --------------------------------------------------------

				result.Add(
					new LineItemDashboardChartVM
					{
						Category =
							currentMonth.ToString("MMM"),

						MonthName =
							currentMonth.ToString("MMM"),

						ReleasedLineItems =
							released?.Count ?? 0,

						PurchaseLineItems =
							purchase?.Count ?? 0
					});


				// --------------------------------------------------------
				// Next month
				// --------------------------------------------------------

				currentMonth =
					currentMonth.AddMonths(1);
			}


			return result;
		}

		public async Task<IEnumerable<RejectionReworkDashboardChartVM>> GetRejectionReworkDashboardAsync(
			DateTime fromDate,
			DateTime toDate)
		{
			// ============================================================
			// DATE RANGE
			// ============================================================

			var from = new DateTime(
				fromDate.Year,
				fromDate.Month,
				1);

			var to = new DateTime(
				toDate.Year,
				toDate.Month,
				1)
				.AddMonths(1);


			// ============================================================
			// REJECTION & REWORK - MONTH WISE
			//
			// PurchaseSCN
			//      ↓ SCNId
			// PurchaseSCNSub
			//
			// SCDate    → PurchaseSCN
			// RejectQty → PurchaseSCNSub
			// ReworkQty → PurchaseSCNSub
			// ============================================================

			var rejectionReworkData =
				await _unitOfWork.PurchaseSCNs
					.GetQueryable()
					.Where(x =>
						x.SCNDate >= from &&
						x.SCNDate < to)

					.Join(
						_unitOfWork.PurchaseSCNSubs.GetQueryable(),

						x => x.SCNId,

						sub => sub.SCNId,

						(x, sub) => new
						{
							x.SCNDate,

							sub.RejectQty,

							sub.ReworkQty
						})

					.Where(x =>
						x.RejectQty > 0 ||
						x.ReworkQty > 0)

					// ====================================================
					// GROUP BY YEAR + MONTH
					// ====================================================

					.GroupBy(x => new
					{
						x.SCNDate.Year,
						x.SCNDate.Month
					})

					.Select(g => new
					{
						Year = g.Key.Year,

						Month = g.Key.Month,

						RejectQty =
							g.Sum(x => x.RejectQty),

						ReworkQty =
							g.Sum(x => x.ReworkQty)
					})

					.OrderBy(x => x.Year)
					.ThenBy(x => x.Month)

					.ToListAsync();


			// ============================================================
			// BUILD COMPLETE MONTH-WISE RESULT
			// ============================================================

			var result =
				new List<RejectionReworkDashboardChartVM>();


			var currentMonth = from;


			while (currentMonth < to)
			{
				// --------------------------------------------------------
				// Find month data
				// --------------------------------------------------------

				var monthData =
					rejectionReworkData
						.FirstOrDefault(x =>
							x.Year == currentMonth.Year &&
							x.Month == currentMonth.Month);


				// --------------------------------------------------------
				// Add month
				// --------------------------------------------------------

				result.Add(
					new RejectionReworkDashboardChartVM
					{
						MonthName =
							currentMonth.ToString("MMM"),

						RejectQty =
							monthData?.RejectQty ?? 0,

						ReworkQty =
							monthData?.ReworkQty ?? 0
					});


				// --------------------------------------------------------
				// Next month
				// --------------------------------------------------------

				currentMonth =
					currentMonth.AddMonths(1);
			}


			return result;
		}

	}

}








