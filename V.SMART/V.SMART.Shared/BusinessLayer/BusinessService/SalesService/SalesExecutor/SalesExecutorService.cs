using AutoMapper;
using DocumentFormat.OpenXml.InkML;
using iText.Commons.Internal.Runtime;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using V.SMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService.ISalesExecutor;
using V.SMART.Shared.Data;
using V.SMART.Shared.Data.Planning.ComponentRouteCard;
using V.SMART.Shared.Data.SalesAndLabour.Sales_Executor;
using V.SMART.Shared.Data.SalesAndLabour.SalesPo;
using V.SMART.Shared.Repository.IRepository;
using V.SMART.Shared.Services;
using V.SMART.Shared.ViewModels;
using V.SMART.Shared.ViewModels.MasterViewModel.GeneralViewModel;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using V.SMART.Shared.ViewModels.MfgAndlabourViewModel.Sales_ExecutorVM;
using V.SMART.Shared.ViewModels.PlanningViewModel.RouteCardViewModel;
using V.SMART.Shared.ViewModels.PlanningViewModel.RouteCardViewModel;


namespace V.SMART.Shared.BusinessLayer.BusinessService.SalesService.SalesExecutor
{
    public class SalesExecutorService : ISalesExecutorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICommonService _commonService;
        private readonly CurrentUserService _currentUserService;
        private readonly ILoggingService _logs;
        private readonly IMapper _mapper;
        private readonly BarcodeService _barcodeService;

