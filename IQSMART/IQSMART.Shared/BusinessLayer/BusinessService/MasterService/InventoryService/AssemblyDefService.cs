using AutoMapper;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IMaterialRequisitionService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.InventoryViewModel.SCNGenViewModel;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using System.Reflection;
using System.Text;
using static MudBlazor.Icons;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.InventoryService
{
    public class AssemblyDefService : IAssemblyDefService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _logs;
        private readonly ICommonService _commonService;
        private readonly ISCNGenService _scnGenService;
        private readonly IMaterialReqService _mreqService;
        public readonly CurrentUserService _userService;
        private readonly IMapper _mapper;


        public AssemblyDefService(IUnitOfWork unitOfWork, ILoggingService logs, 
            CurrentUserService userService, ICommonService commonService,
            IMaterialReqService materialReqService ,
            IMapper mapper,ISCNGenService scnGenService) 
        {
            _unitOfWork = unitOfWork;
            _logs = logs;
            _userService = userService;
            _scnGenService = scnGenService;
            _commonService = commonService;
            _mreqService = materialReqService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
           => await _commonService.SearchItemsAsync(searchText);

        public async Task<IEnumerable<ItemVM>> SearchAssyAndSubAssyItemsAsync(string searchText)
           => await _commonService.SearchAssyAndSubAssyItemsAsync(searchText);
        public async Task<IEnumerable<ItemVM>> SearchOnlyAssyItemsAsync(string searchText)
           => await _commonService.SearchOnlyAssyItemsAsync(searchText);

        public async Task<IEnumerable<ItemVM>> SearchSubAssyAndItemsAsync(string searchText)
            => await _commonService.SearchSubAssyAndItemsAsync(searchText);

        public async Task<ItemVM?> GetItemByItemIdAsync(int? itemId)
            => await _commonService.GetItemByItemIdAsync(itemId);

        public async Task<IEnumerable<Process>> LoadSelectedProcessAsync(int assyId)
        {
            try
            {
                var result = await _unitOfWork.ProcessFlowCharts.GetQueryable()
                    .Include(pf => pf.Process)
                    .Where(pf => pf.CompItemId == assyId && pf.BOM == true)
                    .Select(pf => new Process
                    {
                        ProcessId = pf.Process.ProcessId,
                        ProcessName = pf.Process.ProcessName
                    })
                    .Distinct()
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error loading selected process for ItemId={assyId}");
                return Enumerable.Empty<Process>();
            }
        }

        public async Task<(decimal UtilQty, decimal BalQty)> GetUtiliyQtyById(int id)
        {
            if (id <= 0)
                return (0, 0);

            var entity = await _unitOfWork.AssmblyDefs.GetQueryable()
                                  .Where(a => a.Id == id)
                                  .Select(a => new { a.UtilQty, a.BalQty })
                                  .FirstOrDefaultAsync();

            if (entity == null)
                return (0, 0);

            return (entity.UtilQty, entity.BalQty);
        }

        public async Task<IEnumerable<ItemVM>> SearchBOMAssinedComponentItems(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return Enumerable.Empty<ItemVM>();

            try
            {
                searchText = searchText.Trim().ToLower();

                var items = await _unitOfWork.ProcessFlowCharts.GetQueryable()
                    .Include(p => p.ComponentItem)
                    .Where(p => p.BOM &&
                                !p.ComponentItem.Hide &&
                                (EF.Functions.Like(p.ComponentItem.ItemCode.ToLower(), $"%{searchText}%") ||
                                 EF.Functions.Like(p.ComponentItem.ItemName.ToLower(), $"%{searchText}%")))
                    .GroupBy(p => new { p.CompItemId, p.ComponentItem.ItemCode, p.ComponentItem.ItemName })
                    .Select(g => new ItemVM
                    {
                        ItemId = g.Key.CompItemId,
                        ItemCode = g.Key.ItemCode,
                        ItemName = g.Key.ItemName
                    })
                    .ToListAsync();

                return items;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error SearchBOMAssinedComponentItems items with text='{searchText}'.");
                return Enumerable.Empty<ItemVM>();
            }
        }

        public async Task<IEnumerable<ItemVM>> SearchOnlyComponentItems(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return Enumerable.Empty<ItemVM>();

            try
            {
                searchText = searchText.Trim().ToLower();

                var items = await _unitOfWork.ItemRepositories.GetQueryable()
                    .Where(i => !i.Hide &&
                                i.CategoryCode == 2 &&
                                (EF.Functions.Like(i.ItemCode.ToLower(), $"%{searchText}%") ||
                                 EF.Functions.Like(i.ItemName.ToLower(), $"%{searchText}%")))
                    .GroupBy(i => new
                    {
                        i.ItemId,
                        i.ItemCode,
                        i.ItemName,
                        i.Rate,
                        i.MeasureUnit,
                        i.HSNCode,
                        i.SACCode,
                        i.CGST,
                        i.SGST,
                        i.IGST
                    })
                    .Select(g => new ItemVM
                    {
                        ItemId = g.Key.ItemId,
                        ItemCode = g.Key.ItemCode,
                        ItemName = g.Key.ItemName,
                        Rate = g.Key.Rate,
                        MeasureUnit = g.Key.MeasureUnit,
                        HSNCode = g.Key.HSNCode,
                        SACCode = g.Key.SACCode,
                        CGST = g.Key.CGST,
                        SGST = g.Key.SGST,
                        IGST = g.Key.IGST
                    })
                    .ToListAsync();

                return items;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error SearchOnlyComponentItems items with text='{searchText}'.");
                return Enumerable.Empty<ItemVM>();
            }
        }

        public async Task<List<ItemVM>> GetAllSubAssembliesByAssyIdAsync(int assyId)
            => await _commonService.GetAllSubAssembliesByAssyIdAsync(assyId);


        //BOM Related

        public async Task<List<AssemblyDefVM>> GetAllAssembliesAsync()
        {
            try
            {
                var entities = await _unitOfWork.AssmblyDefs.GetQueryable()
                    .Include(a => a.AssemblyItem)
                    .OrderByDescending(a => a.AssmblyID)
                    .ToListAsync();

                var result = _mapper.Map<List<AssemblyDefVM>>(entities);
                
                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "GetAllAssembliesAsync failed.");
                return new List<AssemblyDefVM>();
            }
        }

        public async Task<bool> IsAssyExistsInAssyDefAsync(int assyId)
        {
            try
            {
                return await _unitOfWork.AssmblyDefs
                .GetQueryable()
                .AnyAsync(a => a.AssmblyID == assyId);
            }
            catch ( Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in while IsAssyExistsInAssyDefAsync'.");
                return false;
            }
        }

        public async Task<AssemblyDefVM> GetAssyByAssemblyIdAsync(int assemblyId)
        {
            try
            {
                var entities = await _unitOfWork.AssmblyDefs.GetQueryable()
                    .Include(x => x.AssemblyItem).Where(x => x.AssmblyID == assemblyId)
                    .FirstOrDefaultAsync();

                var result = _mapper.Map<AssemblyDefVM>(entities);

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetAssemblyDefByAssemblyIdAsync({assemblyId}) failed.");
                return new AssemblyDefVM();
            }
        }

        public async Task<List<AssmblyDef>> GetAllAsyItemsByAssyId(int assemblyId)
        {
            try
            {
                return await _unitOfWork.AssmblyDefs
                    .GetQueryable()
                    .Where(x => x.AssmblyID == assemblyId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetAllAsyItemsByAssyId({assemblyId}) failed.");
                return new List<AssmblyDef>();
            }
        }

        public async Task<List<AssemblyModify>> GetAllAssyModifyTrakByAssyId(int assemblyId)
        {
            try
            {
                return await _unitOfWork.AssemblyModifies
                    .GetQueryable()
                    .Where(x => x.AssyId == assemblyId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetAllAssyModifyTrakByAssyId({assemblyId}) failed.");
                return new List<AssemblyModify>();
            }
        }

        public async Task<List<AssemblyDefVM>> GetAssemblyDefByAssemblyIdAsync(int assemblyId)
        {
            try
            {
                var entities = await _unitOfWork.AssmblyDefs.GetQueryable()
                    .Include(x => x.PartItem)
                    .ThenInclude(i => i.Category)
                    .Where(x => x.AssmblyID == assemblyId)
                    .OrderBy(x => x.SlNo)
                    .ToListAsync();

                var result = _mapper.Map<List<AssemblyDefVM>>(entities);

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetAssemblyDefByAssemblyIdAsync({assemblyId}) failed.");
                return new List<AssemblyDefVM>();
            }
        }

        public async Task DeleteAndResequenceAsync(AssemblyDefVM assemblyDef)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                if (assemblyDef.Id > 0)
                {
                    var entity = await _unitOfWork.AssmblyDefs.GetAsync(assemblyDef.Id);
                    if (entity == null)
                        throw new InvalidOperationException("Child item not found.");

                    await _unitOfWork.AssmblyDefs.DeleteAsync(entity);
                    await _unitOfWork.SaveAsync();

                    var username = await _userService.GetUsernameAsync();
                    await _logs.LogUserAction(
                        username,
                        _userService.MachineName,
                        _userService.IpAddress,
                        "Bill of Material",
                        $"Deleted Item: {assemblyDef.PartItemCode}",
                        $"Assembly Name: {assemblyDef.AssemblyItemCode}"
                    );
                }

                var remaining = await _unitOfWork.AssmblyDefs
                    .GetQueryable()
                    .Where(x => x.AssmblyID == assemblyDef.AssmblyID)
                    .OrderBy(x => x.SlNo)
                    .ToListAsync();

                int slno = 1;
                foreach (var item in remaining)
                {
                    item.SlNo = slno++;
                }

                await _unitOfWork.SaveAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "DeleteAndResequenceAsync failed.");
                throw;
            }
        }

        public async Task UpdateItemCancelAsync(AssemblyDefVM subItem)
        {
            if (subItem == null)
                throw new ArgumentNullException(nameof(subItem), "Subitem cannot be null.");

            if (subItem.Id == 0)
                throw new ArgumentException("Cannot update unsaved subitem.");

            try
            {
                var entity = await _unitOfWork.AssmblyDefs
                    .FirstOrDefaultAsync(x => x.Id == subItem.Id);

                if (entity == null)
                    throw new KeyNotFoundException($"Subitem with Child Item {subItem.PartItemCode} not found.");

                entity.Cancel = subItem.Cancel;

                await _unitOfWork.AssmblyDefs.UpdateAsync(entity);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in UpdateItemCancelAsync for ItemCode {subItem.PartItemCode} with AssemblyCode {subItem.AssemblyItemCode}");
                throw;
            }
        }

        public async Task UpsertBOMAsync(bool isNew, AssemblyDefVM parentAssyVM, List<AssemblyDefVM> bomRows)
        {
            if (bomRows == null || !bomRows.Any())
                throw new InvalidOperationException("No BOM rows to save.");

            var now = DateTime.Now;
            var currentUser = await _userService.GetUsernameAsync();

            using var transaction = await _unitOfWork.BeginTransactionAsync();
            var changes = new StringBuilder();

            try
            {
                var recNo = await _unitOfWork.AssemblyModifies.GetNextRecNoAsync(parentAssyVM.AssmblyID);

                if (isNew)
                {
                    foreach (var row in bomRows)
                    {
                        var entity = _mapper.Map<AssmblyDef>(row);

                        entity.IsComponent = parentAssyVM.IsComponent;
                        entity.AssmblyID = parentAssyVM.AssmblyID ?? 0;
                        entity.CreatedBy = currentUser;
                        entity.CreatedDate = now;

                        await _unitOfWork.AssmblyDefs.CreateAsync(entity);
                        await _unitOfWork.SaveAsync();

                        await CreateAssemblyModifyIfNotExistsAsync(
                            recNo,
                            parentAssyVM.AssmblyID,
                            row.ItemId,
                            row.Cancel,
                            row.ProcessId,
                            row.Remarks,
                            row.UtilQty
                        );
                    }


                    changes.AppendLine("BOM Created.");
                }
                else
                {
                var existingBOMs = await _unitOfWork.AssmblyDefs.GetQueryable()
                    .Where(x => x.AssmblyID == parentAssyVM.AssmblyID)
                    .ToListAsync();

                    var bomItemIds = bomRows.Where(r => r.ItemId.HasValue).Select(r => r.ItemId.Value).ToHashSet();
                var toDelete = existingBOMs.Where(e => !bomItemIds.Contains(e.ItemId)).ToList();
                if (toDelete.Any())
                {
                    await _unitOfWork.AssmblyDefs.DeleteRangeAsync(toDelete);
                    changes.AppendLine($"{toDelete.Count} BOM items removed.");
                }

                    foreach (var row in bomRows)
                    {
                        var entity = existingBOMs.FirstOrDefault(e => e.ItemId == row.ItemId);

                        if (entity != null)
                        {
                            _mapper.Map(row, entity);
                            entity.ModifiedBy = currentUser;
                            entity.ModifiedDate = now;
                        }
                        else
                        {
                            var newEntity = _mapper.Map<AssmblyDef>(row);
                            newEntity.AssmblyID = parentAssyVM.AssmblyID ?? 0;
                            newEntity.CreatedBy = currentUser;
                            newEntity.CreatedDate = now;
                            await _unitOfWork.AssmblyDefs.CreateAsync(newEntity);
                            await _unitOfWork.SaveAsync();
                        }

                        await CreateAssemblyModifyIfNotExistsAsync(
                            recNo,
                            parentAssyVM.AssmblyID,
                            row.ItemId,
                            row.Cancel,
                            row.ProcessId,
                            row.Remarks,
                            row.UtilQty
                        );
                    }

                    changes.AppendLine("BOM Updated.");
                }

                await transaction.CommitAsync();

                await LogChangesAsync(changes, parentAssyVM.Id == 0 ? "BOM Created" : "BOM Updated");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "Failed to save BOM.");
                throw new InvalidOperationException("Failed to save BOM. Please try again.");
            }
        }

        // Logging
        private async Task LogChangesAsync(StringBuilder changes, string action)
        {
            if (changes.Length == 0) return;

            await _logs.LogUserAction(
                UserName: await _userService.GetUsernameAsync(),
                Machine: _userService.MachineName,
                IP_Address: _userService.IpAddress,
                screen: "Bill of Material",
                action: action,
                additionalInfo: changes.ToString()
            );
        }

        private async Task CreateAssemblyModifyIfNotExistsAsync(
            int recNo, int? assyId, int? itemId, bool cancel,
            int? processId, string? remark, decimal? utilityQty)
        {
            if (assyId == null || itemId == null)
                return;

            try
            {
                bool exists = await _unitOfWork.AssemblyModifies.AnyAsync(a =>
                    a.AssyId == assyId &&
                    a.ItemId == itemId &&
                    a.Cancel == cancel &&
                    a.ProcessId == processId &&
                    a.Remark == remark &&
                    a.UtilityQty == (utilityQty ?? 0)
                );

                if (!exists)
                {
                    var modifyHeader = new AssemblyModify
                    {
                        RecNo = recNo,
                        AssyId = assyId,
                        ItemId = itemId,
                        Cancel = cancel,
                        ProcessId = processId,
                        Remark = remark,
                        UtilityQty = utilityQty ?? 0,
                        CreatedBy = await _userService.GetUsernameAsync(),
                        CreatedDate = DateTime.Now
                    };

                    await _unitOfWork.AssemblyModifies.CreateAsync(modifyHeader);
                    await _unitOfWork.SaveAsync();
                }
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Failed to create AssemblyModify for AssyId={assyId}, ItemId={itemId}");
            }
        }

        public async Task<bool> IsNewBOMAsync(int assemblyId)
        {
            bool exists = await _unitOfWork.AssmblyDefs.AnyAsync(x => x.AssmblyID == assemblyId);
            return !exists;
        }

        public async Task DeleteAssemblyRelatedDataAsync(int assyId,List<AssmblyDef> allAssemblyRows)
        {
            try
            {
                if (allAssemblyRows == null || allAssemblyRows.Count == 0)
                    return;

                var AssyCode= await _unitOfWork.ItemRepositories
                    .GetQueryable()
                    .Where(i => i.ItemId == assyId)
                    .Select(i => i.ItemCode)
                    .FirstOrDefaultAsync();

                await _unitOfWork.AssmblyDefs.DeleteRangeAsync(allAssemblyRows);
                await _unitOfWork.SaveAsync();

                await _logs.LogUserAction(
                       await _userService.GetUsernameAsync(),
                       _userService.MachineName,
                       _userService.IpAddress,
                       "BOM List",
                       $"Deleted assembly: ",
                       $"Assembly Item-Code: {AssyCode}"
                   );
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "DeleteAssemblyRelatedDataAsync failed.");
                throw;
            }
        }

        public async Task DeleteAssemblyModifyTrackRelatedDataAsync(List<AssemblyModify> assyModifyTrack)
        {
            try
            {
                if (assyModifyTrack == null || assyModifyTrack.Count == 0)
                    return;

                await _unitOfWork.AssemblyModifies.DeleteRangeAsync(assyModifyTrack);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "DeleteAssemblyModifyTrackRelatedDataAsync failed.");
                throw;
            }
        }

        public async Task<bool> HasAnyBOMTransactionMadeAsync(int AssyId)
        {
            try
            {
                return await _unitOfWork.MfgPoSubs
                    .GetQueryable()
                    .AnyAsync(qs => qs.ItemId == AssyId);
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"Error in HasAnyBOMTransactionMadeAsync for AssemblyId: {AssyId}");
                throw;
            }
        }

        public async Task<List<AssemblyModifyTrackVM>> GetAssemblyModifyTrackByAssyId(int assyId)
        {
            try
            {
                var result = await _unitOfWork.AssemblyModifies.GetQueryable()
                    .Where(am => am.AssyId == assyId)
                    .Join(_unitOfWork.ItemRepositories.GetQueryable(),
                          am => am.ItemId,
                          i => i.ItemId,
                          (am, i) => new { am, i })
                    .GroupJoin(_unitOfWork.Processes.GetQueryable(),
                               temp => temp.am.ProcessId,
                               p => p.ProcessId,
                               (temp, proc) => new { temp.am, temp.i, proc })
                    .SelectMany(x => x.proc.DefaultIfEmpty(),
                                (x, p) => new AssemblyModifyTrackVM
                                {
                                    RecNo = x.am.RecNo,
                                    ItemCode = x.i.ItemCode,
                                    ItemName = x.i.ItemName,
                                    MeasureUnit = x.i.MeasureUnit,
                                    UtilityQty = x.am.UtilityQty,
                                    Cancel = x.am.Cancel ? "Cancelled" : "Active",
                                    ProcessName = p != null ? p.ProcessName : string.Empty,
                                    Remark = x.am.Remark,
                                    CreatedBy = x.am.CreatedBy,
                                    CreatedDate = x.am.CreatedDate
                                })
                    .OrderBy(vm => vm.RecNo)
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, $"GetAssemblyModifyTrackByAssyId failed for AssyId {assyId}");
                throw;
            }
        }

        public async Task ConvertBOMToPRAsync(int mainAssyId, List<AssemblyDefVM> bomRows)
        {
            var now = DateTime.Now;
            var currentUser = await _userService.GetUsernameAsync();

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var suffix = FinancialYearHelper.GetFinancialYearSuffix(now);
                var prNo = await _unitOfWork.MaterialReqs.GetLastMReqNoAsync(suffix);

                var selectedRows = bomRows
                    .Where(r => r.IsSelected && (r.ReqQty.GetValueOrDefault() > 0))
                    .ToList();

                if (!selectedRows.Any())
                    throw new InvalidOperationException("No selected BOM rows with valid Qty.");


                var prAuthorityExists = await _unitOfWork
                    .UserAuthorities.AnyAsync(x => x.IsPR == true);

                var materialReq = new MaterialReq
                {
                    MReqNo = prNo,
                    Suffix = suffix,
                    MreqDate = now,
                    MreqDateNow = now,
                    NoOfItems = selectedRows.Count,
                    IsPurchOrSubCon = true,
                    IsManual = false,
                    CreatedBy = currentUser,
                    CreatedDate = now,
                    MaterialReqSubs = new List<MaterialReqSub>()
                };

                if (!prAuthorityExists)
                {
                    materialReq.IsAuthorized = true;
                    materialReq.LastApproved = currentUser;
                    materialReq.ApprovedDate = now;
                }
                else
                {
                    materialReq.IsAuthorized = false;
                    materialReq.LastApproved = null;
                    materialReq.ApprovedDate = null;

                    materialReq.IsLevel1 = false;
                    materialReq.IsLevel2 = false;
                    materialReq.IsLevel3 = false;

                    materialReq.Level1Sign = null;
                    materialReq.Level2Sign = null;
                    materialReq.Level3Sign = null;
                }

                materialReq.IsRejected = false;
                materialReq.RejectReason = string.Empty;

                int slNo = 1;

                var itemIds = selectedRows
                    .Where(r => r.ItemId.HasValue)
                    .Select(r => r.ItemId!.Value)
                    .Distinct()
                    .ToList();

                var lastPrices = await _mreqService.GetBulkLastUnitPricesAsync(itemIds, null);

                foreach (var row in selectedRows)
                {
                    decimal unitPrice = 0;

                    if (row.ItemId.HasValue && lastPrices.TryGetValue(row.ItemId.Value, out var price))
                    {
                        unitPrice = price;
                    }

                    if (unitPrice == 0)
                        unitPrice = 1;

                    materialReq.MaterialReqSubs.Add(new MaterialReqSub
                    {
                        SlNo = slNo++,
                        ItemId = row.ItemId!.Value,
                        QtyReq = row.UtilQty!.Value,
                        PurchQty = row.ReqQty!.Value,
                        BalQty = row.ReqQty!.Value,
                        UnitPrice = unitPrice,
                        DueDate = now.AddDays(7),
                        RefBomId = row.Id,
                        MainAssyId = mainAssyId,
                        Remark = row.Remarks
                    });
                }

                await _unitOfWork.MaterialReqs.CreateAsync(materialReq);
                await _unitOfWork.SaveAsync();

                foreach (var row in selectedRows)
                {
                    if (row.Id > 0)
                    {
                        var bomEntity = await _unitOfWork.AssmblyDefs.GetAsync(row.Id);
                        if (bomEntity != null)
                        {
                            bomEntity.PRConvertedQty += row.ReqQty!.Value;
                            bomEntity.BalQty -= row.ReqQty.Value;
                            await _unitOfWork.SaveAsync();
                        }
                    }
                    row.ReqQty = 0;
                    row.IsSelected = false;
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, "ConvertBOMToPR failed.");

                throw new InvalidOperationException(
                    "Failed to convert BOM to PR. Please try again or contact admin.");
            }
        }

        public async Task<SCNGenVM> AddStockFromBOM(int assemblyId,int? subAssyId, int? subAssyId2, int? subAssyId3, List<AssemblyDefVM> bomRows)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var scn = await CreateSCNGenAsync(assemblyId, subAssyId, subAssyId2, subAssyId3, bomRows);

                var scnVM = new SCNGenVM
                {
                    SCNGenId = 0,
                    IsWithBom = scn.IsWithBom,
                    SCNGenNo = scn.SCNGenNo,
                    Suffix = scn.Suffix,
                    SCNGenDate = scn.SCNGenDate,
                    StoreId = scn.StoreId,
                    AssyId = scn.AssyId,
                    SubAssyId = subAssyId,
                    SubAssyId2 = subAssyId2,
                    SubAssyId3 = subAssyId3,
                    ReqQty = scn.ReqQty,
                    CreatedBy = scn.CreatedBy,
                    CreatedDate = scn.CreatedDate,
                    SCNGenSubVMs = scn.SCNGenSubs
                    .Select((sub) => new SCNGenSubVM
                    {
                        SlNo = sub.SlNo,
                        IsFromBOM = sub.IsFromBOM,
                        RefBomId = sub.RefBomId,
                        ItemId = sub.ItemId,
                        Qty = sub.Qty,
                        UtlQty = sub.UtlQty,
                        UnitPrice = sub.UnitPrice == 0 ? 1 : sub.UnitPrice,
                        Remark = sub.Remark,
                        BatchNo = sub.BatchNo,
                        Make = sub.Make,
                        RackNo = sub.RackNo,
                        CostId = sub.CostId
                    })
                    .ToList()
                };

                var screen = await _unitOfWork.Screens.GetQueryable()
                    .FirstOrDefaultAsync(x => x.ScreenName == "Stock-Add");

                if (screen == null)
                    throw new InvalidOperationException("Screen 'Stock-Add' not found. Cannot determine screen code.");

                int screenCode = screen.ScreenCode;

                var savedSCN = await _scnGenService.UpsertSCNAsync(scnVM, screenCode);

                foreach (var row in bomRows.Where(r => r.IsSelected && r.ReqQty > 0 && r.ItemId.HasValue))
                {
                    var existingItem = await _unitOfWork.AssmblyDefs.GetAsync(row.Id);
                    if (existingItem != null)
                    {
                        existingItem.BalQty -= row.ReqQty.GetValueOrDefault();
                        existingItem.StockConvertedQty += row.ReqQty.GetValueOrDefault();
                        await _unitOfWork.AssmblyDefs.UpdateAsync(existingItem);
                        await _unitOfWork.SaveAsync();
                    }
                }

                await transaction.CommitAsync();

                return savedSCN;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logs.LogDeveloperError(ex, $"Failed to generate and save SCN for AssemblyId: {assemblyId}");
                throw new InvalidOperationException("Failed to create SCN. Please try again.");
            }
        }

        private async Task<SCNGen> CreateSCNGenAsync(int assemblyId,int? subAssyId, int? subAssyId2, int? subAssyId3, List<AssemblyDefVM> bomRows)
        {
            string suffix = FinancialYearHelper.GetFinancialYearSuffix(DateTime.Now);
            string scnGenNo = await _scnGenService.GetSCNGenNumberAsync(suffix);
            string currentUser = await _userService.GetUsernameAsync();

            // 🔹 Pre-fetch item prices
            var itemIds = bomRows
                .Where(b => b.ItemId.HasValue && b.IsSelected && b.ReqQty > 0)
                .Select(b => b.ItemId!.Value)
                .Distinct()
                .ToList();

            var unitPrices = await _scnGenService.GetBulkLastUnitPricesAsync(itemIds);

            var scn = new SCNGen
            {
                SCNGenNo = scnGenNo,
                Suffix = suffix,
                SCNGenDate = DateTime.Now,
                StoreId = 1,
                IsWithBom = true,
                AssyId = assemblyId,
                SubAssyId = subAssyId,
                SubAssyId2 = subAssyId2,
                SubAssyId3 = subAssyId3,
                ReqQty = 1,
                NoOfItems = itemIds.Count,
                CreatedBy = currentUser,
                CreatedDate = DateTime.Now
            };

            int slNo = 1;

            foreach (var item in bomRows)
            {
                if (!item.IsSelected || item.ReqQty <= 0 || !item.ItemId.HasValue)
                    continue;

                var sub = new SCNGenSub
                {
                    SCNGenId = scn.SCNGenId,
                    IsFromBOM = true,
                    RefBomId = item.Id,
                    SlNo = slNo++,
                    ItemId = item.ItemId,
                    Qty = item.ReqQty.GetValueOrDefault(),
                    UtlQty = item.UtilQty.GetValueOrDefault(),
                    UnitPrice = unitPrices.TryGetValue(item.ItemId.Value, out var price) ? price : 1m,
                    Remark = item.Remarks ?? string.Empty
                };

                scn.SCNGenSubs.Add(sub);
            }

            return scn;
        }

    }
}
