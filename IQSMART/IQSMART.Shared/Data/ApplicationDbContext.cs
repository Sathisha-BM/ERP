using IQSMART.Shared.Data.Configuration;
using IQSMART.Shared.Data.Configuration.MasterConfiguration;
using IQSMART.Shared.Data.DataSeeder;
using IQSMART.Shared.Data.DcAutoRunning;
using IQSMART.Shared.Data.Enum;
using IQSMART.Shared.Data.GeneralSettingsMaster;
using IQSMART.Shared.Data.Inspection.FinalInspection;
using IQSMART.Shared.Data.Inspection.IncomingInspection;
using IQSMART.Shared.Data.Inspection.MasterInspection;
using IQSMART.Shared.Data.Inventory_Stock_;
using IQSMART.Shared.Data.Inventory_Stock_.InterStoreTransfer;
using IQSMART.Shared.Data.Inventory_Stock_.MaterialIssueNote;
using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.Data.Inventory_Stock_.ToolCrib;
using IQSMART.Shared.Data.InvoiceAutoRunning;
using IQSMART.Shared.Data.Maintenance.BreakdownMaintenance;
using IQSMART.Shared.Data.Maintenance.CalibrationHistoryAndMaintenance;
using IQSMART.Shared.Data.Maintenance.Maintenance_Process;
using IQSMART.Shared.Data.Maintenance.MaintenanceSchedule;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Data.Master.MasterScreeenManagement;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Data.OutSourcing;
using IQSMART.Shared.Data.OutSourcing.Purchase_Invoice;
using IQSMART.Shared.Data.OutSourcing.PurchaseEnquiry;
using IQSMART.Shared.Data.OutSourcing.PurchaseGRN;
using IQSMART.Shared.Data.OutSourcing.PurchasePo;
using IQSMART.Shared.Data.OutSourcing.PurchaseSCN;
using IQSMART.Shared.Data.OutSourcing.SubContractDC;
using IQSMART.Shared.Data.OutSourcing.SubContractGRN;
using IQSMART.Shared.Data.OutSourcing.SubContractInvoice;
using IQSMART.Shared.Data.OutSourcing.SubContractSCN;
using IQSMART.Shared.Data.Planning;
using IQSMART.Shared.Data.Planning.AssyJobOrder;
using IQSMART.Shared.Data.Planning.ComponentRouteCard;
using IQSMART.Shared.Data.Production.DailyProductionLog;
using IQSMART.Shared.Data.Production.ProductionComponent;
using IQSMART.Shared.Data.Production.ProductionIssueWOAssy;
using IQSMART.Shared.Data.Production.ProductionReturnGrnAssy;
using IQSMART.Shared.Data.Production.ProductionSCNAssembly;
using IQSMART.Shared.Data.PurchaseAndSubcontract.Purchase_Quote;
using IQSMART.Shared.Data.SalesAndLabour.ContractReview;
using IQSMART.Shared.Data.SalesAndLabour.Credit_Note;
using IQSMART.Shared.Data.SalesAndLabour.Export;
using IQSMART.Shared.Data.SalesAndLabour.Fesibility;
using IQSMART.Shared.Data.SalesAndLabour.Labour_SCN;
using IQSMART.Shared.Data.SalesAndLabour.LabourDC;
using IQSMART.Shared.Data.SalesAndLabour.LabourGRN;
using IQSMART.Shared.Data.SalesAndLabour.Leads;
using IQSMART.Shared.Data.SalesAndLabour.PerformaInvoice;
using IQSMART.Shared.Data.SalesAndLabour.SalesDC;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.Data.SalesAndLabour.SalesInvoice;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using IQSMART.Shared.Data.SalesAndLabour_Module;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Data.Utilities;
using IQSMART.Shared.Data.Utilities.Correspondence;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace IQSMART.Shared.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Screen management
        public DbSet<PrintSetting> PrintSetting { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }
        public DbSet<ScreenManagement> ScreenManagements { get; set; }
        public DbSet<Screens> Screens { get; set; }
        public DbSet<TermsAndConditions> TermsAndConditions { get; set; }
        public DbSet<StoreMap> StoreMap { get; set; }
        public DbSet<ProductionLogSetting> ProductionLogSetting { get; set; }
        public DbSet<InspectionSettings> InspectionSettings { get; set; }


        //Correspondence
        public DbSet<Correspondence> Correspondences { get; set; }


        //Users
        public DbSet<User> Users { get; set; }
        public DbSet<UserRight> UserRights { get; set; }
        public DbSet<UserAuthority> UserAuthority { get; set; }


        //Inventory
        public DbSet<Category> Category { get; set; }
        public DbSet<UOM> UOM { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<RawMaterial> RawMaterial { get; set; }
        public DbSet<Factor> Factors { get; set; }
        public DbSet<Process> Process { get; set; }
        public DbSet<Machine> Machine { get; set; }
        public DbSet<Grouping> Grouping { get; set; }
        public DbSet<GroupingSub> GroupingSub { get; set; }
        public DbSet<HSNMaster> HSNMaster { get; set; }
        public DbSet<Item> Item { get; set; }
        public DbSet<ItemProductAssign> ItemProductAssign { get; set; }
        public DbSet<AssmblyDef> AssmblyDef { get; set; }

        public DbSet<AssemblyModify> AssemblyModify { get; set; }

        public DbSet<CompMaster> CompMaster { get; set; }
        public DbSet<ItemSub> ItemSub { get; set; }
        public DbSet<ProcessFlowChart> ProcessFlowChart { get; set; }


        //General
        public DbSet<State> State { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<CustomerIndirect> CustomerIndirect { get; set; }
        public DbSet<ContactPerson> ContactPerson { get; set; }
        public DbSet<Vendor> Vendor { get; set; }
        public DbSet<VendorContact> VendorContact { get; set; }
        public DbSet<VendorInDirect> VendorInDirect { get; set; }


        //Accounts
        public DbSet<Expense> Expense { get; set; }
        public DbSet<Income> Income { get; set; }
        public DbSet<Currency> Currency { get; set; }
        public DbSet<CurrencyToday> CurrencyToday { get; set; }
        public DbSet<Banks> Bank { get; set; }
        public DbSet<ProjectTypeMaster> ProjectTypeMaster { get; set; }
        public DbSet<CostCenter> CostCenter { get; set; }


        //Human Resources
        public DbSet<Staff> Staff { get; set; }
        public DbSet<StaffFamilyDetails> StaffFamilyDetail { get; set; }
        public DbSet<StaffEducation> StaffEducation { get; set; }
        public DbSet<StaffEmergency> StaffEmergency { get; set; }
        public DbSet<LeaveType> LeaveType { get; set; }
        public DbSet<EmployeeLeaveBalance> EmployeeLeaveBalance { get; set; }
        public DbSet<LeaveApplication> LeaveApplication { get; set; }
        public DbSet<DailyLeaveRecord> DailyLeaveRecord { get; set; }
        public DbSet<HolidayList> HolidayList { get; set; }
        public DbSet<ShiftAllocation> ShiftAllocation { get; set; }

        //Comapny Details
        public DbSet<Companydetails> CompanyDetails { get; set; }


        //Sales And labour
        public DbSet<Leads> Leads { get; set; }
        public DbSet<EnquirySales> EnquirySales { get; set; }
        public DbSet<EnquirySalesSub> EnquirySalesSub { get; set; }

        public DbSet<EnquiryFeasibility> EnquiryFeasibility { get; set; }
        public DbSet<EnquiryFeasibilitySub> EnquiryFeasibilitySub { get; set; }

        public DbSet<MfgQuote> MfgQuote { get; set; }
        public DbSet<MfgQuoteSub> MfgQuoteSub { get; set; }

        public DbSet<PoType> PoType { get; set; }
        public DbSet<MfgPo> MfgPo { get; set; }
        public DbSet<MfgPoSub> MfgPoSub { get; set; }

        //ContractReview
        public DbSet<ContractReview> ContractReview { get; set; }
        public DbSet<ContractReviewSub> ContractReviewSub { get; set; }
        public DbSet<ContractReviewMaster> ContractReviewMaster { get; set; }

        public DbSet<PerformaInv> PerformaInv { get; set; }
        public DbSet<PerformaInvSub> PerformaInvSub { get; set; }

        public DbSet<MfgDc> MfgDc { get; set; }
        public DbSet<MfgDcSub> MfgDcSub { get; set; }
        public DbSet<AssemblyPoComponentTracker> AssemblyPoComponentTracker { get; set; }

        public DbSet<MfgInv> MfgInv { get; set; }
        public DbSet<MfgInvSub> MfgInvSub { get; set; }

        public DbSet<ExpInv> ExpInv { get; set; }
        public DbSet<ExpInvSub> ExpInvSub { get; set; }

        // =========  Labour  ===========
        public DbSet<LabourGRN> LabourGRN { get; set; }
        public DbSet<LabourGRNSub> LabourGRNSub { get; set; }
        public DbSet<LabourSCN> LabourSCN { get; set; }
        public DbSet<LabourSCNSub> LabourSCNSub { get; set; }
        public DbSet<LabourDcOutgoing> LabourDcOutgoing { get; set; }
        public DbSet<LabourDcOutgoingSub> LabourDcOutgoingSub { get; set; }
        public DbSet<LabourDcReturnCompTrack> LabourDcReturnCompTrack { get; set; }
        public DbSet<LabInv> LabInv { get; set; }
        public DbSet<LabInvSub> LabInvSub { get; set; }

        public DbSet<CreditNote> CreditNote { get; set; }
        public DbSet<CreditNoteSub> CreditNoteSub { get; set; }

        //Inventory(Stock)
        public DbSet<SCNGen> SCNGen { get; set; }
        public DbSet<SCNGenSub> SCNGenSub { get; set; }

        public DbSet<MaterialIssNote> MaterialIssNote { get; set; }
        public DbSet<MaterialIssNoteSub> MaterialIssNoteSub { get; set; }

        public DbSet<StockAdd> StockAdd { get; set; }
        public DbSet<StockIssue> StockIssue { get; set; }
        public DbSet<StockIssueTrack> StockIssueTrack { get; set; }
        public DbSet<StoreInterTrans> StoreInterTrans { get; set; }
        public DbSet<StoreInterTransSub> StoreInterTransSub { get; set; }

        public DbSet<ToolCribIssue> ToolCribIssue { get; set; }
        public DbSet<ToolCribIssueSub> ToolCribIssueSub { get; set; }
        public DbSet<ToolCribReturn> ToolCribReturns { get; set; }
        public DbSet<ToolCribReturnSub> ToolCribReturnSubs { get; set; }

        //OutSourcing
        public DbSet<MaterialReq> MaterialReq { get; set; }
        public DbSet<MaterialReqSub> MaterialReqSub { get; set; }
        public DbSet<EnquiryPurchase> EnquiryPurchase { get; set; }
        public DbSet<EnquiryPurchaseSub> EnquiryPurchasesub { get; set; }

        public DbSet<EnquiryPurchaseVendorAssign> EnquiryPurchaseVendorAssign { get; set; }
        public DbSet<PurchaseQuote> PurchaseQuote { get; set; }
        public DbSet<PurchaseQuoteSub> PurchaseQuoteSub { get; set; }
        public DbSet<PurchPo> PurchPo { get; set; }
        public DbSet<PurchPoSub> PurchPoSub { get; set; }

        public DbSet<PurchaseGRN> PurchaseGRN { get; set; }
        public DbSet<PurchaseGRNSub> PurchaseGRNSub { get; set; }

        public DbSet<PurchaseSCN> PurchaseSCN { get; set; }
        public DbSet<PurchaseSCNSub> PurchaseSCNSub { get; set; }

        public DbSet<PurchaseInvoice> PurchaseInvoice { get; set; }
        public DbSet<PurchaseInvoiceSub> PurchaseInvoiceSub { get; set; }

        public DbSet<SubConDcOut> SubConDcOut { get; set; }
        public DbSet<SubConDcOutSub> SubConDcOutSub { get; set; }

        public DbSet<SubConGRN> SubConGRN { get; set; }
        public DbSet<SubConGRNSub> SubConGRNSub { get; set; }
        public DbSet<SubConGRNTrack> SubConGRNTrack { get; set; }

        public DbSet<SubConSCN> SubConSCN { get; set; }
        public DbSet<SubConSCNSub> SubConSCNSub { get; set; }

        public DbSet<SubConInv> SubConInv { get; set; }
        public DbSet<SubConInvSub> SubConInvSub { get; set; }


        //Planning
        public DbSet<ApprovalHistory> ApprovalHistory { get; set; }

        public DbSet<JobOrder> JobOrder { get; set; }
        public DbSet<JobOrderSub> JobOrderSub { get; set; }


        public DbSet<RouteCardRelease> RouteCardRelease { get; set; }
        public DbSet<RouteCardReleaseSub> RouteCardReleaseSub { get; set; }


        public DbSet<RouteCard> RouteCard { get; set; }
        public DbSet<RouteCardSub> RouteCardSub { get; set; }

        //Production
        public DbSet<ProductionIssueAssy> ProductionIssueAssy { get; set; }
        public DbSet<ProductionIssueAssySub> ProductionIssueAssySub { get; set; }

        public DbSet<ProductionReturnAssy> ProductionReturnAssy { get; set; }
        public DbSet<ProductionReturnAssySub> ProductionReturnAssySub { get; set; }
        public DbSet<ProductionReturnAssyTrack> ProductionReturnAssyTrack { get; set; }

        public DbSet<ProductionSCNAssy> ProductionSCNAssy { get; set; }
        public DbSet<ProductionSCNAssySub> ProductionSCNAssySub { get; set; }

        //ProductionLog
        public DbSet<ProductionLog> ProductionLog { get; set; }
        public DbSet<ProductionLogSub> ProductionLogSub { get; set; }


        //Production Component 
        public DbSet<ProductionIssueComp> ProductionIssueComp { get; set; }
        public DbSet<ProductionIssueCompSub> ProductionIssueCompSub { get; set; }
        public DbSet<ProductionReturnComp> ProductionReturnComp { get; set; }
        public DbSet<ProductionReturnCompSub> ProductionReturnCompSub { get; set; }
        public DbSet<ProductionReturnCompTrack> ProductionReturnCompTrack { get; set; }
        public DbSet<ProductionSCNComp> ProductionSCNComp { get; set; }
        public DbSet<ProductionSCNCompSub> ProductionSCNCompSub { get; set; }


        //Maintenance
        public DbSet<MaintenanceSchedule> MaintenanceSchedule { get; set; }
        public DbSet<MaintenanceProcess> MaintenanceProcess { get; set; }
        public DbSet<BreakdownMaintenance> BreakdownMaintenance { get; set; }
        public DbSet<InstrumentDetails> InstrumentDetails { get; set; }
        public DbSet<CalibrationHistory> CalibrationHistory { get; set; }


        //Inspection
        public DbSet<MasterInspection> MasterInspection { get; set; }
        public DbSet<InspectionRef> InspectionRef { get; set; }
        public DbSet<DefectInfo> DefectInfo { get; set; }

        public DbSet<FinalInspection> FinalInspection { get; set; }
        public DbSet<FinalInspectionRef> FinalInspectionRef { get; set; }

        public DbSet<IncomingInspection> IncomingInspections { get; set; }
        public DbSet<IncomingInspectionRef> IncomingInspectionRef { get; set; }



        //For Auto running number
        public DbSet<DcRunningNumber> DcRunningNumber { get; set; }

        public DbSet<InvoiceAutoRunningNumber> InvoiceAutoRunningNumber { get; set; }


        public DbSet<PrintingMap> PrintingMap { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            #region Set default Schema

            //builder.HasDefaultSchema("dbo");

            #endregion


            #region Configurations

            base.OnModelCreating(builder);

            builder.ApplyConfiguration(new UserConfiguration());

            builder.ApplyConfiguration(new ItemConfiguration());

            builder.ApplyConfiguration(new CustomerConfiguration());

            #endregion

            //MfgInv
            builder.Entity<MfgInv>()
                .HasOne(m => m.Customer)
                .WithMany()
                .HasForeignKey(m => m.CustId)
                .OnDelete(DeleteBehavior.Restrict);

            //CreditNote
            builder.Entity<CreditNote>()
               .HasOne(c => c.Customer)
               .WithMany()
               .HasForeignKey(c => c.CustId)
               .OnDelete(DeleteBehavior.Restrict);

            //Feasibility
            builder.Entity<EnquiryFeasibility>()
                .HasOne(e => e.EnquirySales)
                .WithMany()
                .HasForeignKey(e => e.RefEnqId)
                .OnDelete(DeleteBehavior.Restrict);

            //Export Invoice 

            builder.Entity<ExpInv>()
                .HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustId)
                .OnDelete(DeleteBehavior.NoAction);


            //----Purchase Vendor Assign----
            builder.Entity<EnquiryPurchaseVendorAssign>()
                .HasOne(x => x.EnquiryPurchaseSub)
                .WithMany()
                .HasForeignKey(x => x.EnquirySubId)
                .OnDelete(DeleteBehavior.Cascade);

            //Purchase Quoatation Sub
            builder.Entity<PurchaseQuoteSub>()
                .HasOne(pqs => pqs.EnquiryPurchaseVendorAssign)
                .WithMany()
                .HasForeignKey(pqs => pqs.RefEnqVendorAssignId)
                .OnDelete(DeleteBehavior.Restrict);

            //Purchase SCN
            builder.Entity<PurchaseSCN>()
            .HasOne(p => p.StoreAdd)
            .WithMany()
            .HasForeignKey(p => p.StoreIssId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PurchaseSCN>()
            .HasOne(p => p.StoreIssue)
            .WithMany()
            .HasForeignKey(p => p.StoreIssId)
            .OnDelete(DeleteBehavior.Restrict);

            //------Vendor-----
            builder.Entity<Vendor>()
                 .HasOne(v => v.Currency)
                 .WithMany()
                 .HasForeignKey(v => v.CurrId)
                 .OnDelete(DeleteBehavior.Restrict);

            // --- StockIssueTrack configuration ---
            builder.Entity<StockIssueTrack>()
               .HasOne(t => t.StockIssue)
               .WithMany()
               .HasForeignKey(t => t.IssueId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StockIssueTrack>()
                .HasOne(t => t.StockAdd)
                .WithMany()
                .HasForeignKey(t => t.AddId)
                .OnDelete(DeleteBehavior.Restrict);



            builder.Entity<ProcessFlowChart>()
                .HasOne(p => p.ComponentItem)
                .WithMany()
                .HasForeignKey(p => p.CompItemId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ProcessFlowChart>()
                .HasOne(p => p.RawMaterialItem)
                .WithMany()
                .HasForeignKey(p => p.RMId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ProcessFlowChart>()
                .HasOne(p => p.Process)
                .WithMany()
                .HasForeignKey(p => p.ProcId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ProcessFlowChart>()
                .HasOne(p => p.Machine)
                .WithMany()
                .HasForeignKey(p => p.MachId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ProcessFlowChart>()
                .HasOne(p => p.Vendor)
                .WithMany()
                .HasForeignKey(p => p.VendorCode)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Entity<ProductionIssueAssySub>()
                .HasOne(s => s.ProductionIssueAssyParent)
                .WithMany(p => p.ProductionIssueAssySubs)
                .HasForeignKey(s => s.IssueId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProductionIssueAssySub>()
                .HasOne(p => p.JobOrderSub)
                .WithMany()
                .HasForeignKey(p => p.RefJobOrderSubId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductionIssueAssySub>()
                .HasOne(p => p.JobOrder)
                .WithMany()
                .HasForeignKey(p => p.RefJobId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductionIssueAssySub>()
                .HasOne(p => p.Item)
                .WithMany()
                .HasForeignKey(p => p.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ProductionIssueAssySub>()
                .HasOne(p => p.AssyItem)
                .WithMany()
                .HasForeignKey(p => p.AssyId)
                .OnDelete(DeleteBehavior.Restrict);


            //Unique MfgQuoteNo
            builder.Entity<MfgQuote>()
                    .HasIndex(q => new { q.QuoteNo, q.Suffix })
                    .IsUnique();


            builder.Entity<ApprovalHistory>()
               .HasIndex(h => h.RecordId);

            builder.Entity<ApprovalHistory>()
                .HasIndex(h => h.ActionDate);


            // --- AssmblyDef configuration ---
            builder.Entity<AssmblyDef>()
                .HasIndex(x => new { x.AssmblyID, x.ItemId })
                .IsUnique();

            builder.Entity<AssmblyDef>()
                .HasOne(x => x.AssemblyItem)
                .WithMany()
                .HasForeignKey(x => x.AssmblyID)
                .OnDelete(DeleteBehavior.Restrict); // Avoid cascade

            builder.Entity<AssmblyDef>()
                .HasOne(x => x.PartItem)
                .WithMany()
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict); // Avoid cascade

            builder.Entity<AssmblyDef>()
                .HasOne(x => x.Process)
                .WithMany()
                .HasForeignKey(x => x.ProcessId)
                .OnDelete(DeleteBehavior.Cascade); // Allow cascade

            // --- MfgQuote configuration ---
            builder.Entity<MfgQuote>()
                .HasOne(m => m.Customer)
                .WithMany()
                .HasForeignKey(m => m.CustId)
                .OnDelete(DeleteBehavior.Restrict); // Avoid cascade

            builder.Entity<MfgQuote>()
                .HasOne(m => m.Currency)
                .WithMany()
                .HasForeignKey(m => m.CurrId)
                .OnDelete(DeleteBehavior.Restrict); // Avoid cascade


            //Stock Issue Track configuration done above

            builder.Entity<StoreInterTrans>()
                .HasOne(s => s.StoreIssue)
                .WithMany()
                .HasForeignKey(s => s.StoreIssueId)
                .OnDelete(DeleteBehavior.Restrict); // or NoAction


            // route card release configuration
            builder.Entity<RouteCardReleaseSub>()
                .HasOne(x => x.RouteCardRelease)
                .WithMany(x => x.RouteCardReleaseSubs)
                .HasForeignKey(x => x.RouteCardReleaseId)
                .OnDelete(DeleteBehavior.Restrict);



            //MfgPOSub TracKaer

            builder.Entity<AssemblyPoComponentTracker>()
                .HasOne(x => x.Assembly)
                .WithMany()
                .HasForeignKey(x => x.AssyId)
                .OnDelete(DeleteBehavior.Restrict); // Master table

            builder.Entity<AssemblyPoComponentTracker>()
                .HasOne(x => x.Component)
                .WithMany()
                .HasForeignKey(x => x.ComponentId)
                .OnDelete(DeleteBehavior.Restrict); // Master table

            builder.Entity<AssemblyPoComponentTracker>()
                .HasOne(x => x.MfgPoSub)
                .WithMany()
                .HasForeignKey(x => x.PoSubId)
                .OnDelete(DeleteBehavior.Cascade); // ✅ Only cascade here


            // Labour
            builder.Entity<LabInv>()
                .HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<LabourSCN>()
                .HasOne(x => x.StoreIssue)
                .WithMany()
                .HasForeignKey(x => x.StoreIssId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<LabourSCN>()
                .HasOne(x => x.StoreAdd)
                .WithMany()
                .HasForeignKey(x => x.StoreIssId)
                .OnDelete(DeleteBehavior.Restrict);

            //CreditNote
            builder.Entity<CreditNoteSub>()
                .HasOne(x => x.MfgInvSub)
                .WithMany()
                .HasForeignKey(x => x.RefInvSubId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CreditNoteSub>()
                .HasOne(x => x.LabInvSub)
                .WithMany()
                .HasForeignKey(x => x.LabInvSubId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CreditNoteSub>()
                .HasOne(x => x.ExpInvSub)
                .WithMany()
                .HasForeignKey(x => x.ExpInvSubId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Global Restrict for all FKs unless explicitly set ---
            foreach (var relationship in builder.Model.GetEntityTypes()
                         .SelectMany(e => e.GetForeignKeys()))
            {
                if (relationship.DeleteBehavior != DeleteBehavior.Cascade &&
                    relationship.DeleteBehavior != DeleteBehavior.NoAction &&
                    relationship.DeleteBehavior != DeleteBehavior.Restrict)
                {
                    relationship.DeleteBehavior = DeleteBehavior.Restrict;
                }
            }


            builder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    StaffId = null,  // Assuming no staff assigned for the admin user
                    UserName = "Administrator",
                    UserPassword = "AQAAAAIAAYagAAAAEBDHR4whgjIYMVkEU8I4FUjARxtH1DI/eoKgzld07jJ5NSwY+iIDLIiFRt7Q1YxcYQ==",
                    EmailId = "admin@example.com",
                    PhoneNumber = "9999999999",
                    IsActive = true,
                    Role = UserRole.Administrator
                }
            );

            builder.Entity<Screens>().ToTable("Screens");
            builder.Entity<Screens>().HasData(
                new Screens { Id = 1, ScreenCode = 1, ScreenName = "User", IsPrintRequired = false },
                new Screens { Id = 2, ScreenCode = 2, ScreenName = "Category", IsPrintRequired = false },
                new Screens { Id = 3, ScreenCode = 3, ScreenName = "UOM", IsPrintRequired = false },
                new Screens { Id = 4, ScreenCode = 4, ScreenName = "State", IsPrintRequired = false },
                new Screens { Id = 5, ScreenCode = 5, ScreenName = "Currency", IsPrintRequired = false },
                new Screens { Id = 6, ScreenCode = 6, ScreenName = "User Rights", IsPrintRequired = false },
                new Screens { Id = 7, ScreenCode = 7, ScreenName = "Store", IsPrintRequired = false },
                new Screens { Id = 8, ScreenCode = 8, ScreenName = "Raw Material", IsPrintRequired = false },
                new Screens { Id = 9, ScreenCode = 9, ScreenName = "Factors", IsPrintRequired = false },
                new Screens { Id = 10, ScreenCode = 10, ScreenName = "Process", IsPrintRequired = false },
                new Screens { Id = 11, ScreenCode = 11, ScreenName = "Machine", IsPrintRequired = false },
                new Screens { Id = 12, ScreenCode = 12, ScreenName = "Grouping", IsPrintRequired = false },
                new Screens { Id = 13, ScreenCode = 13, ScreenName = "Item", IsPrintRequired = false },
                new Screens { Id = 14, ScreenCode = 14, ScreenName = "HSN Master", IsPrintRequired = false },
                new Screens { Id = 15, ScreenCode = 15, ScreenName = "Customer", IsPrintRequired = false },
                new Screens { Id = 16, ScreenCode = 16, ScreenName = "Expense", IsPrintRequired = false },
                new Screens { Id = 17, ScreenCode = 17, ScreenName = "Screen Management", IsPrintRequired = false },
                new Screens { Id = 18, ScreenCode = 18, ScreenName = "Vendor", IsPrintRequired = false },
                new Screens { Id = 19, ScreenCode = 19, ScreenName = "BOM", IsPrintRequired = false },
                new Screens { Id = 20, ScreenCode = 20, ScreenName = "Income", IsPrintRequired = false },
                new Screens { Id = 21, ScreenCode = 21, ScreenName = "Currency Today", IsPrintRequired = false },
                new Screens { Id = 22, ScreenCode = 22, ScreenName = "Bank", IsPrintRequired = false },
                new Screens { Id = 23, ScreenCode = 23, ScreenName = "Company", IsPrintRequired = false },
                new Screens { Id = 24, ScreenCode = 24, ScreenName = "Correspondences", IsPrintRequired = false },
                new Screens { Id = 25, ScreenCode = 25, ScreenName = "Master Upload", IsPrintRequired = false },
                new Screens { Id = 26, ScreenCode = 26, ScreenName = "Holiday List", IsPrintRequired = false },
                new Screens { Id = 27, ScreenCode = 27, ScreenName = "Staff", IsPrintRequired = false },
                new Screens { Id = 28, ScreenCode = 28, ScreenName = "LeaveType", IsPrintRequired = false },
                new Screens { Id = 29, ScreenCode = 29, ScreenName = "Employee Leave Balance", IsPrintRequired = false },
                new Screens { Id = 30, ScreenCode = 30, ScreenName = "Leave Application", IsPrintRequired = false },
                new Screens { Id = 31, ScreenCode = 31, ScreenName = "Project Type Master", IsPrintRequired = false },
                new Screens { Id = 32, ScreenCode = 32, ScreenName = "Cost-Center", IsPrintRequired = false },
                new Screens { Id = 33, ScreenCode = 33, ScreenName = "User Level Authorization", IsPrintRequired = false },
                new Screens { Id = 34, ScreenCode = 34, ScreenName = "Shift Allocation", IsPrintRequired = false },
                new Screens { Id = 35, ScreenCode = 35, ScreenName = "Item Rate-Updation", IsPrintRequired = false },
                new Screens { Id = 36, ScreenCode = 36, ScreenName = "Manufacturing Quotation", IsPrintRequired = true },
                new Screens { Id = 37, ScreenCode = 37, ScreenName = "Terms and Conditions", IsPrintRequired = false },
                new Screens { Id = 38, ScreenCode = 38, ScreenName = "Leads", IsPrintRequired = false },
                new Screens { Id = 39, ScreenCode = 39, ScreenName = "Enquiry Sales", IsPrintRequired = true },
                new Screens { Id = 40, ScreenCode = 40, ScreenName = "Authorization", IsPrintRequired = false },
                new Screens { Id = 41, ScreenCode = 41, ScreenName = "Sales Order", IsPrintRequired = false },
                new Screens { Id = 42, ScreenCode = 42, ScreenName = "Manufacturing DC", IsPrintRequired = false },
                new Screens { Id = 43, ScreenCode = 43, ScreenName = "General Settings", IsPrintRequired = false },
                new Screens { Id = 44, ScreenCode = 44, ScreenName = "Store Map", IsPrintRequired = false },
                new Screens { Id = 45, ScreenCode = 45, ScreenName = "Performa Invoice", IsPrintRequired = false },
                new Screens { Id = 46, ScreenCode = 46, ScreenName = "Stock-Add", IsPrintRequired = false },
                new Screens { Id = 47, ScreenCode = 47, ScreenName = "Material Requisition", IsPrintRequired = false },
                new Screens { Id = 48, ScreenCode = 48, ScreenName = "Material Issue-Note", IsPrintRequired = false },
                new Screens { Id = 49, ScreenCode = 49, ScreenName = "Enquiry Purchase", IsPrintRequired = false },
                new Screens { Id = 50, ScreenCode = 50, ScreenName = "Material Requirement Analysis", IsPrintRequired = false },
                new Screens { Id = 51, ScreenCode = 51, ScreenName = "Print Management", IsPrintRequired = false },
                new Screens { Id = 52, ScreenCode = 52, ScreenName = "Enquiry Feasibility", IsPrintRequired = false },
                new Screens { Id = 53, ScreenCode = 53, ScreenName = "Job Order", IsPrintRequired = false },
                new Screens { Id = 54, ScreenCode = 54, ScreenName = "Production Issue WO Assembly", IsPrintRequired = false },
                new Screens { Id = 55, ScreenCode = 55, ScreenName = "Production Return GRN Assembly", IsPrintRequired = false },
                new Screens { Id = 56, ScreenCode = 56, ScreenName = "Production SCN Assembly", IsPrintRequired = false },
                new Screens { Id = 57, ScreenCode = 57, ScreenName = "Tool-Crib Issue", IsPrintRequired = false },
                new Screens { Id = 58, ScreenCode = 58, ScreenName = "Tool-Crib Return", IsPrintRequired = false },
                new Screens { Id = 59, ScreenCode = 59, ScreenName = "Instant Search", IsPrintRequired = false },
                new Screens { Id = 60, ScreenCode = 60, ScreenName = "Route Card", IsPrintRequired = false },
                new Screens { Id = 61, ScreenCode = 61, ScreenName = "Production Log Setting", IsPrintRequired = false },
                new Screens { Id = 62, ScreenCode = 62, ScreenName = "Daily Production Log", IsPrintRequired = false },
                new Screens { Id = 63, ScreenCode = 63, ScreenName = "Process Flow-RC", IsPrintRequired = false },


                new Screens { Id = 64, ScreenCode = 64, ScreenName = "MaintenanceSchedule", IsPrintRequired = false },
                new Screens { Id = 65, ScreenCode = 65, ScreenName = "MaintenanceProcess", IsPrintRequired = false },
                new Screens { Id = 66, ScreenCode = 66, ScreenName = "BreakdownMaintenance", IsPrintRequired = false },
                new Screens { Id = 67, ScreenCode = 67, ScreenName = "CalibrationHistoryAndMaintenance", IsPrintRequired = false },

                new Screens { Id = 68, ScreenCode = 68, ScreenName = "Production Issue WO Component", IsPrintRequired = false },
                new Screens { Id = 69, ScreenCode = 69, ScreenName = "Inter Store Transfer", IsPrintRequired = false },
                new Screens { Id = 70, ScreenCode = 70, ScreenName = "Production Return Component", IsPrintRequired = false },

                new Screens { Id = 71, ScreenCode = 71, ScreenName = "Production SCN Component", IsPrintRequired = false },
                new Screens { Id = 72, ScreenCode = 72, ScreenName = "Contract Review", IsPrintRequired = false },
                new Screens { Id = 73, ScreenCode = 73, ScreenName = "Contract Review CheckList", IsPrintRequired = false },
                new Screens { Id = 74, ScreenCode = 74, ScreenName = "Stock Position", IsPrintRequired = false },
                new Screens { Id = 75, ScreenCode = 75, ScreenName = "Purchase-Quotation", IsPrintRequired = false },
                new Screens { Id = 76, ScreenCode = 76, ScreenName = "Purchase Order", IsPrintRequired = false },
                new Screens { Id = 77, ScreenCode = 77, ScreenName = "Purchase GRN", IsPrintRequired = false },
                new Screens { Id = 78, ScreenCode = 78, ScreenName = "Purchase SCN", IsPrintRequired = false },
                new Screens { Id = 79, ScreenCode = 79, ScreenName = "Purchase Invoice", IsPrintRequired = false },
                new Screens { Id = 80, ScreenCode = 80, ScreenName = "Manufacturing Invoice", IsPrintRequired = false },

                new Screens { Id = 81, ScreenCode = 81, ScreenName = "Sub-Contract DC-Out", IsPrintRequired = false },
                new Screens { Id = 82, ScreenCode = 82, ScreenName = "Sub-Contrect GRN", IsPrintRequired = false },
                new Screens { Id = 83, ScreenCode = 83, ScreenName = "Sub-Contract SCN", IsPrintRequired = false },
                new Screens { Id = 84, ScreenCode = 84, ScreenName = "Sub-Contract Invoice", IsPrintRequired = false },
                new Screens { Id = 85, ScreenCode = 85, ScreenName = "Export Invoice", IsPrintRequired = false },

                new Screens { Id = 86, ScreenCode = 86, ScreenName = "MasterInspection", IsPrintRequired = false },
                new Screens { Id = 87, ScreenCode = 87, ScreenName = "FinalInspection", IsPrintRequired = false },
                new Screens { Id = 88, ScreenCode = 88, ScreenName = "IncomingInspection", IsPrintRequired = false },
                new Screens { Id = 89, ScreenCode = 89, ScreenName = "InspectionSettings", IsPrintRequired = false },

                new Screens { Id = 90, ScreenCode = 90, ScreenName = "DefectInfo", IsPrintRequired = false },
                new Screens { Id = 91, ScreenCode = 91, ScreenName = "Assembly Requirement Analysis", IsPrintRequired = false },

                new Screens { Id = 92, ScreenCode = 92, ScreenName = "Labour GRN", IsPrintRequired = false },
                new Screens { Id = 93, ScreenCode = 93, ScreenName = "Labour SCN", IsPrintRequired = false },
                new Screens { Id = 94, ScreenCode = 94, ScreenName = "Labour Delivery Challan", IsPrintRequired = false },
                new Screens { Id = 95, ScreenCode = 95, ScreenName = "Labour Invoice", IsPrintRequired = false },

                new Screens { Id = 96, ScreenCode = 96, ScreenName = "Route Card Release", IsPrintRequired = false },
                new Screens { Id = 97, ScreenCode = 97, ScreenName = "Excel Upload", IsPrintRequired = false },

                new Screens { Id = 98, ScreenCode = 96, ScreenName = "Credit Note", IsPrintRequired = false },

                new Screens { Id = 99, ScreenCode = 99, ScreenName = "Printing Map", IsPrintRequired = false }

            );

            builder.Entity<UserRight>().HasData(

                new UserRight { Id = 1, UserId = 1, ScreenCode = 1, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 2, UserId = 1, ScreenCode = 2, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 3, UserId = 1, ScreenCode = 3, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 4, UserId = 1, ScreenCode = 4, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 5, UserId = 1, ScreenCode = 5, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 6, UserId = 1, ScreenCode = 6, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 7, UserId = 1, ScreenCode = 7, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 8, UserId = 1, ScreenCode = 8, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 9, UserId = 1, ScreenCode = 9, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 10, UserId = 1, ScreenCode = 10, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 11, UserId = 1, ScreenCode = 11, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 12, UserId = 1, ScreenCode = 12, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 13, UserId = 1, ScreenCode = 13, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 14, UserId = 1, ScreenCode = 14, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 15, UserId = 1, ScreenCode = 15, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 16, UserId = 1, ScreenCode = 16, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 17, UserId = 1, ScreenCode = 17, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 18, UserId = 1, ScreenCode = 18, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 19, UserId = 1, ScreenCode = 19, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 20, UserId = 1, ScreenCode = 20, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 21, UserId = 1, ScreenCode = 21, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 22, UserId = 1, ScreenCode = 22, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 23, UserId = 1, ScreenCode = 23, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 24, UserId = 1, ScreenCode = 24, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 25, UserId = 1, ScreenCode = 25, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 26, UserId = 1, ScreenCode = 26, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 27, UserId = 1, ScreenCode = 27, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 28, UserId = 1, ScreenCode = 28, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 29, UserId = 1, ScreenCode = 29, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 30, UserId = 1, ScreenCode = 30, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 31, UserId = 1, ScreenCode = 31, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 32, UserId = 1, ScreenCode = 32, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 33, UserId = 1, ScreenCode = 33, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 34, UserId = 1, ScreenCode = 34, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 35, UserId = 1, ScreenCode = 35, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 36, UserId = 1, ScreenCode = 36, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 37, UserId = 1, ScreenCode = 37, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 38, UserId = 1, ScreenCode = 38, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 39, UserId = 1, ScreenCode = 39, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 40, UserId = 1, ScreenCode = 40, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 41, UserId = 1, ScreenCode = 41, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 42, UserId = 1, ScreenCode = 42, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 43, UserId = 1, ScreenCode = 43, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 44, UserId = 1, ScreenCode = 44, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 45, UserId = 1, ScreenCode = 45, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 46, UserId = 1, ScreenCode = 46, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 47, UserId = 1, ScreenCode = 47, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 48, UserId = 1, ScreenCode = 48, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 49, UserId = 1, ScreenCode = 49, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 50, UserId = 1, ScreenCode = 50, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 51, UserId = 1, ScreenCode = 51, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 52, UserId = 1, ScreenCode = 52, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 53, UserId = 1, ScreenCode = 53, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 54, UserId = 1, ScreenCode = 54, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 55, UserId = 1, ScreenCode = 55, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 56, UserId = 1, ScreenCode = 56, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 57, UserId = 1, ScreenCode = 57, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 58, UserId = 1, ScreenCode = 58, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 59, UserId = 1, ScreenCode = 59, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 60, UserId = 1, ScreenCode = 60, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 61, UserId = 1, ScreenCode = 61, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 62, UserId = 1, ScreenCode = 62, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 63, UserId = 1, ScreenCode = 63, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                 new UserRight { Id = 64, UserId = 1, ScreenCode = 64, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 65, UserId = 1, ScreenCode = 65, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 66, UserId = 1, ScreenCode = 66, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 67, UserId = 1, ScreenCode = 67, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                 new UserRight { Id = 68, UserId = 1, ScreenCode = 68, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 69, UserId = 1, ScreenCode = 69, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 70, UserId = 1, ScreenCode = 70, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                 new UserRight { Id = 71, UserId = 1, ScreenCode = 71, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 72, UserId = 1, ScreenCode = 72, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 73, UserId = 1, ScreenCode = 73, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 74, UserId = 1, ScreenCode = 74, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 75, UserId = 1, ScreenCode = 75, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 76, UserId = 1, ScreenCode = 76, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 77, UserId = 1, ScreenCode = 77, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 78, UserId = 1, ScreenCode = 78, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 79, UserId = 1, ScreenCode = 79, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 80, UserId = 1, ScreenCode = 80, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                 new UserRight { Id = 81, UserId = 1, ScreenCode = 81, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 82, UserId = 1, ScreenCode = 82, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 83, UserId = 1, ScreenCode = 83, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 84, UserId = 1, ScreenCode = 84, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                 new UserRight { Id = 85, UserId = 1, ScreenCode = 85, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 86, UserId = 1, ScreenCode = 86, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 87, UserId = 1, ScreenCode = 87, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 88, UserId = 1, ScreenCode = 88, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 89, UserId = 1, ScreenCode = 89, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 90, UserId = 1, ScreenCode = 90, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 91, UserId = 1, ScreenCode = 91, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 92, UserId = 1, ScreenCode = 92, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 93, UserId = 1, ScreenCode = 93, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 94, UserId = 1, ScreenCode = 94, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 95, UserId = 1, ScreenCode = 95, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },

                new UserRight { Id = 96, UserId = 1, ScreenCode = 96, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 97, UserId = 1, ScreenCode = 97, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 98, UserId = 1, ScreenCode = 98, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true },
                new UserRight { Id = 99, UserId = 1, ScreenCode = 99, CanView = true, CanCreate = true, CanEdit = true, CanDelete = true }

            );

            builder.Entity<InspectionSettings>().HasData(
                new InspectionSettings
                {
                    Id = 1,
                    SettingName = "Samples Per Sheet",
                    SamplesPerSheet = 15
                }
            );

            builder.Entity<ScreenManagement>().HasData(
                new ScreenManagement
                {
                    Id = 1,
                    ScreenName = "Items",
                    Display = "Material Weight",
                    Topic = "Enable this option to validate component weight before saving the item.",
                    Description = "If enabled, the system will check whether the Material Weight is properly assigned for each component when saving an item.",
                    Required = true
                },

                new ScreenManagement
                {
                    Id = 2,
                    ScreenName = "Users",
                    Display = "Assign State Leads",
                    Topic = "Allow assigning specific users as state-level leads",
                    Description = "Enable this option if you want to grant users the ability to manage or lead operations within a specific state or region.",
                    Required = true
                },

                new ScreenManagement
                {
                    Id = 3,
                    ScreenName = "Sales-Order",
                    Display = "Auto Generate SalesOrder No.",
                    Topic = "Automatically generate SalesOrder numbers for new PO",
                    Description = "When enabled, the system will automatically assign a unique SalesOrder number to each new quote created, following a predefined format or sequence.",
                    Required = false
                },

                new ScreenManagement
                {
                    Id = 4,
                    ScreenName = "Route Card",
                    Display = "Manual RC",
                    Topic = "Manual Process Allocation",
                    Description = "When enabled, the user must manually define the process sequence, machine, and supplier for the Route Card instead of using predefined item routing.",
                    Required = false
                },

                 new ScreenManagement
                 {
                     Id = 5,
                     ScreenName = "Labour GRN",
                     Display = "Rate Control",
                     Topic = "Rate Lock Setting",
                     Description = "When this setting is enabled, the Rate field in Labour GRN becomes non-editable. The system will automatically take the rate from the Reference PO, and the rate cannot be modified.",
                     Required = false
                 },

                 new ScreenManagement
                 {
                     Id = 6,
                     ScreenName = "Labour Delivery Challan",
                     Display = "Rate Control",
                     Topic = "Rate Lock Setting",
                     Description = "When this setting is enabled, the Rate field in Labour Delivery Challan becomes non-editable. The system will automatically take the rate from the Reference PO, and the rate cannot be modified.",
                     Required = false
                 },

                 new ScreenManagement
                 {
                     Id = 7,
                     ScreenName = "Labour Invoice",
                     Display = "Rate Control",
                     Topic = "Rate Lock Setting",
                     Description = "When this setting is enabled, the Rate field in Labour Invoice becomes non-editable. The system will automatically take the rate from the Reference PO, and the rate cannot be modified.",
                     Required = false
                 },

                 new ScreenManagement
                 {
                    Id = 8,
                    ScreenName = "Items",
                    Display = "Customer-Based Item Restriction",
                    Topic = "Restrict Item Loading Based on Customer Allocation",
                    Description = "When this setting is enabled, transaction screens will load only those items that are allocated to the selected customer in the Item Master (Item Customer Assign). If disabled, all active items will be available for selection regardless of customer allocation.",
                    Required = false
                 },

                new ScreenManagement
                {
                    Id = 9,
                    ScreenName = "Labour GRN",
                    Display = "Restrict Out Item Same As In Item",
                    Topic = "Ensure Output Item Matches Input Item in Labour GRN",
                    Description = "When this setting is enabled, the Output Item in the Labour GRN must be the same as the Input Item selected in the transaction. The system will restrict users from selecting a different Output Item. If disabled, users can select any item as the Output Item in the Labour GRN process.",
                    Required = false
                },

                 new ScreenManagement
                 {
                     Id = 10,
                     ScreenName = "Manufacturing Invoice",
                     Display = "E-Way Bill",
                     Topic = "E-Way Bill Auto-Generation After E-Invoice",
                     Description = "When enabled, the E-Way Bill will be generated automatically after successful generation of the E-Invoice, eliminating the need for manual E-Way Bill creation.",
                     Required = false
                 },

                new ScreenManagement
                {
                    Id = 11,
                    ScreenName = "Manufacturing Invoice",
                    Display = "Prefix",
                    Topic = "Document Number Prefix Requirement",
                    Description = "When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the invoice without a valid prefix.",
                    Required = false
                },

                new ScreenManagement
                {
                    Id = 12,
                    ScreenName = "Export Invoice",
                    Display = "E-Way Bill",
                    Topic = "E-Way Bill Auto-Generation After E-Invoice",
                    Description = "When enabled, the E-Way Bill will be generated automatically after successful generation of the E-Invoice, eliminating the need for manual E-Way Bill creation.",
                    Required = false
                },

                new ScreenManagement
                {
                    Id = 13,
                    ScreenName = "Export Invoice",
                    Display = "Prefix",
                    Topic = "Document Number Prefix Requirement",
                    Description = "When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the invoice without a valid prefix.",
                    Required = false
                },

                new ScreenManagement
                {
                    Id =14 ,
                    ScreenName = "Labour Invoice",
                    Display = "Prefix",
                    Topic = "Document Number Prefix Requirement",
                    Description = "When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the invoice without a valid prefix.",
                    Required = false
                }

            );

            builder.Entity<Category>().HasData(
                new Category { CategoryCode = 1, CategoryName = "RAW MATERIAL", CategoryDesc = "Basic unprocessed materials used in the manufacturing of products.", IsSystemDefined = true },
                new Category { CategoryCode = 2, CategoryName = "COMPONENT", CategoryDesc = "Individual parts or elements that make up a final product or assembly.", IsSystemDefined = true },
                new Category { CategoryCode = 3, CategoryName = "ASSEMBLY", CategoryDesc = "A group of components put together to form a complete unit or system.", IsSystemDefined = true },
                new Category { CategoryCode = 4, CategoryName = "CUTTING TOOLS", CategoryDesc = "Tools used to remove material from a workpiece through cutting operations.", IsSystemDefined = true },
                new Category { CategoryCode = 5, CategoryName = "GAUGES & INSTRUMENTS", CategoryDesc = "Devices used for measuring, inspecting, or testing during production.", IsSystemDefined = true },
                new Category { CategoryCode = 6, CategoryName = "FIXTURES", CategoryDesc = "Custom supports or holders used to securely position workpieces during manufacturing.", IsSystemDefined = true },
                new Category { CategoryCode = 7, CategoryName = "SUB-ASSEMBLY", CategoryDesc = "An assembled unit that is part of a larger final assembly.", IsSystemDefined = true },
                new Category { CategoryCode = 8, CategoryName = "SEMI-FINISHED GOODS", CategoryDesc = "Partially completed products that require further processing before becoming final goods.", IsSystemDefined = true },
                new Category { CategoryCode = 9, CategoryName = "BOUGHTOUT ITEMS", CategoryDesc = "Standard items purchased from vendors and used directly in production or assembly.", IsSystemDefined = true },
                new Category { CategoryCode = 10, CategoryName = "OIL AND LUBRICANTS", CategoryDesc = "Fluids used to reduce friction and wear between surfaces in contact.", IsSystemDefined = true },
                new Category { CategoryCode = 11, CategoryName = "FINISHED GOODS", CategoryDesc = "Completed products ready for sale or delivery.", IsSystemDefined = true },
                new Category { CategoryCode = 12, CategoryName = "INSERTS", CategoryDesc = "Replaceable cutting edges or tips used in machining operations.", IsSystemDefined = true },
                new Category { CategoryCode = 13, CategoryName = "CAPITAL GOODS", CategoryDesc = "Physical assets used in production, such as machinery and equipment.", IsSystemDefined = true },
                new Category { CategoryCode = 14, CategoryName = "FASTENERS", CategoryDesc = "Mechanical components like screws, bolts, and nuts used to join objects together.", IsSystemDefined = true },
                new Category { CategoryCode = 15, CategoryName = "STD ITEM", CategoryDesc = "Standardized items used commonly across different processes or assemblies.", IsSystemDefined = true },
                new Category { CategoryCode = 16, CategoryName = "HARDWARE", CategoryDesc = "General tools and equipment used in manufacturing or maintenance.", IsSystemDefined = true }
            );


            builder.Entity<Store>().ToTable("Stores");
            builder.Entity<Store>().HasData(
            new Store { StoreId = 1, StoreName = "MAIN STORE", StoreDesc = "Central store for all incoming and outgoing materials.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 2, StoreName = "PURCHASE STORE", StoreDesc = "Stores all materials received directly from vendors.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 3, StoreName = "SUB-CONTRACT STORE", StoreDesc = "Used for storing items related to subcontract operations.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 4, StoreName = "LABOUR STORE", StoreDesc = "Used for managing labour-related tools and materials.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 5, StoreName = "PRODUCTION STORE", StoreDesc = "Holds raw materials and components for internal production use.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 6, StoreName = "REJECTION STORE", StoreDesc = "Stores all rejected or defective materials after quality checks.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 7, StoreName = "REWORK STORE", StoreDesc = "Stores items that need rework or correction before reuse.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 8, StoreName = "FINISH GOODS (FG) STORE", StoreDesc = "Stores finished products ready for dispatch or delivery.", CanIssue = true, CanAdd = true, IsSystemDefined = true },
            new Store { StoreId = 9, StoreName = "ROUTECARD STORE", StoreDesc = "Handles items tracked and moved via route cards in production.", CanIssue = true, CanAdd = true, IsSystemDefined = true }
            );


            builder.Entity<UOM>().ToTable("UOM");
            builder.Entity<UOM>().HasData(
                new UOM { UnitCode = "BAG", UnitDescription = "BAGS", IsSystemDefined = true },
                new UOM { UnitCode = "BAL", UnitDescription = "BALE", IsSystemDefined = true },
                new UOM { UnitCode = "BDL", UnitDescription = "BUNDLES", IsSystemDefined = true },
                new UOM { UnitCode = "BKL", UnitDescription = "BUCKLES", IsSystemDefined = true },
                new UOM { UnitCode = "BOU", UnitDescription = "BILLION OF UNITS", IsSystemDefined = true },
                new UOM { UnitCode = "BOX", UnitDescription = "BOX", IsSystemDefined = true },
                new UOM { UnitCode = "BTL", UnitDescription = "BOTTLES", IsSystemDefined = true },
                new UOM { UnitCode = "BUN", UnitDescription = "BUNCHES", IsSystemDefined = true },
                new UOM { UnitCode = "CAN", UnitDescription = "CANS", IsSystemDefined = true },
                new UOM { UnitCode = "CCM", UnitDescription = "CUBIC CENTIMETERS", IsSystemDefined = true },
                new UOM { UnitCode = "CMS", UnitDescription = "CENTIMETERS", IsSystemDefined = true },
                new UOM { UnitCode = "CBM", UnitDescription = "CUBIC METERS", IsSystemDefined = true },
                new UOM { UnitCode = "CTN", UnitDescription = "CARTONS", IsSystemDefined = true },
                new UOM { UnitCode = "DOZ", UnitDescription = "DOZENS", IsSystemDefined = true },
                new UOM { UnitCode = "DRM", UnitDescription = "DRUMS", IsSystemDefined = true },
                new UOM { UnitCode = "GGK", UnitDescription = "GREAT GROSS", IsSystemDefined = true },
                new UOM { UnitCode = "GMS", UnitDescription = "GRAMMES", IsSystemDefined = true },
                new UOM { UnitCode = "GRS", UnitDescription = "GROSS", IsSystemDefined = true },
                new UOM { UnitCode = "GYD", UnitDescription = "GROSS YARDS", IsSystemDefined = true },
                new UOM { UnitCode = "KGS", UnitDescription = "KILOGRAMS", IsSystemDefined = true },
                new UOM { UnitCode = "KLR", UnitDescription = "KILOLITRE", IsSystemDefined = true },
                new UOM { UnitCode = "KME", UnitDescription = "KILOMETRE", IsSystemDefined = true },
                new UOM { UnitCode = "LTR", UnitDescription = "LITRES", IsSystemDefined = true },
                new UOM { UnitCode = "MLS", UnitDescription = "MILLI LITRES", IsSystemDefined = true },
                new UOM { UnitCode = "MLT", UnitDescription = "MILILITRE", IsSystemDefined = true },
                new UOM { UnitCode = "MTR", UnitDescription = "METERS", IsSystemDefined = true },
                new UOM { UnitCode = "MTS", UnitDescription = "METRIC TON", IsSystemDefined = true },
                new UOM { UnitCode = "NOS", UnitDescription = "NUMBERS", IsSystemDefined = true },
                new UOM { UnitCode = "OTH", UnitDescription = "OTHERS", IsSystemDefined = true },
                new UOM { UnitCode = "PAC", UnitDescription = "PACKS", IsSystemDefined = true },
                new UOM { UnitCode = "PCS", UnitDescription = "PIECES", IsSystemDefined = true },
                new UOM { UnitCode = "PRS", UnitDescription = "PAIRS", IsSystemDefined = true },
                new UOM { UnitCode = "QTL", UnitDescription = "QUINTAL", IsSystemDefined = true },
                new UOM { UnitCode = "ROL", UnitDescription = "ROLLS", IsSystemDefined = true },
                new UOM { UnitCode = "SET", UnitDescription = "SETS", IsSystemDefined = true },
                new UOM { UnitCode = "SQF", UnitDescription = "SQUARE FEET", IsSystemDefined = true },
                new UOM { UnitCode = "SQM", UnitDescription = "SQUARE METERS", IsSystemDefined = true },
                new UOM { UnitCode = "SQY", UnitDescription = "SQUARE YARDS", IsSystemDefined = true },
                new UOM { UnitCode = "TBS", UnitDescription = "TABLETS", IsSystemDefined = true },
                new UOM { UnitCode = "TGM", UnitDescription = "TEN GROSS", IsSystemDefined = true },
                new UOM { UnitCode = "THD", UnitDescription = "THOUSANDS", IsSystemDefined = true },
                new UOM { UnitCode = "TON", UnitDescription = "TONNES", IsSystemDefined = true },
                new UOM { UnitCode = "TUB", UnitDescription = "TUBES", IsSystemDefined = true },
                new UOM { UnitCode = "UGS", UnitDescription = "US GALLONS", IsSystemDefined = true },
                new UOM { UnitCode = "UNT", UnitDescription = "UNITS", IsSystemDefined = true },
                new UOM { UnitCode = "YDS", UnitDescription = "YARDS", IsSystemDefined = true },
                new UOM { UnitCode = "MM", UnitDescription = "Mili Meter", IsSystemDefined = true },
                new UOM { UnitCode = "HRS", UnitDescription = "HOURS", IsSystemDefined = true },
                new UOM { UnitCode = "SCM", UnitDescription = "Square Centimeter", IsSystemDefined = true }
            );


            builder.Entity<State>().ToTable("State");
            builder.Entity<State>().HasData(
                new State { StateCode = 1, StateName = "JAMMU AND KASHMIR", IsSystemDefined = true },
                new State { StateCode = 2, StateName = "HIMACHAL PRADESH", IsSystemDefined = true },
                new State { StateCode = 3, StateName = "PUNJAB", IsSystemDefined = true },
                new State { StateCode = 4, StateName = "CHANDIGARH", IsSystemDefined = true },
                new State { StateCode = 5, StateName = "UTTARAKHAND", IsSystemDefined = true },
                new State { StateCode = 6, StateName = "HARYANA", IsSystemDefined = true },
                new State { StateCode = 7, StateName = "DELHI", IsSystemDefined = true },
                new State { StateCode = 8, StateName = "RAJASTHAN", IsSystemDefined = true },
                new State { StateCode = 9, StateName = "UTTAR PRADESH", IsSystemDefined = true },
                new State { StateCode = 10, StateName = "BIHAR", IsSystemDefined = true },
                new State { StateCode = 11, StateName = "SIKKIM", IsSystemDefined = true },
                new State { StateCode = 12, StateName = "ARUNACHAL PRADESH", IsSystemDefined = true },
                new State { StateCode = 13, StateName = "NAGALAND", IsSystemDefined = true },
                new State { StateCode = 14, StateName = "MANIPUR", IsSystemDefined = true },
                new State { StateCode = 15, StateName = "MIZORAM", IsSystemDefined = true },
                new State { StateCode = 16, StateName = "TRIPURA", IsSystemDefined = true },
                new State { StateCode = 17, StateName = "MEGHALAYA", IsSystemDefined = true },
                new State { StateCode = 18, StateName = "ASSAM", IsSystemDefined = true },
                new State { StateCode = 19, StateName = "WEST BENGAL", IsSystemDefined = true },
                new State { StateCode = 20, StateName = "JHARKHAND", IsSystemDefined = true },
                new State { StateCode = 21, StateName = "ODISHA", IsSystemDefined = true },
                new State { StateCode = 22, StateName = "CHHATTISGARH", IsSystemDefined = true },
                new State { StateCode = 23, StateName = "MADHYA PRADESH", IsSystemDefined = true },
                new State { StateCode = 24, StateName = "GUJARAT", IsSystemDefined = true },
                new State { StateCode = 25, StateName = "DAMAN AND DIU", IsSystemDefined = true },
                new State { StateCode = 26, StateName = "DADRA AND NAGAR HAVELI", IsSystemDefined = true },
                new State { StateCode = 27, StateName = "MAHARASHTRA", IsSystemDefined = true },
                new State { StateCode = 29, StateName = "KARNATAKA", IsSystemDefined = true },
                new State { StateCode = 30, StateName = "GOA", IsSystemDefined = true },
                new State { StateCode = 31, StateName = "LAKSHADWEEP", IsSystemDefined = true },
                new State { StateCode = 32, StateName = "KERALA", IsSystemDefined = true },
                new State { StateCode = 33, StateName = "TAMIL NADU", IsSystemDefined = true },
                new State { StateCode = 34, StateName = "PUDUCHERRY", IsSystemDefined = true },
                new State { StateCode = 35, StateName = "ANDAMAN AND NICOBAR", IsSystemDefined = true },
                new State { StateCode = 36, StateName = "TELANGANA", IsSystemDefined = true },
                new State { StateCode = 37, StateName = "ANDHRA PRADESH", IsSystemDefined = true },
                new State { StateCode = 38, StateName = "LADAKH", IsSystemDefined = true },
                new State { StateCode = 96, StateName = "OTHER COUNTRIES", IsSystemDefined = true },
                new State { StateCode = 97, StateName = "Other Territory", IsSystemDefined = true },
                new State { StateCode = 99, StateName = "OTHER COUNTRIES", IsSystemDefined = true }
            );


            builder.Entity<Currency>().ToTable("Currency");
            builder.Entity<Currency>().HasData(
                new Currency { CurrId = 1, CurrName = "Rupees", CurrSub = "Paise", Symbol = "₹", IsSystemDefined = true },
                new Currency { CurrId = 2, CurrName = "US Dollar", CurrSub = "Cent", Symbol = "$", IsSystemDefined = true },
                new Currency { CurrId = 3, CurrName = "Euro", CurrSub = "Cent", Symbol = "€", IsSystemDefined = true }
            );

            // For Store MapFor all Screens
            builder.Entity<StoreMap>().HasData(StoreMapSeeder.GetDefaultStoreMaps());

            builder.Entity<PrintingMap>().HasData(PrintingMapSeeder.GetDefaultPrintingMaps());

            // For Defalt Shifts Register
            ShiftAllocationSeed.Seed(builder);
            ProductionLogSettingSeeder.Seed(builder);

        }

    }
}