        public SalesExecutorService(IUnitOfWork unitOfWork, ICommonService commonService, CurrentUserService userService, ILoggingService logs, IMapper mapper, BarcodeService barcodeService)
        {

            _unitOfWork = unitOfWork;
            _commonService = commonService;
            _currentUserService = userService;
            _logs = logs;
            _mapper = mapper;
            _barcodeService = barcodeService;


        }
        public async Task<List<RouteCardVM>> AutoGenerateRouteCardsAsync(string woNumbers)
        {
            var now = DateTime.Now;
            var suffix = FinancialYearHelper.GetFinancialYearSuffix(now);
            var currentUser = await _currentUserService.GetUsernameAsync();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // STEP 1: Split the textbox value into individual WONos.
                var woNoList = (woNumbers ?? string.Empty)
                    .Split(
                        new[] { ',', ';', '\n', '\r' },
                        StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (woNoList.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Please enter at least one Work Order Number.");
                }

                // STEP 2: Fetch PO subrecords and their related MfgPo records.
                var woDetails = await _unitOfWork.MfgPoSubs
                    .GetQueryable()
                    .Include(x => x.MfgPo)
                    .Where(x => woNoList.Contains(x.WoNO))
                    .ToListAsync();

                if (woDetails.Count == 0)
                {
                    throw new InvalidOperationException(
                        "No matching work order records were found.");
                }

                // STEP 3: Validate that every requested WONo exists.
                var foundWoNos = woDetails
                    .Where(x => !string.IsNullOrWhiteSpace(x.WoNO))
                    .Select(x => x.WoNO!)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var missingWoNos = woNoList
                    .Where(x => !foundWoNos.Contains(x))
                    .ToList();

                if (missingWoNos.Count > 0)
                {
                    throw new InvalidOperationException(
                        $"Work orders not found: {string.Join(", ", missingWoNos)}");
                }

                // STEP 4: Confirm each WONo matches exactly one PO subrecord.
                foreach (var woNo in woNoList)
                {
                    var count = woDetails.Count(x =>
                        string.Equals(
                            x.WoNO,
                            woNo,
                            StringComparison.OrdinalIgnoreCase));

                    if (count != 1)
                    {
                        throw new InvalidOperationException(
                            $"Work order {woNo} matches {count} PO subrecords. " +
                            "Resolve the matching records before generating Route Cards.");
                    }
                }

                // STEP 5: Get the first available Route Card number.
                var nextNumberString = await _unitOfWork.RouteCards.GetLastRcNoAsync(suffix);

                if (!int.TryParse(nextNumberString, out int nextNumber))
                {
                    throw new InvalidOperationException(
                        "Unable to generate the next Route Card number.");
                }
                nextNumberString = nextNumber.ToString("D3");

                var generatedRouteCards = new List<RouteCard>();
                var processFlows = await GetAllProcessFlowAsync();

                // STEP 6: Generate one Route Card for each WONo.
                foreach (var woNo in woNoList)
                {
                    var poSub = woDetails.First(x =>
                        string.Equals(
                            x.WoNO,
                            woNo,
                            StringComparison.OrdinalIgnoreCase));

                    // Confirm the appropriate quantity source for your application.

                    var itemId = poSub.ItemId;
                    var rcQty = poSub.RouteCardBalQty;
                    //var rcQty = poSub.WOBalQty;

                    if (rcQty <= 0)
                    {
                        throw new InvalidOperationException(
                            $"No remaining work order quantity for {woNo}.");
                    }

                    // STEP 7: Generate the Route Card number.
                    string rcNo = nextNumber.ToString("D3");

                    // Combine RC number and financial year suffix.
                    string fullRC = $"{rcNo}{suffix}";

                    // Generate barcode and QR code as PNG byte arrays.
                    byte[] barcodeBytes = _barcodeService.GenerateBarcodeBytes(fullRC);

                    byte[] qrCodeBytes = _barcodeService.GenerateQrBytes(fullRC);




                    // STEP 7: Create the database entity, not the view model.
                    var routeCard = new RouteCard
                    {
                        RCNo = nextNumber.ToString("D3"),
                        Suffix = suffix,

                        RCDate = now,
                        RCDateNow = now,

                        MfgOrLab = true,
                        IsManual = false,
                        RcType = 1,
                        RcStatus = 0,
                        SelectedItemType = "COMP",



                        // Map fields from MfgPoSub and MfgPo.
                        RefPoId = poSub.PoId,
                        CompItemId = poSub.ItemId,
                        CustId = poSub.MfgPo.CustId,
                        CostId = poSub.CostId,
                        RcQty = rcQty,

                        // Save generated images with the Route Card.
                        BarCodeImage = barcodeBytes,
                        QrCodeImage = qrCodeBytes,


                        CreatedBy = currentUser,
                        CreatedDate = now,

                        // Process rows must be populated using your routing logic.
                        //RouteCardSubs = new List<RouteCardSub>()
                        RouteCardSubs = processFlows
                        .Select((pf, index) => new RouteCardSub

                        {
                            SlNo = pf.SlNo,
                            UseSameSeq = pf.UseSameSubProcess,
                            GroupKey = "NULL",
                            SeqNo = pf.SlNo,

                            ProcessId = pf.ProcId ?? 0,

                            ItemIdIn = poSub.ItemId,
                            //ItemIdIn = pf.CompItemId,
                            ItemIdOut = poSub.ItemId,
                            //ItemIdOut = pf.CompItemId,

                            TotalQty = poSub.RouteCardBalQty,
                            //TotalQty = poSub.WOBalQty,

                            BalQty = poSub.RouteCardBalQty,
                            //BalQty = poSub.WOBalQty,


                            IssuedQty = 0,
                            WipQty = 0,
                            AccQty = 0,
                            RejQty = 0,
                            RewQty = 0,
                            NextProcessQty = 0,

                            MachineId = pf.MachId,
                            VendorId = null,

                            ProcessCost = pf.UnitPrice ?? 0m,
                            CycleTime = pf.CycleTime,
                            SettingTime = pf.SettingTime,

                            IsBOM = pf.BOM,
                            IsInspection = pf.Inspection,
                            IsProcessSkip = pf.ProcessSkip,



                            ProcessSkipReason = null,
                            //IsFinalProcess = false,
                            ProcessStatus = 0,
                            // Mark only the last row as the final process.
                            IsFinalProcess = index == processFlows.Count - 1,
                        })
                           .ToList()





                    };

                    generatedRouteCards.Add(routeCard);


                    // NEW: set this work order's RouteCardBalQty to 0
                    var rowToUpdate = woDetails.FirstOrDefault(x =>
                                    string.Equals(x.WoNO, woNo, StringComparison.OrdinalIgnoreCase)
                                    && x.ItemId == itemId);

                    if (rowToUpdate == null)
                    {
                        throw new InvalidOperationException(
                            $"PO subrecord not found for WoNo {woNo} and ItemId {itemId}.");
                    }


                    rowToUpdate.RouteCardBalQty = 0;
                    _unitOfWork.MfgPoSubs.UpdateAsync(rowToUpdate);
                    await _unitOfWork.SaveAsync();

                    //

                    // Assign the next number to the next Route Card in this batch.
                    nextNumber++;
                }

                // STEP 8: Add all generated entities to the repository.
                foreach (var routeCard in generatedRouteCards)
                {
                    await _unitOfWork.RouteCards.CreateAsync(routeCard);
                }

                // STEP 9: Save the Route Card headers.
                await _unitOfWork.SaveAsync();

                // STEP 10: Commit the transaction after successful saving.
                await transaction.CommitAsync();

                // STEP 11: Convert database entities to view models for the caller.
                return _mapper.Map<List<RouteCardVM>>(generatedRouteCards);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _logs.LogDeveloperError(
                    ex,
                    "Failed to auto-generate Route Cards");

                throw new InvalidOperationException(
                    "Failed to auto-generate Route Cards.", ex);
            }
        }

