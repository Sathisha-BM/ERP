using IQSMART.Shared.Data.Planning;
using IQSMART.Shared.Repository.IRepository.IDcRunninigNo;
using IQSMART.Shared.Repository.IRepository.IInspectionRepository.IFinalInspection;
using IQSMART.Shared.Repository.IRepository.IInspectionRepository.IIncomingInspectionRepository;
using IQSMART.Shared.Repository.IRepository.IInspectionRepository.IMasterInspection;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IMaterialIssueNoteRepository;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IStockAdditionRepository;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IStoreInterTransferRepository;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IToolCribIssueRepo;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IToolCribReturnRepo;
using IQSMART.Shared.Repository.IRepository.IinvoiceRunningNo;
using IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IBreakdownMaintenance;
using IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.ICalibrationHistoryAndMaintenance;
using IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IMaintenanceProcess;
using IQSMART.Shared.Repository.IRepository.IMaintenanceRepository.IMaintenanceSchedule;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccounts;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccountsRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdmins;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.ICompany;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGenerals;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResource_Master;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.ITermsAndConditions;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IMaterialRequisitionRepo;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseGRN_Repository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseInvoice_Repository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchaseSCN_Repository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchOrSubConPoRepository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.IPurchOrSubConRepository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubConINVoiceRepository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubContractDCOutRepository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubContractGRNRepository;
using IQSMART.Shared.Repository.IRepository.IOutSourcingRepository.ISubContractSCNRepository;
using IQSMART.Shared.Repository.IRepository.IPlanningRepository;
using IQSMART.Shared.Repository.IRepository.IPlanningRepository.IJobOrderRepo;
using IQSMART.Shared.Repository.IRepository.IPlanningRepository.IRouteCardRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionCompRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionIssueWOAssyRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionLogRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionReturnAssyRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionSCNAssyRepo;
using IQSMART.Shared.Repository.IRepository.IPurchaseAndSubConRepository.IPurchQuote;
using IQSMART.Shared.Repository.IRepository.IReportRepository.ITrackReportRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IContractReviewRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ICreditNote_Repository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IExportInvoiceRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ILabourDcOutgoing_Repository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ILabourGRN_Repository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ILabourSCN_Repository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgInvoice;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgLeads;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgQuotation;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IPerformaInvoiceRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesDCRepoditory;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesEnquiry;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesFesiblityRepoSitory;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesPoRepository;
using IQSMART.Shared.Repository.IRepository.ISettingsRepository;
using IQSMART.Shared.Repository.IRepository.IUtilitiesRepository;
using Microsoft.EntityFrameworkCore.Storage;

