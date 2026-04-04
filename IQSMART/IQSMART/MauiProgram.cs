
using IQSMART.Services;
using IQSMART.Shared.Authentication;
using IQSMART.Shared.BusinessLayer.BusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.EInvoiceAPIService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IEInvoiceAPI;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInspectionService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ILabourServices;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ILeadservice;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMaintenanceService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAccountsService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAdminService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IHRMasterservice;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IMaterialRequisitionService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchase_Invoice_Service;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchaseGRN_Service;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchaseSCNService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchOrSubConEnquiryService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.IPurchOrSubConPoService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.ISubContractDcOutservice;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.ISubContractGRNService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.ISubContractInvoiceService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IOutSourcingService.ISubContractSCNService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPlanningService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IProductionService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IPurchaseService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IReportService.ITrackReportService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService.IEnquiryFesibility;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISettingsService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IStockAddIss_Position;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IStoredProcedure_Service;
using IQSMART.Shared.BusinessLayer.BusinessService.InspectionService;
using IQSMART.Shared.BusinessLayer.BusinessService.InventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.InventoryService.StockAddIss_Position;
using IQSMART.Shared.BusinessLayer.BusinessService.LabourServices;
using IQSMART.Shared.BusinessLayer.BusinessService.LeadService;
using IQSMART.Shared.BusinessLayer.BusinessService.MaintenanceService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.AccountsService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.AdminService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.GeneralService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.HRMasterService;
using IQSMART.Shared.BusinessLayer.BusinessService.MasterService.InventoryService;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.MaterialRequisitionService;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.Purchase_Invoice_Service;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.PurchaseGRN_Service;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.PurchaseSCN_Service;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.PurchOrSubConEnquiryService;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.PurchOrSubConPoService;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.SubContractDcOutService;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.SubContractGRNService;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.SubContractInvoiceService;
using IQSMART.Shared.BusinessLayer.BusinessService.OutSourcingService.SubContractSCNService;
using IQSMART.Shared.BusinessLayer.BusinessService.PlanningService;
using IQSMART.Shared.BusinessLayer.BusinessService.ProductionService;
using IQSMART.Shared.BusinessLayer.BusinessService.PurchaseService;
using IQSMART.Shared.BusinessLayer.BusinessService.ReportService.TrackReportService;
using IQSMART.Shared.BusinessLayer.BusinessService.SalesService;
using IQSMART.Shared.BusinessLayer.BusinessService.SalesService.EnqiryFeasibility;
using IQSMART.Shared.BusinessLayer.BusinessService.SettingsService;
using IQSMART.Shared.BusinessLayer.BusinessService.StoredProcedure_Service;
using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Mappings;
using IQSMART.Shared.Repository;
using IQSMART.Shared.Repository.InventoryStockRepository;
using IQSMART.Shared.Repository.InventoryStockRepository.StockAdditionRepository;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository;
using IQSMART.Shared.Repository.IRepository.IInventoryStockRepository.IStockAdditionRepository;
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
using IQSMART.Shared.Repository.IRepository.IPlanningRepository;
using IQSMART.Shared.Repository.IRepository.IPlanningRepository.IRouteCardRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionIssueWOAssyRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionReturnAssyRepo;
using IQSMART.Shared.Repository.IRepository.IProductionRepository.IProductionSCNAssyRepo;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgInvoice;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgLeads;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgQuotation;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IPerformaInvoiceRepository;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesDCRepoditory;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesEnquiry;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesPoRepository;
using IQSMART.Shared.Repository.IRepository.ISettingsRepository;
using IQSMART.Shared.Repository.IRepository.IUtilitiesRepository;
using IQSMART.Shared.Repository.MasterRepository.Accounts;
using IQSMART.Shared.Repository.MasterRepository.AdminRepository;
using IQSMART.Shared.Repository.MasterRepository.Admins;
using IQSMART.Shared.Repository.MasterRepository.Company;
using IQSMART.Shared.Repository.MasterRepository.ExpenseRepository;
using IQSMART.Shared.Repository.MasterRepository.GeneralRepository;
using IQSMART.Shared.Repository.MasterRepository.Generals;
using IQSMART.Shared.Repository.MasterRepository.HumanResourceMaster;
using IQSMART.Shared.Repository.MasterRepository.Items;
using IQSMART.Shared.Repository.MasterRepository.ItemsRepository;
using IQSMART.Shared.Repository.MasterRepository.MasterSettings;
using IQSMART.Shared.Repository.MasterRepository.TermsAndCondition;
using IQSMART.Shared.Repository.PlanningRepository;
using IQSMART.Shared.Repository.PlanningRepository.RouteCardRepo;
using IQSMART.Shared.Repository.ProductionRepository.ProductionIssueWOAssyRepo;
using IQSMART.Shared.Repository.ProductionRepository.ProductionReturnAssyRepo;
using IQSMART.Shared.Repository.ProductionRepository.ProductionSCNAssyRepo;
using IQSMART.Shared.Repository.SalesAndLabourRepository.MfgInvoice;
using IQSMART.Shared.Repository.SalesAndLabourRepository.MfgLeads;
using IQSMART.Shared.Repository.SalesAndLabourRepository.MfgQuotation;
using IQSMART.Shared.Repository.SalesAndLabourRepository.PerformaInvoiceRepository;
using IQSMART.Shared.Repository.SalesAndLabourRepository.SalesDCRepository;
using IQSMART.Shared.Repository.SalesAndLabourRepository.SalesEnquiry;
using IQSMART.Shared.Repository.SalesAndLabourRepository.SalesPoRepository;
using IQSMART.Shared.Repository.SettingsRepository;
using IQSMART.Shared.Repository.UtilitiesRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.Services.MultiCompanyService;
using IQSMART.Shared.Services.ReportViewer;
using IQSMART.Shared.ViewModels.OutSourcingViewModel.PurchPoVM;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;