        public async Task<List<MfgPoSubVM>> GetMaterialGradesAsync(int RefPoSubId)
        {

            return await _unitOfWork.MfgPoSubs
             .GetQueryable()
             .Where(m => m.PoId == RefPoSubId)
             .Select(m => new MfgPoSubVM
             {
                 MaterialCode = m.MaterialCode
             })
             .Distinct()
             .ToListAsync();
        }

        public async Task<string?> GetWoNoByMaterialGradeAsync(string MaterialCode, int Poid)
        {
            var woNos = await _unitOfWork.MfgPoSubs.GetQueryable()
            .Where(x => x.MaterialCode == MaterialCode && x.PoId == Poid)
            .Select(x => x.WoNO)
            .ToListAsync();

            return string.Join(",", woNos);
        }



        public async Task<List<(MfgPoSubVM MfgPoSub, MfgPoVM MfgPo, ItemVM Item, CustomerVM Customer)>> GetMfgposubByWoNoAsync(string fromWoNo, string toWoNo)
        {
            var data = await (from ms in _unitOfWork.MfgPoSubs.GetQueryable()
                              join m in _unitOfWork.MfgPos.GetQueryable()
                                  on ms.PoId equals m.PoId
                              join i in _unitOfWork.ItemRepositories.GetQueryable()
                                  on ms.ItemId equals i.ItemId
                              join c in _unitOfWork.Customers.GetQueryable()
                                  on m.CustId equals c.CustId
                              where string.Compare(ms.WoNO, fromWoNo) >= 0
                                 && string.Compare(ms.WoNO, toWoNo) <= 0
                              select new
                              {
                                  Sub = new MfgPoSubVM
                                  {
                                      WoNO = ms.WoNO,
                                      ItemId = ms.ItemId,
                                      MaterialCode = ms.MaterialCode,
                                      Weight = ms.Weight,
                                      FinishSize = ms.FinishSize,
                                      ProofSize = ms.ProofSize,
                                      ForgingSize = ms.ForgingSize,
                                      CutSize = ms.CutSize,
                                      UnitPrice = ms.UnitPrice,
                                      Qty = ms.Qty,
                                      RateKg = ms.RateKg,
                                      DueDate = ms.DueDate,
                                      DSP = ms.DSP
                                  },
                                  Po = new MfgPoVM
                                  {
                                      PONo = m.PONo,
                                      PODate = m.PODate ?? DateTime.MinValue,
                                      CustId = m.CustId ?? 0
                                  },
                                  Item = new ItemVM
                                  {
                                      ItemId = i.ItemId,
                                      ItemCode = i.ItemCode,
                                      ItemName = i.ItemName
                                  },
                                  Customer = new CustomerVM
                                  {
                                      CustId = c.CustId
                                      //VendorCode = c.VendorCode
                                  }
                              }
                       ).ToListAsync();

            return data.Select(x => (
                MfgPoSub: x.Sub,
                MfgPo: x.Po,
                Item: x.Item,
                Customer: x.Customer
            )).ToList();



           
        }