namespace IQSMART.Shared.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> SaveAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        void DetachEntity<TEntity>(TEntity entity) where TEntity : class;

        //Screen management
        IPrintSettingRepository PrintSettings { get; }
        IScreenManagementRepository ScreenManagements { get; }
        IScreenRepository Screens { get; }
        ITermsAndConditionsRepository TermsAndConditions { get; }
        IStoreMapRepository StoreMaps { get; }
        IProductionLogSettingRepository ProductionLogSettings { get; }
        IInspectionSettingsRepository InspectSettings { get; }

        //Utilities
        ICorrespondanceRepository Correspondances { get; }

        //Admin
        IUserRepository Users { get; }
        IUserRightsRepository UserRights { get; }
        IUserAuthorityRepository UserAuthorities { get; }

        //Inventory - Item
        ICategoryRepository Categories { get; }
        IUOMRepository UOMs { get; }
        IItemRepository ItemRepositories { get; }
        IItemCustomerAssignRepository ItemCustomerAssigns { get; }
        IHSNMasterRepository HSNMasters { get; }
        IItemProductAssignRepository ItemProductAssigns { get; }
        IStoreRepository Stores { get; }
        IRawMaterialRepository RawMaterial { get; }
        IFactorRepository Factors { get; }
        IProcessRepository Processes { get; }
        IMachineRepository Machines { get; }
        IGroupingRepository Groupings { get; }
        IGroupingSubRepository GroupingSubs { get; }
        IAssemblyRepository AssmblyDefs { get; }
        IAssemblyModifyRepository AssemblyModifies { get; }
        ICompMasterRepository CompMasters { get; }
        IItemSubRepository ItemSubs { get; }
        IProcessFlowChartRepository ProcessFlowCharts { get; }


        //General
        IStateRepository States { get; }
        IVendorRepository Vendors { get; }
        ICustomerRepository Customers { get; }
        ICustomerIndirectRepository CustomerIndirects { get; }
        IContactPersonRepository ContactPersons { get; }
        IVendorContactRepository VendorContacts { get; }
        IVendorInDirectRepository VendorInDirects { get; }


        //Accounts
        IExpenseRepository Expenses { get; }
        ICurrencyRepository Currencyis { get; }
        IIncomeRepository Incomes { get; }
        ICurrencyTodayRepository CurrencyTodays { get; }
        IBanksRepository Banks { get; }
        IProjectTypeMasterRepository ProjectTypeMasters { get; }
        ICostCenterRepository CostCenters { get; }



        //Human Resource
        IStaffRepository Staffs { get; }
        IStaffEducationRepository StaffEducations { get; }
        IStaffEmergencyRepository StaffEmergencys { get; }
        IStaffFamilyDetailRepository StaffFamilyDetails { get; }
        IHolidayListRepository HolidayLists { get; }
        ILeaveTypeRepository LeaveTypes { get; }
        IEmployeeLeaveBalanceRepository EmployeeLeaveBalances { get; }
        ILeaveApplicationRepository LeaveApplications { get; }
        IDailyLeaveRecordRepository DailyLeaveRecords { get; }
        IShiftAllocationRepository ShiftAllocations { get; }


        //Company
        ICompanyRepository Companies { get; }


        //Sales and labour
        ILeadsRepository Leads { get; }
        IEnquirySalesRepository EnquirySaless { get; }
        IEnquirySalesSubRepository EnquirySalesSubs { get; }
        IEnquiryFeasibilityRepository EnquiryFeasibilities { get; }
        IEnquiryFeasibilitySubRepository EnquiryFeasibilitySubs { get; }

        IMfgQuoteRepository MfgQuotes { get; }
        IMfgQuoteSubRepository MfgQuoteSubs { get; }
        IMfgPoTypeRepository PoTypes { get; }
        IMfgPoRepository MfgPos { get; }
        IMfgPoSubRepository MfgPoSubs { get; }
        IAssyPOCompTrackerRepository AssyPOCompTrackers { get; }

        //ContractReview
        IContractReviewRepository ContractReviews { get; }
        IContractReviewSubRepository ContractReviewSubs { get; }
        IContractReviewMasterRepository ContractReviewMasters { get; }

        IPerformaInvRepository PerformaInvs { get; }
        IPerformaInvSubRepository PerformaInvSubs { get; }
        IMfgDcRepository MfgDcs { get; }
        IMfgDcSubRepository MfgDcSubs { get; }

        IMfgInvRepository MfgInvs { get; }
        IMfgInvSubRepository MfgInvSubs { get; }

        IExpInvRepository ExpInvs { get; }
        IExpInvSubRepository ExpInvSubs { get; }


        // ===== Labour ======
        ILabourGRNRepository LabourGRNs { get; }
        ILabourGRNSubRepository LabourGRNSubs { get; }

        ILabourSCNRepository LabourSCNs { get; }
        ILabourSCNSubRepository LabourSCNSubs { get; }

        ILabourDcOutgoingRepository LabourDcOutgoings { get; }
        ILabourDcOutgoingSubRepository LabourDcOutgoingSubs { get; }
        ILabourDcReturnCompTrackRepository LabourDcReturnCompTracks { get; }

        ILabInvRepository LabInvs { get; }
        ILabInvSubRepository LabInvSubs { get; }

        //CreditNote--------------------------
        ICreditNoteRepository CreditNotes { get; }
        ICreditNoteSubRepository CreditNoteSubs { get; }


        //Out-Sourcing
        IMaterialReqRepository MaterialReqs { get; }
        IMaterialReqSubRepository MaterialReqSubs { get; }

        IEnquiryPurchaseRepository EnquiryPurchases { get; }
        IEnquiryPurchaseSubRepository EnquiryPurchaseSubs { get; }
        IPurchaseQuoteRepository PurchaseQuotes { get; }
        IPurchaseQuoteSubRepository PurchaseQuotesSubs { get; }

        IEnquiryPurchaseVendorAssignRepository EnquiryPurchaseVendorAssigns { get; }
        IPurchPoRepository PurchPos { get; }
        IPurchPoSubRepository PurchPoSubs { get; }

        IPurchaseGRNRepository PurchaseGRNs { get; }
        IPurchaseGRNSubRepository PurchaseGRNSubs { get; }

        IPurchaseSCNRepository PurchaseSCNs { get; }
        IPurchaseSCNSubRepository PurchaseSCNSubs { get; }

        IPurchaseInvoiceRepository PurchaseInvoices { get; }
        IPurchaseInvoiceSubRepository PurchaseInvoiceSubs { get; }

        ISubConDCOutRepository SubConDCOuts { get; }
        ISubConDCOutSubRepository SubConDCOutSubs { get; }

        ISubConGRNRepository SubConGRNs { get; }
        ISubConGRNSubRepository SubConGRNSubs { get; }
        ISubConGRNTrackRepository SubConGRNTracks { get; }

        ISubConSCNRepository SubConSCNs { get; }
        ISubConSCNSubRepository SubConSCNSubs { get; }

        ISubConInvRepository SubConInvs { get; }
        ISubConInvSubRepository SubConInvSubs { get; }

        //Inventory-Stock
        ISCNGenRepository SCNGens { get; }
        ISCNGenSubRepository SCNGenSubs { get; }

        IMaterialIssueNoteRepository MINs { get; }
        IMaterialIssueNoteSubRepository MINSubs { get; }

        IStockAddRepository StockAdds { get; }
        IStockIssueRepository StockIssues { get; }
        IStockIssueTrackRepository StockIssueTracks { get; }

        IToolCribIssueRepository ToolCribIssues { get; }
        IToolCribIssueSubRepository ToolCribIssueSubs { get; }
        IToolCribReturnRepository ToolCribReturns { get; }
        IToolCribReturnSubRepository ToolCribReturnSubs { get; }

        IStoreInterTransRepository StoreInterTrans { get; }
        IStoreInterTransSubRepository StoreInterTransSubs { get; }

        //Planning
        IApprovalHistoryRepository ApprovalHistories { get; }
        IJobOrderRepository JobOrders { get; }
        IJobOrderSubRepository JobOrderSubs{ get; }

        IRcReleaseRepository RcReleases { get; }
        IRcReleaseSubRepository RcReleaseSubs { get; }

        IRouteCardRepository RouteCards { get; }
        IRouteCardSubRepository RouteCardSubs { get; }


        IProductionIssueAssyRepository ProductionIssueAssys { get; }
        IProductionIssueAssySubRepository ProductionIssueAssySubs { get; }

        IProductionReturnAssyRepository ProductionReturnAssys { get; }
        IProductionReturnAssySubRepository ProductionReturnAssySubs { get; }
        IProductionReturnAssyTrackRepository ProductionReturnAssyTracks { get; }

        IProductionSCNAssyRepository ProductionSCNAssys { get; }
        IProductionSCNAssySubRepository ProductionSCNAssySubs { get; }

        IProductionLogRepository ProductionLogs { get; }
        IProductionLogSubRepository ProductionLogSubs { get; }

        IProductionIssueCompRepository ProductionIssueComps { get; }
        IProductionIssueCompSubRepository ProductionIssueCompSubs { get; }

        IProductionReturnCompRepository  ProductionReturnComps { get; }
        IProductionReturnCompSubRepository  ProductionReturnCompSubs { get; }
        IProductionReturnCompTrackRepository ProductionReturnCompTracks { get; }

        IProductionSCNCompRepository ProductionSCNComps { get; }
        IProductionSCNCompSubRepository ProductionSCNCompSubs { get; }

        //Maintenance 
        IMaintenanceScheduleRepository MaintenanceSchedules { get; }
        IMaintenanceProcessRepository MaintenanceProcesses { get; }
        IBreakdownMaintenanceRepository BreakdownMaintenances { get; }
        IInstrumentDetailsRepository AllInstrumentDetails { get; }
        ICalibrationHistoryRepository CalibrationHistories { get; }


        //Inspection and Quality
        IDefectInfoRepository DefectInfos { get; }
        IMasterInspectionRepository MasterInspections { get; }
        IInspectionRefRepository InspectionRefs { get; }

        IFinalInspectionRepository FinalInspections { get; }
        IFinalInspectionRefRepository FinalInspectionRefs { get; }

        IIncomingInspectionRepository IncomingInspections { get; }
        IIncomingInspectionRefRepository IncomingInspectionRefs { get; }


        IDcRunningNumberRepository DcRunningNumbers { get; }

        IInvoiceAutoRunningNumberRepository InvoiceAutoRunningNumbers { get; }

        IAssemblyChargeRepository AssemblyCharges { get; }



        // Track Reports

        ILabourTrackRepository LabourTracks { get; }


    }
}