namespace IQSMART
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // =========================
            // Dependency Registrations
            // =========================

            //Report Service
            builder.Services.AddScoped<ReportService>();


            // Tenant-aware context factory
            builder.Services.AddScoped<ITenantProvider, TenantProvider>();
            builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();
            builder.Services.AddScoped<ExcelExportService>();
            builder.Services.AddScoped<IExcelTemplateService, ExcelTemplateService>();


            // Tenant-aware ApplicationDbContext (created via factory)
            builder.Services.AddScoped<ApplicationDbContext>(sp =>
            {
                var factory = sp.GetRequiredService<ITenantDbContextFactory>();
                return factory.CreateDbContext();
            });

            //Report Service

            builder.Services.AddScoped<ReportService>();

            builder.Services.AddScoped<IPathProvider, DesktopPathProvider>();


            // Master Database (Cloud or Local)
            // Uncomment the one you want

            //builder.Services.AddDbContext<MasterDbContext>(options =>
            //    options.UseSqlServer("Server=154.61.76.112,1533;Database=IQSmartDb_Master;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true;"));

            builder.Services.AddDbContext<MasterDbContext>(options =>
                options.UseSqlServer("Server=DESKTOP-ELJD9FR\\SQLEXPRESS;Database=IQSmartDb_Master;User Id=sa;Password=aDMIN@123;TrustServerCertificate=True;MultipleActiveResultSets=true;"));

            //builder.Services.AddDbContext<MasterDbContext>(options =>
            //    options.UseSqlServer("Server=VK-7-HP\\SQLEXPRESS;Database=IQSmartDb_Master;User Id=sa;Password=aDMIN@123;TrustServerCertificate=True;MultipleActiveResultSets=true;"));

            // Core Libraries
            builder.Services.AddMudServices();


            // HttpClient with timeout
            builder.Services.AddScoped<HttpClient>(sp =>
            {
                return new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };
            });

            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
            builder.Services.AddScoped<CurrentUserService>();
            builder.Services.AddScoped<IColumnPreferenceService, ColumnPreferenceService>();
            builder.Services.AddScoped<ILoggingService, FileLoggingService>();
            builder.Services.AddScoped<ICorrespondanceRepository, CorrespondanceRepository>();
            builder.Services.AddScoped<IFileUploadService, MauiFileUploadService>();
            builder.Services.AddSingleton<IFileOpener, DesktopFileOpener>();

            // Register AutoMapper: scan the assembly that contains MappingProfileMarker
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(MappingProfileMarker).Assembly);
            });

            // Repository & UnitOfWork
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // =========================
            // Repositories
            // =========================

            // Screen & User
            builder.Services.AddScoped<IScreenRepository, ScreenRepository>();
            builder.Services.AddScoped<IScreenManagementRepository, ScreenManagementRepository>();

            builder.Services.AddScoped<IStoredProcedureService, StoredProcedureService>();

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserRightsRepository, UserRightsRepository>();
            builder.Services.AddScoped<IUserAuthorityRepository, UserAuthorityRepository>();

            // Master Data
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IUOMRepository, UOMRepository>();
            builder.Services.AddScoped<IStoreRepository, StoreRepository>();
            builder.Services.AddScoped<IRawMaterialRepository, RawMaterialRepository>();
            builder.Services.AddScoped<IFactorRepository, FactorRepository>();
            builder.Services.AddScoped<IProcessRepository, ProcessRepository>();
            builder.Services.AddScoped<IMachineRepository, MachineRepository>();
            builder.Services.AddScoped<IGroupingRepository, GroupingRepository>();
            builder.Services.AddScoped<IGroupingSubRepository, GroupingSubRepository>();
            builder.Services.AddScoped<IItemRepository, ItemRepository>();
            builder.Services.AddScoped<IHSNMasterRepository, HSNMasterRepository>();
            builder.Services.AddScoped<IItemProductAssignRepository, ItemProductAssignRepository>();
            builder.Services.AddScoped<IAssemblyRepository, AssemblyRepository>();
            builder.Services.AddScoped<ICompMasterRepository, CompMasterRepository>();
            builder.Services.AddScoped<IItemSubRepository, ItemSubRepository>();
            builder.Services.AddScoped<IProcessFlowChartRepository, ProcessFlowChartRepository>();
            builder.Services.AddScoped<IStateRepository, StateRepository>();

            // Customer & Vendor
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<ICustomerIndirectRepository, CustomerIndirectRepository>();
            builder.Services.AddScoped<IContactPersonRepository, ContactPersonRepository>();
            builder.Services.AddScoped<IVendorRepository, VendorRepository>();
            builder.Services.AddScoped<IVendorContactRepository, VendorContactRepository>();
            builder.Services.AddScoped<IVendorInDirectRepository, VendorInDirectRepository>();

            // Finance
            builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
            builder.Services.AddScoped<IIncomeRepository, IncomeRepository>();
            builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            builder.Services.AddScoped<ICurrencyTodayRepository, CurrencyTodayRepository>();
            builder.Services.AddScoped<IBanksRepository, BanksRepository>();
            builder.Services.AddScoped<ICostCenterRepository, CostCenterRepository>();

            // HR
            builder.Services.AddScoped<IStaffRepository, StaffRepository>();
            builder.Services.AddScoped<IStaffFamilyDetailRepository, StaffFamilyDetailRepository>();
            builder.Services.AddScoped<IStaffEducationRepository, StaffEducationRepository>();
            builder.Services.AddScoped<IStaffEmergencyRepository, StaffEmergencyRepository>();
            builder.Services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
            builder.Services.AddScoped<IEmployeeLeaveBalanceRepository, EmployeeLeaveBalanceRepository>();
            builder.Services.AddScoped<ILeaveApplicationRepository, LeaveApplicationRepository>();
            builder.Services.AddScoped<IDailyLeaveRecordRepository, DailyLeaveRecordRepository>();
            builder.Services.AddScoped<IShiftAllocationRepository, ShiftAllocationRepository>();
            builder.Services.AddScoped<IHolidayListRepository, HolidayListRepository>();

            // Company
            builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
            builder.Services.AddScoped<IProjectTypeMasterRepository, ProjectTypeMasterRepository>();

            // Sales & Lead
            builder.Services.AddScoped<ILeadsRepository, LeadsRepository>();
            builder.Services.AddScoped<IEnquirySalesRepository, EnquirySalesRepository>();
            builder.Services.AddScoped<IEnquirySalesSubRepository, EnquirySalesSubRepository>();
            builder.Services.AddScoped<IMfgQuoteRepository, MfgQuoteRepository>();
            builder.Services.AddScoped<IMfgQuoteSubRepository, MfgQuoteSubRepository>();
            builder.Services.AddScoped<IMfgPoRepository, MfgPoRepository>();
            builder.Services.AddScoped<IMfgPoSubRepository, MfgPoSubRepository>();

            builder.Services.AddScoped<IContractReviewService, ContractReviewService>();

            builder.Services.AddScoped<IPerformaInvRepository, PerformaInvRepository>();
            builder.Services.AddScoped<IPerformaInvSubRepository, PerformaInvSubRepository>();

            builder.Services.AddScoped<IMfgDcRepository, MfgDcRepository>();
            builder.Services.AddScoped<IMfgDcSubRepository, MfgDcSubRepository>();

            builder.Services.AddScoped<IMfgInvRepository, MfgInvRepository>();
            builder.Services.AddScoped<IMfgInvSubRepository, MfgInvSubRepository>();

            //Inventory - Stock
            builder.Services.AddScoped<IStockAddIssPosition, StockAddIssPosition>();

            builder.Services.AddScoped<ISCNGenRepository, SCNGenRepository>();
            builder.Services.AddScoped<ISCNGenSubRepository, SCNGenSubRepository>();
            builder.Services.AddScoped<IStockAddRepository, StockAddRepository>();
            builder.Services.AddScoped<IStockIssueRepository, StockIssueRepository>();

            builder.Services.AddScoped<IStoreInterTransService, StoreInterTransService>();

            // Approval
            builder.Services.AddScoped<IApprovalHistoryRepository, ApprovalHistoryRepository>();

            //Planning
            builder.Services.AddScoped<IRouteCardRepository, RouteCardRepository>();
            builder.Services.AddScoped<IRouteCardSubRepository, RouteCardSubRepository>();

            builder.Services.AddScoped<IProductionIssueAssyRepository, ProductionIssueAssyRepository>();
            builder.Services.AddScoped<IProductionIssueAssySubRepository, ProductionIssueAssySubRepository>();

            builder.Services.AddScoped<IProductionReturnAssyRepository, ProductionReturnAssyRepository>();
            builder.Services.AddScoped<IProductionReturnAssySubRepository, ProductionReturnAssySubRepository>();

            builder.Services.AddScoped<IProductionSCNAssyRepository, ProductionSCNAssyRepository>();
            builder.Services.AddScoped<IProductionSCNAssySubRepository, ProductionSCNAssySubRepository>();

            // Terms & Correspondence
            builder.Services.AddScoped<ITermsAndConditionsRepository, TermsAndConditionsRepository>();
            builder.Services.AddScoped<ICorrespondanceRepository, CorrespondanceRepository>();
            builder.Services.AddScoped<IStoreMapRepository, StoreMapRepository>();

            // =========================
            // Services
            // =========================

            builder.Services.AddScoped<ForeignKeyUsageChecker>();


            //BarCode And QR Code
            builder.Services.AddScoped<BarcodeService>();

            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserAuthorityService, UserAuthorityservice>();
            builder.Services.AddScoped<IUserRightService, UserRightService>();


            builder.Services.AddScoped<IStoreService, StoreService>();
            builder.Services.AddScoped<IHSNService, HSNService>();
            builder.Services.AddScoped<IRawMaterialService, RawMaterialService>();
            builder.Services.AddScoped<IProcessService, ProcessService>();
            builder.Services.AddScoped<IFactorservice, FactorService>();
            builder.Services.AddScoped<IGroupingService, GroupingService>();
            builder.Services.AddScoped<IMachineService, MachineService>();

            // Accounts Service
            builder.Services.AddScoped<IExpenseService, ExpenseService>();
            builder.Services.AddScoped<IIncomeService, IncomeService>();
            builder.Services.AddScoped<ICurrencyService, CurrencyService>();

            // HumanResource Service
            builder.Services.AddScoped<ILeaveTypeService, LeaveTypeService>();
            builder.Services.AddScoped<IEmployeeLeavebalanceService, EmployeeLeavebalanceService>();
            builder.Services.AddScoped<IShiftAllocationService, ShiftAllocationService>();




            builder.Services.AddScoped<IPrintSettingService, PrintSettingService>();
            builder.Services.AddScoped<IProdLogSettingsService, ProdLogSettingService>();

            builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            builder.Services.AddScoped<IVendorService, VendorService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();

            builder.Services.AddScoped<IItemService, ItemService>();
            builder.Services.AddScoped<ICostCenterService, CostCenterService>();

            builder.Services.AddScoped<IAssemblyDefService, AssemblyDefService>();

            builder.Services.AddScoped<ICommonService, CommonService>();
            builder.Services.AddScoped<ICalculationService, CalculationService>();
            builder.Services.AddScoped<ILeaveApplicationService, LeaveApplicationService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IBankService, BankService>();
            builder.Services.AddScoped<ICompanyService, CompanyService>();
            builder.Services.AddScoped<ITermsAndConditionsService, TermsAndConditionsService>();

            builder.Services.AddScoped<ILeadService, LeadService>();
            builder.Services.AddScoped<IEnquirySalesService, EnquirySalesService>();
            builder.Services.AddScoped<IEnqiryFeasibilityService, EnqiryFeasibilityService>();

            builder.Services.AddScoped<IMfgQuotationService, MfgQuotationService>();
            builder.Services.AddScoped<IMfgPoService, MfgPoService>();
            builder.Services.AddScoped<IContractReviewService, ContractReviewService>();

            builder.Services.AddScoped<IPerformaInvService, PerformaInvService>();
            builder.Services.AddScoped<IMfgDcService, MfgDcService>();

            builder.Services.AddScoped<IMfgInvService, MfgInvService>();
            builder.Services.AddScoped<IExpInvService, ExpInvService>();

            builder.Services.AddScoped<ILabourDcOutgoingService, LabourDcOutgoingService>();
            builder.Services.AddScoped<ILabourGRNService, LabourGRNService>();
            builder.Services.AddScoped<ILabourSCNService, LabourSCNService>();
            builder.Services.AddScoped<ILabourInvoiceService, LabourInvoiceService>();

            builder.Services.AddScoped<ICreditNoteService, CreditNoteService>();

            //OutSourcing Service
            builder.Services.AddScoped<IMaterialReqService, MaterialReqService>();
            builder.Services.AddScoped<IEnquiryPurchaseService, EnquiryPurchaseService>();
            builder.Services.AddScoped<IPurchaseQuoteService, PurchaseQuoteService>();
            builder.Services.AddScoped<IPurchPoService, PuchPoService>();
            builder.Services.AddScoped<PoSelectionService>();

            builder.Services.AddScoped<IPurchaseGRNService, PurchaseGRNService>();
            builder.Services.AddScoped<IPurchaseSCNService, PurchaseSCNService>();
            builder.Services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();

            builder.Services.AddScoped<ISubConDcOutService, SubConDcOutService>();
            builder.Services.AddScoped<ISubConGRNService, SubConGRNService>();
            builder.Services.AddScoped<ISubConSCNService, SubConSCNService>();
            builder.Services.AddScoped<ISubConInvService, SubConInvService>();

            //Inventory -Stock Service
            builder.Services.AddScoped<ISCNGenService, SCNGenService>();
            builder.Services.AddScoped<IStockManagerService, StockManagerService>();
            builder.Services.AddScoped<IMINService, MINService>();

            builder.Services.AddScoped<IToolCribIssueService, ToolCribIssueService>();
            builder.Services.AddScoped<IToolCribReturnService, ToolCribReturnService>();

            //Planning -Service
            builder.Services.AddScoped<IApprovalService, ApprovalService>();
            builder.Services.AddScoped<IMaterialReqAnalysisService, MaterialReqAnalysisService>();
            builder.Services.AddScoped<IJobOrderService, JobOrderService>();

            builder.Services.AddScoped<IRcReleaseService, RcReleaseService>();
            builder.Services.AddScoped<IRouteCardService, RouteCardService>();
            builder.Services.AddScoped<IProcessLogService, ProcessLogService>();


            //production Service
            builder.Services.AddScoped<IProductionIssueAssyService, ProductionIssueAssyService>();
            builder.Services.AddScoped<IProductionReturnAssyService, ProductionReturnAssyService>();
            builder.Services.AddScoped<IProductionSCNAssyservice, ProductionSCNAssyService>();

            builder.Services.AddScoped<IProductionLogService, ProductionLogService>();

            builder.Services.AddScoped<IProductionIssueCompService, ProductionIssueCompService>();
            builder.Services.AddScoped<IProductionReturnCompService, ProductionReturnCompService>();
            builder.Services.AddScoped<IProductionSCNCompService, ProductionSCNCompService>();

            //Settings service
            builder.Services.AddScoped<IStoreMappingService, StoreMapService>();

            //Maintainance Services
            builder.Services.AddScoped<IMaintenanceScheduleService, MaintenanceScheduleService>();
            builder.Services.AddScoped<IMaintenanceProcessService, MaintenanceProcessService>();
            builder.Services.AddScoped<IBreakdownMaintenanceService, BreakdownMaintenanceService>();
            builder.Services.AddScoped<ICalibrationHistoryAndMaintenanceService, CalibrationHistoryAndMaintenanceService>();


            //Inspection Services
            builder.Services.AddScoped<IMasterInspectionService, MasterInspectionService>();
            builder.Services.AddScoped<IFinalInspectionService, FinalInspectionService>();
            builder.Services.AddScoped<IIncomingInspectionService, IncomingInspectionService>();
            builder.Services.AddScoped<IDefectInfoService, DefectInfoService>();

            builder.Services.AddScoped<IAssemblyRequirementService, AssemblyRequirementService>();

            builder.Services.AddScoped<IInspectionSettingsService, InspectionSettingsService>();


            //Eway
            builder.Services.AddScoped<IEWayDatabaseService, EWayDatabaseService>();
            //EInvoice
            builder.Services.AddScoped<IEinvoiceDatabaseService, EinvoiceDatabaseService>();

            //SNS
             builder.Services.AddScoped<ICostingService, CostingService>();

            // Report Service

            // Track Reports Service
            builder.Services.AddScoped<ILabourTrackReportService, LabourTrackReportService>();


            // =========================
            // Blazor / UI
            // =========================

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