        public async Task<List<CustomerVM>> GetOrderBookingCustomersAsync()
        {
            try
            {
                return await (
                    from m in _unitOfWork.MfgPos.GetQueryable()
                    join c in _unitOfWork.Customers.GetQueryable()
                    on m.CustId equals c.CustId
                    where m.PoTally == false
                    && m.PoCancl == false
                    select new CustomerVM
                    {
                        CustId = c.CustId,
                        CustName = c.CustName
                    }
                    )
                    .Distinct()
                    .ToListAsync();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<List<MfgPoVM>> GetPONumbersAsync(int custId)
        {
            try
            {
                return await _unitOfWork.MfgPos.GetQueryable()
                                .Where(m => m.PoTally == false
                                         && m.PoCancl == false
                                         && m.CustId == custId
                                         && _unitOfWork.MfgPoSubs.GetQueryable()
                                                .Any(s => s.PoId == m.PoId
                                                      && !s.ItemCancel))
                                .Select(m => new MfgPoVM
                                {
                                    PONo = m.PONo,
                                    PoId = m.PoId
                                })
                                .ToListAsync();
            }
            catch (Exception ex)
            {

                throw;
            }

        }
       

        public async Task<string?> GetWoNoByRemarkAsync(string remark)
        {
            var woNos = await _unitOfWork.MfgPoSubs.GetQueryable()
        .Where(x => x.Remark == remark)
        .Select(x => x.WoNO)
        .ToListAsync();

            return string.Join(",", woNos);
        }

        public async Task<List<ProcessFlowChartVM>> GetAllProcessFlowAsync()
        {
            try
            {
                var processFlows = await _unitOfWork.ProcessFlowCharts
                        .GetQueryable()
                        .OrderBy(x => x.Id)
                        .ThenBy(x => x.SlNo)
                        .ToListAsync();

                return _mapper.Map<List<ProcessFlowChartVM>>(processFlows);
            }
            catch (Exception ex)
            {

                throw;
            }
        }




        public async Task<List<HeatTreatmentSubProcessVM>> UpsertHeatTreatmentSubProcessAsync(List<HeatTreatmentSubProcessVM> vm)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (vm == null || !vm.Any())
                    return new List<HeatTreatmentSubProcessVM>();

                var entities = new List<HeatTreatmentSubProcess>();

                int customerId = vm.First().CustomerId;
                int poId = vm.First().POId;
                string materialGrade = vm.First().MaterialGrade ?? "";

                var repository = _unitOfWork.HeatTreatmentSubProcessRepositorys;

                var query = repository.GetQueryable();

                // 1. Get existing group
                var existingGroup = await query
                    .Where(x =>
                        x.CustomerId == customerId &&
                        x.POId == poId &&
                        x.MaterialGrade == materialGrade)
                    .ToListAsync();

                // 2. Generate or reuse HeatId
                int heatId = existingGroup
                    .Select(x => x.HeatId)
                    .FirstOrDefault(x => x > 0);

                if (heatId <= 0)
                {
                    int maxHeatId = await query
                        .Where(x => x.HeatId > 0)
                        .MaxAsync(x => (int?)x.HeatId) ?? 0;

                    heatId = maxHeatId + 1;
                }

                // 3. Insert / Update
                foreach (var item in vm)
                {
                    HeatTreatmentSubProcess? entity = null;

                    // First check using primary key
                    if (item.Id > 0)
                    {
                        entity = await repository
                            .GetQueryable()
                            .FirstOrDefaultAsync(x => x.Id == item.Id);
                    }

                    // If Id is not available, find using original group details
                    if (entity == null)
                    {
                        entity = await repository
                            .GetQueryable()
                            .FirstOrDefaultAsync(x =>
                                x.CustomerId == item.CustomerId &&
                                x.POId == item.POId &&
                                x.MaterialGrade == item.MaterialGrade &&
                                x.WONO == item.WONO &&
                                x.Condition == item.Condition);
                    }

                    if (entity != null)
                    {
                        // UPDATE EXISTING RECORD

                        entity.CustomerId = item.CustomerId;
                        entity.POId = item.POId;
                        entity.MaterialGrade = item.MaterialGrade;
                        entity.WONO = item.WONO;

                        entity.HeatId = heatId;

                        entity.Condition = item.Condition;
                        entity.Temperature = item.Temperature;
                        entity.SoakTime = item.SoakTime;
                        entity.CoolingMedium = item.CoolingMedium;
                        entity.RequiredHardness = item.RequiredHardness;

                        entity.specialRequirment = item.specialRequirment;
                        entity.ChemicalTest = item.ChemicalTest;
                        entity.MechanicalTest = item.MechanicalTest;
                        entity.UtTest = item.UtTest;
                        entity.StabdardRef = item.StabdardRef;

                        await repository.UpdateAsync(entity);
                    }
                    else
                    {
                        // INSERT NEW RECORD

                        entity = new HeatTreatmentSubProcess
                        {
                            HeatId = heatId,

                            CustomerId = item.CustomerId,
                            POId = item.POId,
                            MaterialGrade = item.MaterialGrade,
                            WONO = item.WONO,

                            Condition = item.Condition,
                            Temperature = item.Temperature,
                            SoakTime = item.SoakTime,
                            CoolingMedium = item.CoolingMedium,
                            RequiredHardness = item.RequiredHardness,

                            specialRequirment = item.specialRequirment,
                            ChemicalTest = item.ChemicalTest,
                            MechanicalTest = item.MechanicalTest,
                            UtTest = item.UtTest,
                            StabdardRef = item.StabdardRef
                        };

                        await repository.CreateAsync(entity);
                    }

                    if (!entities.Any(x => x.Id == entity.Id))
                    {
                        entities.Add(entity);
                    }
                }

                // 4. Save
                await _unitOfWork.SaveAsync();

                // 5. Commit
                await transaction.CommitAsync();

                return _mapper.Map<List<HeatTreatmentSubProcessVM>>(entities);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _logs.LogDeveloperError(
                    ex,
                    "Error in UpsertHeatTreatmentSubProcessAsync");

                throw;
            }
        }

        public async Task<List<MfgPoSubVM>> GetWorkOrderNumbersAsync()
        {
            try
            {
                return await _unitOfWork.MfgPoSubs.GetQueryable()
                    .Where(x => x.WoNO != null && x.WoNO.Trim() != "")
                    .GroupBy(x => x.WoNO)
                    .Select(g => new MfgPoSubVM
                    {
                        WoNO = g.Key
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<List<HeatTreatmentSubProcessVM>> GetHeatTreatmentSubProcessAsync(int customerId, int poId, string selectedRemark)
        {
            try
            {
                var result = await _unitOfWork.HeatTreatmentSubProcessRepositorys
                        .GetQueryable()
                        .Where(x => x.CustomerId == customerId && x.POId == poId && x.MaterialGrade == selectedRemark)
                        .ToListAsync();

                return _mapper.Map<List<HeatTreatmentSubProcessVM>>(result);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<MfgPoSubVM?> GetMfgPoSubByWONOAsync(string woNo)
        {

            try
            {
                var result = await _unitOfWork.MfgPoSubs
                    .GetQueryable()
                    .Where(x => x.WoNO == woNo)
                    .Select(x => new MfgPoSubVM
                    {
                        WoNO = x.WoNO,
                        Remark = x.Remark,
                        Qty = x.Qty
                    })
                    .FirstOrDefaultAsync();

                return result;
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public async Task<string> GetRMItemSubstitutionDetails(int rmId, int custId)
        {
            var productName = await _unitOfWork.ItemProductAssigns.GetQueryable()
                .AsNoTracking()
                .Where(x => x.ItemId == rmId && x.CustId == custId)
                .Select(x => x.ProductName)
                .FirstOrDefaultAsync();

            return productName;
        }


    }
}
