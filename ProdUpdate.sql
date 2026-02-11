IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [ApprovalHistory] (
    [Id] int NOT NULL IDENTITY,
    [RecordId] int NOT NULL,
    [ApprovalType] nvarchar(max) NOT NULL,
    [Level] int NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [ActionBy] nvarchar(max) NULL,
    [ActionDate] datetime2 NOT NULL,
    [Reason] nvarchar(max) NULL,
    CONSTRAINT [PK_ApprovalHistory] PRIMARY KEY ([Id])
);

CREATE TABLE [Bank] (
    [BankId] int NOT NULL IDENTITY,
    [BankName] nvarchar(250) NOT NULL,
    [AccountNo] nvarchar(50) NOT NULL,
    [IFSCCode] nvarchar(20) NOT NULL,
    [BranchName] nvarchar(100) NOT NULL,
    [BankAddress] nvarchar(250) NOT NULL,
    [BankState] nvarchar(100) NULL,
    [BankOPBal] decimal(18,2) NOT NULL,
    [IsDebit] bit NOT NULL,
    [CreditLimit] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(250) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(250) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Bank] PRIMARY KEY ([BankId])
);

CREATE TABLE [Category] (
    [CategoryCode] int NOT NULL IDENTITY,
    [CategoryName] nvarchar(100) NOT NULL,
    [CategoryDesc] nvarchar(250) NULL,
    [IsSystemDefined] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Category] PRIMARY KEY ([CategoryCode])
);

CREATE TABLE [ContractReviewMaster] (
    [SlNo] int NOT NULL IDENTITY,
    [Description] nvarchar(200) NOT NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ContractReviewMaster] PRIMARY KEY ([SlNo])
);

CREATE TABLE [Correspondences] (
    [Id] int NOT NULL IDENTITY,
    [FileName] nvarchar(100) NOT NULL,
    [FilePath] nvarchar(max) NOT NULL,
    [FileSize] nvarchar(max) NULL,
    [FileType] nvarchar(max) NULL,
    [UploadedOn] datetime2 NULL,
    [UploadedBy] nvarchar(max) NULL,
    [ReferenceType] nvarchar(max) NULL,
    [ReferenceTypeName] nvarchar(max) NULL,
    [ReferenceId] int NULL,
    [DocumentType] nvarchar(max) NOT NULL,
    [Remarks] nvarchar(250) NULL,
    [ModifiedDate] datetime2 NULL,
    [Modifiedby] nvarchar(max) NULL,
    CONSTRAINT [PK_Correspondences] PRIMARY KEY ([Id])
);

CREATE TABLE [Currency] (
    [CurrId] int NOT NULL IDENTITY,
    [CurrName] nvarchar(max) NOT NULL,
    [CurrSub] nvarchar(max) NOT NULL,
    [Symbol] nvarchar(max) NOT NULL,
    [IsSystemDefined] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Currency] PRIMARY KEY ([CurrId])
);

CREATE TABLE [DefectInfo] (
    [DefectCode] int NOT NULL IDENTITY,
    [DefectName] nvarchar(50) NOT NULL,
    [DefectDesc] nvarchar(max) NULL,
    [DefectNo] int NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_DefectInfo] PRIMARY KEY ([DefectCode])
);

CREATE TABLE [EnquiryPurchase] (
    [EnquiryId] int NOT NULL IDENTITY,
    [PurchORSubCon] bit NOT NULL,
    [Prefix] nvarchar(10) NULL,
    [EnquiryNo] nvarchar(30) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [EnquiryDate] datetime2 NOT NULL,
    [EnquiryDateNow] datetime2 NOT NULL,
    [EnquiryTally] bit NOT NULL,
    [NoOfItems] int NOT NULL,
    [MainRemarks] nvarchar(250) NULL,
    [KindOfAttention] nvarchar(80) NULL,
    [EnquiryShortClose] bit NOT NULL,
    [Cancel] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [CancelBy] nvarchar(max) NULL,
    [CancellationRemarks] nvarchar(500) NULL,
    [POCName] nvarchar(100) NULL,
    [POCContactNo] nvarchar(15) NULL,
    [ExpactedReplayDate] datetime2 NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_EnquiryPurchase] PRIMARY KEY ([EnquiryId])
);

CREATE TABLE [Expense] (
    [ExpenseCode] int NOT NULL IDENTITY,
    [ExpenseName] nvarchar(250) NOT NULL,
    [ExpenseDesc] nvarchar(500) NULL,
    [IsDirect] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Expense] PRIMARY KEY ([ExpenseCode])
);

CREATE TABLE [Factors] (
    [Id] int NOT NULL IDENTITY,
    [Factors] nvarchar(250) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Factors] PRIMARY KEY ([Id])
);

CREATE TABLE [Grouping] (
    [ID] int NOT NULL IDENTITY,
    [FRCNo] nvarchar(max) NOT NULL,
    [Prefix] nvarchar(50) NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    [LeadTime] int NOT NULL,
    CONSTRAINT [PK_Grouping] PRIMARY KEY ([ID])
);

CREATE TABLE [HolidayList] (
    [Id] int NOT NULL IDENTITY,
    [HolidayName] nvarchar(100) NOT NULL,
    [HolidayDate] datetime2 NOT NULL,
    [HolidayDay] nvarchar(20) NOT NULL,
    [Description] nvarchar(500) NULL,
    [CreatedBy] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_HolidayList] PRIMARY KEY ([Id])
);

CREATE TABLE [HSNMaster] (
    [Slno] int NOT NULL IDENTITY,
    [HSNCategoryCode] nvarchar(max) NOT NULL,
    [HSNcode] nvarchar(max) NOT NULL,
    [Required] bit NOT NULL,
    [HSNCategory] nvarchar(max) NULL,
    CONSTRAINT [PK_HSNMaster] PRIMARY KEY ([Slno])
);

CREATE TABLE [Income] (
    [IncomeCode] int NOT NULL IDENTITY,
    [IncomeName] nvarchar(250) NOT NULL,
    [IncomeDesc] nvarchar(250) NULL,
    [IsDirect] bit NOT NULL,
    [CreatedBy] nvarchar(250) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(250) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Income] PRIMARY KEY ([IncomeCode])
);

CREATE TABLE [InspectionSettings] (
    [Id] int NOT NULL IDENTITY,
    [SettingName] nvarchar(max) NULL,
    [SamplesPerSheet] int NOT NULL,
    CONSTRAINT [PK_InspectionSettings] PRIMARY KEY ([Id])
);

CREATE TABLE [LeaveType] (
    [LeaveTypeId] int NOT NULL IDENTITY,
    [LeaveName] nvarchar(200) NOT NULL,
    [LeaveDescription] nvarchar(250) NULL,
    [MaxAllowedPerYear] decimal(18,2) NOT NULL,
    [IsCarryForward] bit NOT NULL,
    [IsCashable] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_LeaveType] PRIMARY KEY ([LeaveTypeId])
);

CREATE TABLE [Machine] (
    [MachineId] int NOT NULL IDENTITY,
    [MachineName] nvarchar(250) NOT NULL,
    [SerialNo] nvarchar(50) NOT NULL,
    [Identification] nvarchar(250) NOT NULL,
    [Location] nvarchar(50) NOT NULL,
    [Make] nvarchar(50) NULL,
    [MachineCapacity] nvarchar(50) NULL,
    [MachineModel] nvarchar(50) NULL,
    [MachineAccuracy] nvarchar(50) NULL,
    [OtherDetails] nvarchar(500) NULL,
    [MachineHrRate] decimal(18,3) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Machine] PRIMARY KEY ([MachineId])
);

CREATE TABLE [MaintenanceProcess] (
    [Id] int NOT NULL IDENTITY,
    [ScheduleId] int NOT NULL,
    [MaintenanceDate] datetime2 NULL,
    [MachineId] int NULL,
    [MaintenanceId] int NULL,
    [MaintenanceStatus] bit NULL,
    [Description] nvarchar(250) NULL,
    [Preparedby] nvarchar(250) NULL,
    [Remarks] nvarchar(250) NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MaintenanceProcess] PRIMARY KEY ([Id])
);

CREATE TABLE [MaterialReq] (
    [MreqId] int NOT NULL IDENTITY,
    [IsPurchOrSubCon] bit NOT NULL,
    [IsManual] bit NOT NULL,
    [MReqNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [MreqDate] datetime2 NOT NULL,
    [MreqDateNow] datetime2 NOT NULL,
    [NoOfItems] int NOT NULL,
    [Department] nvarchar(100) NULL,
    [MreqCancel] bit NOT NULL,
    [CancelReason] nvarchar(250) NULL,
    [CancelDate] datetime2 NULL,
    [CancelBy] nvarchar(max) NULL,
    [ShortClose] bit NOT NULL,
    [IsLevel1] bit NOT NULL,
    [IsLevel2] bit NOT NULL,
    [IsLevel3] bit NOT NULL,
    [IsAuthorized] bit NOT NULL,
    [IsRejected] bit NOT NULL,
    [RejectReason] nvarchar(250) NULL,
    [Level1Sign] nvarchar(100) NULL,
    [Level2Sign] nvarchar(100) NULL,
    [Level3Sign] nvarchar(100) NULL,
    [KindAttn] nvarchar(150) NULL,
    [LastApproved] nvarchar(100) NULL,
    [ApprovedDate] datetime2 NULL,
    [MainRemark] nvarchar(500) NULL,
    [PRTally] bit NOT NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MaterialReq] PRIMARY KEY ([MreqId])
);

CREATE TABLE [PoType] (
    [Id] int NOT NULL IDENTITY,
    [TypeName] nvarchar(max) NOT NULL,
    [SeriesNo] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_PoType] PRIMARY KEY ([Id])
);

CREATE TABLE [PrintSetting] (
    [Id] int NOT NULL IDENTITY,
    [ScreenName] nvarchar(50) NOT NULL,
    [CopyName] nvarchar(50) NOT NULL,
    [NoOfCopies] int NOT NULL,
    [IsActive] bit NOT NULL,
    [WatermarkRequired] bit NOT NULL,
    [LogoRequired] bit NOT NULL,
    [IsoLogoRequired] bit NOT NULL,
    [WatermarkLable] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_PrintSetting] PRIMARY KEY ([Id])
);

CREATE TABLE [Process] (
    [ProcessId] int NOT NULL IDENTITY,
    [ProcessName] nvarchar(250) NOT NULL,
    [HrlyRate] real NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    CONSTRAINT [PK_Process] PRIMARY KEY ([ProcessId])
);

CREATE TABLE [ProductionLogSetting] (
    [Id] int NOT NULL IDENTITY,
    [ProdStopType] nvarchar(50) NOT NULL,
    [EfficiencyPerc] int NOT NULL,
    [Definition] nvarchar(255) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_ProductionLogSetting] PRIMARY KEY ([Id])
);

CREATE TABLE [ProjectTypeMaster] (
    [Id] int NOT NULL IDENTITY,
    [TypeOfProject] nvarchar(50) NOT NULL,
    [TypeOfCode] nvarchar(10) NULL,
    [StartSeries] nvarchar(20) NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProjectTypeMaster] PRIMARY KEY ([Id])
);

CREATE TABLE [RawMaterial] (
    [RMId] int NOT NULL IDENTITY,
    [RMName] nvarchar(50) NOT NULL,
    [Grade] nvarchar(50) NOT NULL,
    [Specification] nvarchar(250) NULL,
    [Density] decimal(18,3) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_RawMaterial] PRIMARY KEY ([RMId])
);

CREATE TABLE [ScreenManagements] (
    [Id] int NOT NULL IDENTITY,
    [ScreenName] nvarchar(max) NOT NULL,
    [Display] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Topic] nvarchar(max) NULL,
    [Required] bit NOT NULL,
    CONSTRAINT [PK_ScreenManagements] PRIMARY KEY ([Id])
);

CREATE TABLE [Screens] (
    [Id] int NOT NULL IDENTITY,
    [ScreenCode] int NOT NULL,
    [ScreenName] nvarchar(max) NOT NULL,
    [IsPrintRequired] bit NOT NULL,
    CONSTRAINT [PK_Screens] PRIMARY KEY ([Id])
);

CREATE TABLE [ShiftAllocation] (
    [ShiftId] int NOT NULL IDENTITY,
    [ShiftCode] nvarchar(20) NOT NULL,
    [ShiftName] nvarchar(100) NOT NULL,
    [ShiftStartTime] time NOT NULL,
    [ShiftEndTime] time NOT NULL,
    [BreakStartTime] time NOT NULL,
    [BreakEndTime] time NOT NULL,
    [TotalWorkingHours] time NULL,
    [OverTimeAllowed] bit NOT NULL,
    [LateMarkAllowed] int NULL,
    [EarlyLeaveAllowed] int NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ShiftAllocation] PRIMARY KEY ([ShiftId])
);

CREATE TABLE [State] (
    [StateCode] int NOT NULL IDENTITY,
    [StateName] nvarchar(max) NOT NULL,
    [IsSystemDefined] bit NOT NULL,
    CONSTRAINT [PK_State] PRIMARY KEY ([StateCode])
);

CREATE TABLE [Stores] (
    [StoreId] int NOT NULL IDENTITY,
    [StoreName] nvarchar(250) NOT NULL,
    [StoreDesc] nvarchar(250) NULL,
    [CanIssue] bit NOT NULL,
    [CanAdd] bit NOT NULL,
    [IsSystemDefined] bit NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Stores] PRIMARY KEY ([StoreId])
);

CREATE TABLE [TermsAndConditions] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(50) NOT NULL,
    [Details] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_TermsAndConditions] PRIMARY KEY ([Id])
);

CREATE TABLE [UOM] (
    [UnitCode] nvarchar(450) NOT NULL,
    [UnitDescription] nvarchar(max) NULL,
    [IsSystemDefined] bit NOT NULL,
    CONSTRAINT [PK_UOM] PRIMARY KEY ([UnitCode])
);

CREATE TABLE [UserPreferences] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(max) NULL,
    [ScreenName] nvarchar(max) NULL,
    [PreferenceJson] nvarchar(max) NULL,
    CONSTRAINT [PK_UserPreferences] PRIMARY KEY ([Id])
);

CREATE TABLE [CurrencyToday] (
    [Id] int NOT NULL IDENTITY,
    [CurrId] int NOT NULL,
    [CurrValueInRs] decimal(18,2) NOT NULL,
    [CurrValueDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_CurrencyToday] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CurrencyToday_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE
);

CREATE TABLE [BreakdownMaintenance] (
    [BreakdownId] int NOT NULL IDENTITY,
    [MachineId] int NOT NULL,
    [BreakdownDate] datetime2 NOT NULL,
    [BreakdownDescription] nvarchar(500) NOT NULL,
    [ResolutionDate] datetime2 NOT NULL,
    [ResolutionDescription] nvarchar(500) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Idlecost] decimal(18,2) NOT NULL,
    [Remarks] nvarchar(500) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_BreakdownMaintenance] PRIMARY KEY ([BreakdownId]),
    CONSTRAINT [FK_BreakdownMaintenance_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE CASCADE
);

CREATE TABLE [MaintenanceSchedule] (
    [ScheduleId] int NOT NULL IDENTITY,
    [MachineId] int NOT NULL,
    [MaintenanceId] int NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [ScheduleDay] nvarchar(max) NOT NULL,
    [DocNo] nvarchar(max) NOT NULL,
    [RevisionNo] int NOT NULL,
    [RevisionDate] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_MaintenanceSchedule] PRIMARY KEY ([ScheduleId]),
    CONSTRAINT [FK_MaintenanceSchedule_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE CASCADE
);

CREATE TABLE [GroupingSub] (
    [ID] int NOT NULL IDENTITY,
    [GroupingId] int NOT NULL,
    [SlNo] int NULL,
    [Factors] int NULL,
    [Processid] int NULL,
    CONSTRAINT [PK_GroupingSub] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_GroupingSub_Factors_Factors] FOREIGN KEY ([Factors]) REFERENCES [Factors] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GroupingSub_Grouping_GroupingId] FOREIGN KEY ([GroupingId]) REFERENCES [Grouping] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_GroupingSub_Process_Processid] FOREIGN KEY ([Processid]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION
);

CREATE TABLE [CompanyDetails] (
    [CompanyId] int NOT NULL IDENTITY,
    [CompanyName] nvarchar(150) NOT NULL,
    [CompanyCode] nvarchar(20) NULL,
    [BusinessType] nvarchar(100) NULL,
    [IndustryType] nvarchar(100) NULL,
    [RegisteredAddress] nvarchar(300) NOT NULL,
    [BillingAddress] nvarchar(300) NOT NULL,
    [ShippingAddress] nvarchar(300) NULL,
    [City] nvarchar(100) NULL,
    [StateName] nvarchar(100) NOT NULL,
    [StateCode] int NOT NULL,
    [Country] nvarchar(100) NULL,
    [ZipCode] nvarchar(10) NOT NULL,
    [PhoneNumber] nvarchar(20) NULL,
    [MobileNumber] nvarchar(15) NULL,
    [EmailId] nvarchar(100) NULL,
    [Website] nvarchar(100) NULL,
    [GSTIN] nvarchar(15) NOT NULL,
    [PAN] nvarchar(10) NOT NULL,
    [IECNumber] nvarchar(30) NULL,
    [IsEOURegistered] bit NOT NULL,
    [EOUType] nvarchar(50) NULL,
    [LUTNumber] nvarchar(50) NULL,
    [BankAuthorizedDealerCode] nvarchar(30) NULL,
    [EOURegistrationNo] nvarchar(50) NULL,
    [EOURegistrationDate] datetime2 NULL,
    [EOUStatus] nvarchar(20) NULL,
    [EOUValidityTill] datetime2 NULL,
    [FinancialYearType] nvarchar(20) NOT NULL,
    [OpeningBalance] decimal(18,2) NOT NULL,
    [OpeningBalanceDate] datetime2 NOT NULL,
    [LogoUrl] nvarchar(max) NULL,
    [LogoPath] nvarchar(max) NULL,
    [IsoLogoUrl] nvarchar(max) NULL,
    [IsoLogoPath] nvarchar(max) NULL,
    [CurrencyCode] int NOT NULL,
    [TimeZone] nvarchar(100) NULL,
    [CIN] nvarchar(21) NULL,
    [TIN] nvarchar(15) NULL,
    [BankName] nvarchar(100) NULL,
    [BankBranch] nvarchar(100) NULL,
    [BankAccountNumber] nvarchar(20) NULL,
    [AccountType] nvarchar(20) NULL,
    [IFSCCode] nvarchar(11) NULL,
    [BankAddress] nvarchar(300) NULL,
    [BankCity] nvarchar(max) NULL,
    [BankState] nvarchar(max) NULL,
    [MICRCode] nvarchar(9) NULL,
    [SWIFTCode] nvarchar(100) NULL,
    [UdyamNumber] nvarchar(30) NULL,
    [PFRegistrationNumber] nvarchar(25) NULL,
    [ESIRegistrationNumber] nvarchar(25) NULL,
    [ShopEstablishmentNumber] nvarchar(30) NULL,
    [ExciseRegistrationNumber] nvarchar(30) NULL,
    [SEZRegistrationNumber] nvarchar(30) NULL,
    [CustomsRegistrationNumber] nvarchar(30) NULL,
    [AlternateEmail] nvarchar(100) NULL,
    [ContactPersonName] nvarchar(100) NULL,
    [CustomFinancialYearType] nvarchar(max) NULL,
    [CustomBusinessType] nvarchar(max) NULL,
    [CustomIndustryType] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [DecimalPlaces] int NOT NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_CompanyDetails] PRIMARY KEY ([CompanyId]),
    CONSTRAINT [FK_CompanyDetails_Currency_CurrencyCode] FOREIGN KEY ([CurrencyCode]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_CompanyDetails_State_StateCode] FOREIGN KEY ([StateCode]) REFERENCES [State] ([StateCode]) ON DELETE CASCADE
);

CREATE TABLE [Customer] (
    [CustId] int NOT NULL IDENTITY,
    [CustName] nvarchar(100) NOT NULL,
    [CustAddr] nvarchar(250) NOT NULL,
    [GSTNo] nvarchar(15) NOT NULL,
    [PANNo] nvarchar(10) NULL,
    [VendorCode] nvarchar(50) NULL,
    [ContactNo] nvarchar(15) NULL,
    [StateId] int NOT NULL,
    [StateName] nvarchar(100) NOT NULL,
    [OpenBal] decimal(18,2) NULL,
    [OpenBalPndg] decimal(18,2) NULL,
    [OpenBalDate] datetime2 NULL,
    [Email] nvarchar(100) NULL,
    [Inactive] bit NOT NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    [Remark] nvarchar(250) NULL,
    [PinCode] nvarchar(6) NOT NULL,
    [Scope] nvarchar(100) NULL,
    [BusiType] nvarchar(50) NOT NULL,
    [TanNo] nvarchar(50) NULL,
    [CINNo] nvarchar(50) NULL,
    [RejectRetrac] bit NOT NULL,
    [CurrId] int NOT NULL,
    [BankDetails] nvarchar(500) NULL,
    [Location] nvarchar(50) NOT NULL,
    [Distance] float NOT NULL,
    [TDS] decimal(18,3) NOT NULL,
    [TDSExmptdAmt] decimal(18,3) NOT NULL,
    [TDSBillval] decimal(18,3) NOT NULL,
    [TDSDeductper] decimal(18,3) NOT NULL,
    [TdsDeduct] bit NOT NULL,
    [SupTyp] nvarchar(10) NOT NULL,
    [TdsDeductInSales] bit NOT NULL,
    [LineId] bit NOT NULL,
    [IsWoNoReq] bit NOT NULL,
    [TaxValidate] bit NOT NULL,
    CONSTRAINT [PK_Customer] PRIMARY KEY ([CustId]),
    CONSTRAINT [FK_Customer_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Customer_State_StateId] FOREIGN KEY ([StateId]) REFERENCES [State] ([StateCode]) ON DELETE CASCADE
);

CREATE TABLE [Leads] (
    [LeadId] int NOT NULL IDENTITY,
    [LeadName] nvarchar(150) NOT NULL,
    [ContactPerson] nvarchar(150) NULL,
    [Designation] nvarchar(150) NULL,
    [PhoneNo] nvarchar(13) NULL,
    [LeadOwner] nvarchar(150) NULL,
    [LeadSource] nvarchar(150) NULL,
    [Email] nvarchar(50) NULL,
    [LeadStatus] nvarchar(150) NULL,
    [Address] nvarchar(250) NULL,
    [StateId] int NOT NULL,
    [StateName] nvarchar(50) NULL,
    [Country] nvarchar(50) NULL,
    [City] nvarchar(50) NULL,
    [PinCode] nvarchar(6) NULL,
    [WebSite] nvarchar(50) NULL,
    [BusiType] nvarchar(25) NULL,
    [SupType] nvarchar(25) NULL,
    [CurrId] int NULL,
    [GSTNo] nvarchar(15) NULL,
    [PANNo] nvarchar(10) NULL,
    [Remarks] nvarchar(max) NULL,
    [LeadTally] bit NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Leads] PRIMARY KEY ([LeadId]),
    CONSTRAINT [FK_Leads_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Leads_State_StateId] FOREIGN KEY ([StateId]) REFERENCES [State] ([StateCode]) ON DELETE CASCADE
);

CREATE TABLE [Vendor] (
    [VendorCode] int NOT NULL IDENTITY,
    [VendorName] nvarchar(150) NOT NULL,
    [VendorAddress] nvarchar(300) NOT NULL,
    [PANNo] nvarchar(10) NULL,
    [ContactNo] nvarchar(15) NULL,
    [Scope] nvarchar(250) NULL,
    [GSTNo] nvarchar(15) NOT NULL,
    [CustomerCode] nvarchar(15) NULL,
    [OpenBal] decimal(18,2) NULL,
    [OpenBalPndg] decimal(18,2) NULL,
    [OpenBalDate] datetime2 NULL,
    [Email] nvarchar(100) NULL,
    [BusiType] nvarchar(50) NOT NULL,
    [Inactive] bit NOT NULL,
    [SSI] bit NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    [BankName] nvarchar(100) NULL,
    [BankAccountNo] nvarchar(20) NULL,
    [BankIFSCCode] nvarchar(11) NULL,
    [BankBranchName] nvarchar(100) NULL,
    [StateName] nvarchar(100) NOT NULL,
    [StateCode] int NOT NULL,
    [Location] nvarchar(100) NULL,
    [PinCode] nvarchar(6) NOT NULL,
    [TDS] decimal(18,3) NOT NULL,
    [TDSExmptdAmt] decimal(18,3) NOT NULL,
    [TDSBillval] decimal(18,3) NOT NULL,
    [TDSDeductper] decimal(18,3) NOT NULL,
    [TdsDeduct] bit NOT NULL,
    [IsitPurch] bit NOT NULL,
    [IsitSubCon] bit NOT NULL,
    [Remarks] nvarchar(500) NULL,
    [TANNo] nvarchar(50) NULL,
    [CINNo] nvarchar(50) NULL,
    [Country] nvarchar(100) NULL,
    [RejectionRetract] bit NOT NULL,
    [IsAllowAccRejRew] bit NOT NULL,
    [Distance] float NOT NULL,
    [TaxValidate] bit NOT NULL,
    [TermsAndCondition] nvarchar(500) NULL,
    [YearOfEstd] nvarchar(50) NULL,
    [PreviousYearTurnover] nvarchar(50) NULL,
    [NoofEmployee] int NOT NULL,
    [ProdMfg] nvarchar(50) NULL,
    [MajorCust] nvarchar(max) NULL,
    [MfgFacility] nvarchar(max) NULL,
    [InspectionFacility] nvarchar(max) NULL,
    [AnyQualSysFoll] nvarchar(max) NULL,
    [AnyProdApprvl] nvarchar(max) NULL,
    [CouldMeetQuantityReq] nvarchar(5) NULL,
    [CompnyType] nvarchar(50) NULL,
    [ManintngDocs] nvarchar(5) NULL,
    [FAIMaintained] nvarchar(5) NULL,
    [FODMaintained] nvarchar(5) NULL,
    [CurrId] int NULL,
    CONSTRAINT [PK_Vendor] PRIMARY KEY ([VendorCode]),
    CONSTRAINT [FK_Vendor_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Vendor_State_StateCode] FOREIGN KEY ([StateCode]) REFERENCES [State] ([StateCode]) ON DELETE CASCADE
);

CREATE TABLE [ProductionIssueAssy] (
    [IssueId] int NOT NULL IDENTITY,
    [IssueNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [IssueDate] datetime2 NOT NULL,
    [IssueDateNow] datetime2 NOT NULL,
    [IssueToWhom] nvarchar(100) NULL,
    [StoreIssId] int NOT NULL,
    [NoOfItems] int NOT NULL,
    [MainRemark] nvarchar(300) NULL,
    [IssueTally] bit NOT NULL,
    [IssueQty] decimal(18,3) NOT NULL,
    [CreatedBy] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProductionIssueAssy] PRIMARY KEY ([IssueId]),
    CONSTRAINT [FK_ProductionIssueAssy_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [ProductionReturnAssy] (
    [ReturnId] int NOT NULL IDENTITY,
    [IsNoInspection] bit NOT NULL,
    [Rejection] bit NOT NULL,
    [Return] bit NOT NULL,
    [ReturnNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [ReturnDate] datetime2 NOT NULL,
    [ReturnDateNow] datetime2 NOT NULL,
    [MainRemark] nvarchar(250) NULL,
    [ReturnBy] nvarchar(max) NOT NULL,
    [AddStoreId] int NULL,
    [ReturnTally] bit NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProductionReturnAssy] PRIMARY KEY ([ReturnId]),
    CONSTRAINT [FK_ProductionReturnAssy_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionSCNAssy] (
    [SCNId] int NOT NULL IDENTITY,
    [SCNNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [SCNDate] datetime2 NOT NULL,
    [SCNDateNow] datetime2 NOT NULL,
    [MainRemark] nvarchar(250) NULL,
    [AddStoreId] int NULL,
    [IssueStoreId] int NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProductionSCNAssy] PRIMARY KEY ([SCNId]),
    CONSTRAINT [FK_ProductionSCNAssy_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionSCNAssy_Stores_IssueStoreId] FOREIGN KEY ([IssueStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionSCNComp] (
    [SCNId] int NOT NULL IDENTITY,
    [SCNNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [SCNDate] datetime2 NOT NULL,
    [SCNDateNow] datetime2 NOT NULL,
    [MainRemark] nvarchar(250) NULL,
    [AddStoreId] int NULL,
    [IssueStoreId] int NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProductionSCNComp] PRIMARY KEY ([SCNId]),
    CONSTRAINT [FK_ProductionSCNComp_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionSCNComp_Stores_IssueStoreId] FOREIGN KEY ([IssueStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [StoreMap] (
    [Id] int NOT NULL IDENTITY,
    [SlNo] int NOT NULL,
    [ScreenName] nvarchar(max) NOT NULL,
    [FormName] nvarchar(max) NOT NULL,
    [StoreId] int NULL,
    CONSTRAINT [PK_StoreMap] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StoreMap_Stores_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ToolCribIssue] (
    [TCIssueId] int NOT NULL IDENTITY,
    [TCIssueNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(20) NOT NULL,
    [TCIssueDate] datetime2 NOT NULL,
    [TCIssueDateNow] datetime2 NOT NULL,
    [TCIssueTally] bit NOT NULL,
    [CategoryCode] int NULL,
    [StoreId] int NULL,
    [IssuedToWhom] nvarchar(100) NULL,
    [IsReturn] bit NOT NULL,
    [MainRemarks] nvarchar(300) NULL,
    [Description] nvarchar(300) NULL,
    [NoOfItems] int NOT NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ToolCribIssue] PRIMARY KEY ([TCIssueId]),
    CONSTRAINT [FK_ToolCribIssue_Category_CategoryCode] FOREIGN KEY ([CategoryCode]) REFERENCES [Category] ([CategoryCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ToolCribIssue_Stores_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ToolCribReturns] (
    [TCReturnId] int NOT NULL IDENTITY,
    [TCReturnNo] nvarchar(max) NOT NULL,
    [TCReturnDate] datetime2 NOT NULL,
    [TCReturnDateNow] datetime2 NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [FromWhom] nvarchar(100) NOT NULL,
    [NoOfItems] int NOT NULL,
    [MainRemarks] nvarchar(300) NULL,
    [BreakageRemarks] nvarchar(300) NULL,
    [StoreId] int NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ToolCribReturns] PRIMARY KEY ([TCReturnId]),
    CONSTRAINT [FK_ToolCribReturns_Stores_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [Item] (
    [ItemId] int NOT NULL IDENTITY,
    [ItemCode] nvarchar(250) NOT NULL,
    [ItemName] nvarchar(250) NOT NULL,
    [Specification] nvarchar(500) NULL,
    [DrawingNo] nvarchar(50) NULL,
    [Barcode] nvarchar(max) NULL,
    [QRCode] nvarchar(max) NULL,
    [ImagePath] nvarchar(max) NULL,
    [BtOtorMfg] nvarchar(max) NOT NULL,
    [Remarks] nvarchar(1000) NULL,
    [CategoryCode] int NOT NULL,
    [Hide] bit NOT NULL,
    [MeasureUnit] nvarchar(450) NOT NULL,
    [PurchaseUnit] nvarchar(max) NULL,
    [UnitConvert] decimal(18,4) NULL,
    [RackNo] nvarchar(50) NULL,
    [ROL] decimal(18,3) NULL,
    [MOL] decimal(18,3) NULL,
    [leadTime] int NULL,
    [PartWeight] decimal(18,3) NOT NULL,
    [BinLocation] nvarchar(max) NULL,
    [ConsiderAsRm] bit NOT NULL,
    [Make] nvarchar(100) NULL,
    [RmId] int NULL,
    [Shape] nvarchar(max) NULL,
    [Density] decimal(18,3) NOT NULL,
    [Length] decimal(18,3) NOT NULL,
    [Width] decimal(18,3) NOT NULL,
    [Height] decimal(18,3) NOT NULL,
    [Thickness] decimal(18,3) NOT NULL,
    [WallThickness] decimal(18,3) NOT NULL,
    [OuterDia] decimal(18,3) NOT NULL,
    [InnerDia] decimal(18,3) NOT NULL,
    [Weight] decimal(18,3) NOT NULL,
    [BatchNo] nvarchar(max) NULL,
    [Rate] decimal(18,3) NOT NULL,
    [AltRate] decimal(18,3) NOT NULL,
    [HSNCode] nvarchar(max) NOT NULL,
    [SACCode] nvarchar(max) NOT NULL,
    [IsServcS] nvarchar(max) NULL,
    [IsServcL] nvarchar(max) NULL,
    [CGST] decimal(5,3) NOT NULL,
    [SGST] decimal(5,3) NOT NULL,
    [IGST] decimal(5,3) NOT NULL,
    [Rev] nvarchar(max) NULL,
    [RevItemId] int NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedDate] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [ModifiedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Item] PRIMARY KEY ([ItemId]),
    CONSTRAINT [FK_Item_Category_CategoryCode] FOREIGN KEY ([CategoryCode]) REFERENCES [Category] ([CategoryCode]) ON DELETE CASCADE,
    CONSTRAINT [FK_Item_RawMaterial_RmId] FOREIGN KEY ([RmId]) REFERENCES [RawMaterial] ([RMId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Item_UOM_MeasureUnit] FOREIGN KEY ([MeasureUnit]) REFERENCES [UOM] ([UnitCode]) ON DELETE CASCADE
);

CREATE TABLE [CostCenter] (
    [Id] int NOT NULL IDENTITY,
    [ProjectTypeId] int NOT NULL,
    [ProjectNo] nvarchar(15) NOT NULL,
    [CostCenterName] nvarchar(150) NOT NULL,
    [CustId] int NOT NULL,
    [AllocatedBudget] decimal(18,2) NOT NULL,
    [TotalBudget] decimal(18,2) NOT NULL,
    [AvailableBudget] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(80) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(80) NULL,
    [ModifiedDate] datetime2 NULL,
    [IsClosed] bit NOT NULL,
    [IsDispatch] bit NOT NULL,
    [ProjectStatus] nvarchar(15) NULL,
    [Description] nvarchar(200) NULL,
    [AssToEnq] bit NOT NULL,
    [AssToQuote] bit NOT NULL,
    [AssToMfgPO] bit NOT NULL,
    [StartDate] datetime2 NULL,
    [EndDate] datetime2 NULL,
    [BroughtOutMechanical] decimal(18,2) NOT NULL,
    [MechanicalFabricated] decimal(18,2) NOT NULL,
    [CEFieldElement] decimal(18,2) NOT NULL,
    [CePanelElement] decimal(18,2) NOT NULL,
    [MechanicalDesign] decimal(18,2) NOT NULL,
    [ElectricalDesign] decimal(18,2) NOT NULL,
    [PlcofflineProgram] decimal(18,2) NOT NULL,
    [SoftwareDesign] decimal(18,2) NOT NULL,
    [MechanicalAssembly] decimal(18,2) NOT NULL,
    [ElectricalWiring] decimal(18,2) NOT NULL,
    [Commision] decimal(18,2) NOT NULL,
    [PLCOnlineProgram] decimal(18,2) NOT NULL,
    [ProjectManager] nvarchar(80) NOT NULL,
    [RawMaterial] decimal(18,2) NOT NULL,
    [ToolingCost] decimal(18,2) NOT NULL,
    [Fabrication] decimal(18,2) NOT NULL,
    [Machining] decimal(18,2) NOT NULL,
    [Finishing] decimal(18,2) NOT NULL,
    [DesignCost] decimal(18,2) NOT NULL,
    [AssemblyFAT] decimal(18,2) NOT NULL,
    [Installation] decimal(18,2) NOT NULL,
    [Documentation] decimal(18,2) NOT NULL,
    [Logistics] decimal(18,2) NOT NULL,
    [FinancialCost] decimal(18,2) NOT NULL,
    [AdminOverHead] decimal(18,2) NOT NULL,
    [Others] decimal(18,2) NOT NULL,
    [ConsumableAmt] decimal(18,2) NOT NULL,
    [MaintenanceAmt] decimal(18,2) NOT NULL,
    [SafetyAmt] decimal(18,2) NOT NULL,
    [ServiceDabaspetAmt] decimal(18,2) NOT NULL,
    [ServiceHalolAmt] decimal(18,2) NOT NULL,
    [CapexAmt] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_CostCenter] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CostCenter_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_CostCenter_ProjectTypeMaster_ProjectTypeId] FOREIGN KEY ([ProjectTypeId]) REFERENCES [ProjectTypeMaster] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [CustomerIndirect] (
    [AltCustId] int NOT NULL IDENTITY,
    [CustId] int NOT NULL,
    [AltCustName] nvarchar(150) NULL,
    [AltCustAddr1] nvarchar(250) NULL,
    [AltCustAddr2] nvarchar(250) NULL,
    [City] nvarchar(100) NULL,
    [Country] nvarchar(100) NULL,
    [Email] nvarchar(100) NULL,
    [GSTNo] nvarchar(15) NULL,
    [State] nvarchar(50) NULL,
    [Pincode] nvarchar(6) NULL,
    [ContactPerson] nvarchar(100) NULL,
    [ContactNo] nvarchar(10) NULL,
    [PANNo] nvarchar(10) NULL,
    CONSTRAINT [PK_CustomerIndirect] PRIMARY KEY ([AltCustId]),
    CONSTRAINT [FK_CustomerIndirect_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE
);

CREATE TABLE [EnquirySales] (
    [EnquiryId] int NOT NULL IDENTITY,
    [Prefix] nvarchar(10) NULL,
    [EnquiryNo] nvarchar(30) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [EnquiryDate] datetime2 NOT NULL,
    [EnquiryDateNow] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [NoOfItems] int NOT NULL,
    [MainRemarks] nvarchar(250) NULL,
    [KindOfAttention] nvarchar(80) NULL,
    [TotalValue] decimal(18,4) NOT NULL,
    [EnquiryTally] bit NOT NULL,
    [MfgORLab] bit NOT NULL,
    [Cancel] bit NOT NULL,
    [CancelReason] nvarchar(max) NULL,
    [CancelDate] datetime2 NULL,
    [CancelBy] nvarchar(max) NULL,
    [ShortClose] bit NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    [POCName] nvarchar(80) NULL,
    [POCContactNo] nvarchar(max) NULL,
    [ExpectedReplyDate] datetime2 NULL,
    CONSTRAINT [PK_EnquirySales] PRIMARY KEY ([EnquiryId]),
    CONSTRAINT [FK_EnquirySales_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE
);

CREATE TABLE [LabourGRN] (
    [GRNId] int NOT NULL IDENTITY,
    [CustId] int NOT NULL,
    [GRNNo] nvarchar(30) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [GRNDate] datetime2 NOT NULL,
    [GRNDateNow] datetime2 NOT NULL,
    [RefDcNo] nvarchar(max) NOT NULL,
    [RefDcDate] datetime2 NULL,
    [DcTally] bit NOT NULL,
    [DcCancel] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [ShortClose] bit NOT NULL,
    [AddStoreId] int NOT NULL,
    [NoOfItems] int NULL,
    [TransportMode] nvarchar(30) NULL,
    [VehicleNo] nvarchar(20) NULL,
    [TransFrom] nvarchar(100) NULL,
    [TransTo] nvarchar(100) NULL,
    [Remarks] nvarchar(200) NULL,
    [KindofAttention] nvarchar(100) NULL,
    [CancelReason] nvarchar(150) NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    [WithoutPoGRN] bit NOT NULL,
    CONSTRAINT [PK_LabourGRN] PRIMARY KEY ([GRNId]),
    CONSTRAINT [FK_LabourGRN_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourGRN_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [LabourSCN] (
    [SCNId] int NOT NULL IDENTITY,
    [Suffix] nvarchar(10) NOT NULL,
    [SCNNo] nvarchar(15) NOT NULL,
    [SCNDate] datetime2 NOT NULL,
    [SCNDateNow] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [StoreIssId] int NOT NULL,
    [StoreIssueStoreId] int NULL,
    [AddStoreId] int NOT NULL,
    [SCNCancel] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [ShortClose] bit NOT NULL,
    [SCNTally] bit NOT NULL,
    [MainRemarks] nvarchar(300) NULL,
    [KindofAttention] nvarchar(200) NULL,
    [NoOfItems] int NOT NULL,
    [CancelReason] nvarchar(300) NULL,
    [CanceledBy] nvarchar(50) NOT NULL,
    [IsLevel1] bit NOT NULL,
    [IsLevel2] bit NOT NULL,
    [IsLevel3] bit NOT NULL,
    [IsLevel4] bit NOT NULL,
    [Level1Sign] nvarchar(50) NULL,
    [Level2Sign] nvarchar(50) NULL,
    [Level3Sign] nvarchar(50) NULL,
    [Level4Sign] nvarchar(50) NULL,
    [Authorized] bit NOT NULL,
    [ApprovedBy] nvarchar(50) NULL,
    [ApprovalDate] datetime2 NULL,
    [IsRejected] bit NOT NULL,
    [RejectReason] nvarchar(300) NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_LabourSCN] PRIMARY KEY ([SCNId]),
    CONSTRAINT [FK_LabourSCN_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourSCN_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourSCN_Stores_StoreIssueStoreId] FOREIGN KEY ([StoreIssueStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionIssueComp] (
    [IssueId] int NOT NULL IDENTITY,
    [IssueNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [IssueDate] datetime2 NOT NULL,
    [IssueDateNow] datetime2 NOT NULL,
    [IssueToWhom] nvarchar(100) NULL,
    [StoreIssId] int NOT NULL,
    [CustId] int NULL,
    [NoOfItems] int NOT NULL,
    [IssueQty] decimal(18,3) NOT NULL,
    [MainRemark] nvarchar(300) NULL,
    [IssueTally] bit NOT NULL,
    [CreatedBy] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProductionIssueComp] PRIMARY KEY ([IssueId]),
    CONSTRAINT [FK_ProductionIssueComp_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueComp_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [ProductionReturnComp] (
    [ReturnId] int NOT NULL IDENTITY,
    [IsNoInspection] bit NOT NULL,
    [Rejection] bit NOT NULL,
    [Return] bit NOT NULL,
    [ReturnNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [ReturnDate] datetime2 NOT NULL,
    [ReturnDateNow] datetime2 NOT NULL,
    [CustId] int NULL,
    [MainRemark] nvarchar(250) NULL,
    [ReturnBy] nvarchar(max) NOT NULL,
    [AddStoreId] int NULL,
    [ReturnTally] bit NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProductionReturnComp] PRIMARY KEY ([ReturnId]),
    CONSTRAINT [FK_ProductionReturnComp_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnComp_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ContactPerson] (
    [Id] int NOT NULL IDENTITY,
    [CustId] int NULL,
    [ContactPersonName] nvarchar(50) NULL,
    [PhoneNo] nvarchar(10) NULL,
    [Email] nvarchar(50) NULL,
    [Designation] nvarchar(50) NULL,
    [Category] nvarchar(50) NULL,
    [LeadId] int NULL,
    CONSTRAINT [PK_ContactPerson] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ContactPerson_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ContactPerson_Leads_LeadId] FOREIGN KEY ([LeadId]) REFERENCES [Leads] ([LeadId]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseGRN] (
    [GRNId] int NOT NULL IDENTITY,
    [Suffix] nvarchar(10) NOT NULL,
    [GRNNo] nvarchar(15) NOT NULL,
    [GRNDate] datetime2 NOT NULL,
    [GRNDateNow] datetime2 NOT NULL,
    [VendorCode] int NULL,
    [RefDcNo] nvarchar(50) NULL,
    [RefDcDate] datetime2 NULL,
    [RefInvNo] nvarchar(50) NULL,
    [RefInvDate] datetime2 NULL,
    [MainRemarks] nvarchar(250) NULL,
    [AddStoreId] int NOT NULL,
    [NoOfItems] int NULL,
    [GRNCancel] bit NOT NULL,
    [ShortClose] bit NOT NULL,
    [GRNTally] bit NOT NULL,
    [IsWithoutPoGRN] bit NOT NULL,
    [CreatedBy] nvarchar(80) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(80) NULL,
    [ModifiedDate] datetime2 NULL,
    [IsWithoutInspection] bit NOT NULL,
    [KindofAttention] nvarchar(max) NULL,
    [CancelReason] nvarchar(max) NULL,
    [CancelDate] datetime2 NULL,
    [CancelBy] nvarchar(max) NULL,
    CONSTRAINT [PK_PurchaseGRN] PRIMARY KEY ([GRNId]),
    CONSTRAINT [FK_PurchaseGRN_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseGRN_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseSCN] (
    [SCNId] int NOT NULL IDENTITY,
    [Suffix] nvarchar(10) NOT NULL,
    [SCNNo] nvarchar(15) NOT NULL,
    [SCNDate] datetime2 NOT NULL,
    [SCNDateNow] datetime2 NOT NULL,
    [VendorCode] int NOT NULL,
    [AddStoreId] int NOT NULL,
    [StoreIssId] int NOT NULL,
    [SCNCancel] bit NOT NULL,
    [SCNTally] bit NOT NULL,
    [ShortClose] bit NOT NULL,
    [MainRemarks] nvarchar(500) NULL,
    [KindofAttention] nvarchar(80) NULL,
    [NoOfItems] int NOT NULL,
    [CancelReason] nvarchar(250) NULL,
    [CancelBy] nvarchar(max) NULL,
    [CancelDate] datetime2 NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    [IsLevel1] bit NOT NULL,
    [IsLevel2] bit NOT NULL,
    [IsLevel3] bit NOT NULL,
    [IsLevel4] bit NOT NULL,
    [Level1Sign] nvarchar(max) NULL,
    [Level2Sign] nvarchar(max) NULL,
    [Level3Sign] nvarchar(max) NULL,
    [Level4Sign] nvarchar(max) NULL,
    [Authorized] bit NOT NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [ApprovalDate] datetime2 NULL,
    [IsRejected] bit NOT NULL,
    [RejectReason] nvarchar(max) NULL,
    CONSTRAINT [PK_PurchaseSCN] PRIMARY KEY ([SCNId]),
    CONSTRAINT [FK_PurchaseSCN_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseSCN_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseSCN_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE CASCADE
);

CREATE TABLE [SubConGRN] (
    [GRNId] int NOT NULL IDENTITY,
    [IsWithoutPoDc] bit NOT NULL,
    [IsNoInspection] bit NOT NULL,
    [IsManual] bit NOT NULL,
    [Rejection] bit NOT NULL,
    [Return] bit NOT NULL,
    [GRNNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [GRNDate] datetime2 NOT NULL,
    [GRNDateNow] datetime2 NOT NULL,
    [VendorCode] int NOT NULL,
    [NoOfItems] int NOT NULL,
    [MainRemark] nvarchar(250) NULL,
    [PartyDC] nvarchar(max) NOT NULL,
    [PartyDCDate] datetime2 NOT NULL,
    [AddStoreId] int NULL,
    [GRNTally] bit NOT NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_SubConGRN] PRIMARY KEY ([GRNId]),
    CONSTRAINT [FK_SubConGRN_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRN_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE CASCADE
);

CREATE TABLE [SubConSCN] (
    [SCNId] int NOT NULL IDENTITY,
    [SCNNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [SCNDate] datetime2 NOT NULL,
    [SCNDateNow] datetime2 NOT NULL,
    [MainRemark] nvarchar(250) NULL,
    [VendorCode] int NOT NULL,
    [AddStoreId] int NULL,
    [IssueStoreId] int NULL,
    [SCNCancel] bit NOT NULL,
    [SCNTally] bit NOT NULL,
    [MainRemarks] nvarchar(500) NULL,
    [CancelReason] nvarchar(250) NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_SubConSCN] PRIMARY KEY ([SCNId]),
    CONSTRAINT [FK_SubConSCN_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConSCN_Stores_IssueStoreId] FOREIGN KEY ([IssueStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConSCN_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE CASCADE
);

CREATE TABLE [VendorContact] (
    [Id] int NOT NULL IDENTITY,
    [VendorCode] int NULL,
    [ContactPerson] nvarchar(100) NULL,
    [ContactNo] nvarchar(15) NULL,
    [Email] nvarchar(100) NULL,
    CONSTRAINT [PK_VendorContact] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VendorContact_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [VendorInDirect] (
    [AltVendorCode] int NOT NULL IDENTITY,
    [VendorCode] int NULL,
    [AltVendorName] nvarchar(100) NOT NULL,
    [AltVendorAddr1] nvarchar(250) NULL,
    [AltVendorAddr2] nvarchar(250) NULL,
    [City] nvarchar(50) NULL,
    [Country] nvarchar(100) NULL,
    [Email] nvarchar(100) NULL,
    [GSTNo] nvarchar(15) NULL,
    [StateName] nvarchar(80) NULL,
    [PinCode] nvarchar(6) NULL,
    [PANNo] nvarchar(10) NULL,
    [ContactPerson] nvarchar(50) NULL,
    [ContactNo] nvarchar(10) NULL,
    CONSTRAINT [PK_VendorInDirect] PRIMARY KEY ([AltVendorCode]),
    CONSTRAINT [FK_VendorInDirect_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [AssemblyModify] (
    [AssyModifyId] int NOT NULL IDENTITY,
    [RecNo] int NOT NULL,
    [AssyId] int NULL,
    [ItemId] int NULL,
    [UtilityQty] decimal(18,3) NOT NULL,
    [Remark] nvarchar(max) NULL,
    [Cancel] bit NOT NULL,
    [ProcessId] int NULL,
    [CreatedBy] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_AssemblyModify] PRIMARY KEY ([AssyModifyId]),
    CONSTRAINT [FK_AssemblyModify_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssemblyModify_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssemblyModify_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION
);

CREATE TABLE [CompMaster] (
    [Id] int NOT NULL IDENTITY,
    [CompItemId] int NULL,
    [RMId] int NOT NULL,
    [Weight] decimal(18,3) NOT NULL,
    [OtherDet] nvarchar(max) NULL,
    [LabWORM] bit NOT NULL,
    [IsDefaultRM] bit NOT NULL,
    [EBLength] decimal(18,3) NOT NULL,
    [EBWidth] decimal(18,3) NOT NULL,
    [CreatedBy] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_CompMaster] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CompMaster_Item_CompItemId] FOREIGN KEY ([CompItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CompMaster_Item_RMId] FOREIGN KEY ([RMId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [FinalInspectionRef] (
    [Id] int NOT NULL IDENTITY,
    [ItemID] int NOT NULL,
    [InsRefData] NVARCHAR(MAX) NULL,
    [TotRows] smallint NOT NULL,
    CONSTRAINT [PK_FinalInspectionRef] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FinalInspectionRef_Item_ItemID] FOREIGN KEY ([ItemID]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [IncomingInspectionRef] (
    [Id] int NOT NULL IDENTITY,
    [ItemID] int NOT NULL,
    [ProcessId] int NOT NULL,
    [InsRefData] NVARCHAR(MAX) NULL,
    [TotRows] smallint NOT NULL,
    CONSTRAINT [PK_IncomingInspectionRef] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_IncomingInspectionRef_Item_ItemID] FOREIGN KEY ([ItemID]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [InspectionRef] (
    [Id] int NOT NULL IDENTITY,
    [ItemID] int NOT NULL,
    [ProcessId] int NOT NULL,
    [InsRefData] NVARCHAR(MAX) NULL,
    [TotRows] smallint NOT NULL,
    CONSTRAINT [PK_InspectionRef] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InspectionRef_Item_ItemID] FOREIGN KEY ([ItemID]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [InstrumentDetails] (
    [Id] int NOT NULL IDENTITY,
    [ItemId] int NOT NULL,
    [UniqueId] nvarchar(250) NOT NULL,
    [Frequency] nvarchar(250) NULL,
    [Range] nvarchar(250) NULL,
    [LeastCount] nvarchar(250) NULL,
    [OtherDetails] nvarchar(250) NULL,
    [NextCalibrate] datetime2 NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_InstrumentDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InstrumentDetails_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [ItemProductAssign] (
    [Id] int NOT NULL IDENTITY,
    [ItemId] int NOT NULL,
    [CustId] int NOT NULL,
    [ProductName] nvarchar(200) NOT NULL,
    [Description] nvarchar(500) NULL,
    [HSNCode] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ItemProductAssign] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ItemProductAssign_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ItemProductAssign_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [ItemSub] (
    [Id] int NOT NULL IDENTITY,
    [ItemId] int NULL,
    [VendorId] int NULL,
    [CustomerId] int NULL,
    [Rate] decimal(18,2) NOT NULL,
    [ClassId] int NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ItemSub] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ItemSub_Customer_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ItemSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ItemSub_Vendor_VendorId] FOREIGN KEY ([VendorId]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [MasterInspection] (
    [Id] int NOT NULL IDENTITY,
    [InspectNo] nvarchar(250) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [InspectDate] datetime2 NULL,
    [Qty] real NOT NULL,
    [ProcessId] int NULL,
    [ItemId] int NOT NULL,
    [StaffName] nvarchar(max) NOT NULL,
    [Remarks] nvarchar(250) NULL,
    [InspectData] NVARCHAR(MAX) NULL,
    [TotRows] int NOT NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MasterInspection] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MasterInspection_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MasterInspection_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION
);

CREATE TABLE [SCNGen] (
    [SCNGenId] int NOT NULL IDENTITY,
    [SCNGenNo] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [SCNGenDate] datetime2 NOT NULL,
    [StoreId] int NOT NULL,
    [IsWithBom] bit NOT NULL,
    [AssyId] int NULL,
    [SubAssyId] int NULL,
    [SubAssyId2] int NULL,
    [SubAssyId3] int NULL,
    [ReqQty] decimal(18,3) NOT NULL,
    [MainRemark] nvarchar(500) NULL,
    [NoOfItems] int NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_SCNGen] PRIMARY KEY ([SCNGenId]),
    CONSTRAINT [FK_SCNGen_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SCNGen_Item_SubAssyId] FOREIGN KEY ([SubAssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SCNGen_Item_SubAssyId2] FOREIGN KEY ([SubAssyId2]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SCNGen_Item_SubAssyId3] FOREIGN KEY ([SubAssyId3]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SCNGen_Stores_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [StockAdd] (
    [AddId] int NOT NULL IDENTITY,
    [AddDate] datetime2 NOT NULL,
    [ItemId] int NOT NULL,
    [StoreId] int NOT NULL,
    [AddQty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [BatchNo] nvarchar(50) NULL,
    [ScreenCode] int NOT NULL,
    [SubItemRefID] int NOT NULL,
    [RefNo] nvarchar(max) NOT NULL,
    [RefDate] datetime2 NOT NULL,
    [RcSubID] int NULL,
    [Remarks] nvarchar(max) NULL,
    [AddedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    CONSTRAINT [PK_StockAdd] PRIMARY KEY ([AddId]),
    CONSTRAINT [FK_StockAdd_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_StockAdd_Screens_ScreenCode] FOREIGN KEY ([ScreenCode]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_StockAdd_Stores_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [StockIssue] (
    [IssueId] int NOT NULL IDENTITY,
    [IssueDate] datetime2 NOT NULL,
    [ItemId] int NOT NULL,
    [StoreId] int NOT NULL,
    [IssueQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [BatchNo] nvarchar(50) NULL,
    [ScreenCode] int NOT NULL,
    [SubItemRefID] int NULL,
    [RefNo] nvarchar(50) NULL,
    [RefDate] datetime2 NULL,
    [Remarks] nvarchar(max) NULL,
    [IssuedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    CONSTRAINT [PK_StockIssue] PRIMARY KEY ([IssueId]),
    CONSTRAINT [FK_StockIssue_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_StockIssue_Screens_ScreenCode] FOREIGN KEY ([ScreenCode]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_StockIssue_Stores_StoreId] FOREIGN KEY ([StoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [ToolCribIssueSub] (
    [TCIssueSubId] int NOT NULL IDENTITY,
    [TCIssueId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [QtyOut] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [Remark] nvarchar(250) NULL,
    CONSTRAINT [PK_ToolCribIssueSub] PRIMARY KEY ([TCIssueSubId]),
    CONSTRAINT [FK_ToolCribIssueSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ToolCribIssueSub_ToolCribIssue_TCIssueId] FOREIGN KEY ([TCIssueId]) REFERENCES [ToolCribIssue] ([TCIssueId]) ON DELETE CASCADE
);

CREATE TABLE [AssmblyDef] (
    [Id] int NOT NULL IDENTITY,
    [AssmblyID] int NOT NULL,
    [ItemId] int NOT NULL,
    [UtilQty] decimal(18,3) NOT NULL,
    [SlNo] int NOT NULL,
    [CostId] int NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [Cancel] bit NOT NULL,
    [IsComponent] bit NOT NULL,
    [ProcessId] int NULL,
    [StockConvertedQty] decimal(18,2) NOT NULL,
    [PRConvertedQty] decimal(18,2) NOT NULL,
    [Remarks] nvarchar(max) NULL,
    [Completed] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_AssmblyDef] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AssmblyDef_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssmblyDef_Item_AssmblyID] FOREIGN KEY ([AssmblyID]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssmblyDef_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssmblyDef_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE CASCADE
);

CREATE TABLE [MaterialIssNote] (
    [MINId] int NOT NULL IDENTITY,
    [IssueNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [IssueDate] datetime2 NOT NULL,
    [IssueDateNow] datetime2 NOT NULL,
    [ToWhom] nvarchar(100) NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(500) NULL,
    [IsWithBom] bit NOT NULL,
    [AssyId] int NULL,
    [SubAssyId] int NULL,
    [SubAssyId2] int NULL,
    [SubAssyId3] int NULL,
    [ReqQty] decimal(18,3) NOT NULL,
    [StoreIssId] int NOT NULL,
    [CostId] int NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MaterialIssNote] PRIMARY KEY ([MINId]),
    CONSTRAINT [FK_MaterialIssNote_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialIssNote_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialIssNote_Item_SubAssyId] FOREIGN KEY ([SubAssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialIssNote_Item_SubAssyId2] FOREIGN KEY ([SubAssyId2]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialIssNote_Item_SubAssyId3] FOREIGN KEY ([SubAssyId3]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialIssNote_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [StoreInterTrans] (
    [ISTId] int NOT NULL IDENTITY,
    [ISTNo] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [ISTDate] datetime2 NOT NULL,
    [StoreAddId] int NOT NULL,
    [StoreIssueId] int NOT NULL,
    [CostId] int NULL,
    [MainRemark] nvarchar(500) NULL,
    [NoOfItems] int NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_StoreInterTrans] PRIMARY KEY ([ISTId]),
    CONSTRAINT [FK_StoreInterTrans_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StoreInterTrans_Stores_StoreAddId] FOREIGN KEY ([StoreAddId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE,
    CONSTRAINT [FK_StoreInterTrans_Stores_StoreIssueId] FOREIGN KEY ([StoreIssueId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ExpInv] (
    [ExpInvId] int NOT NULL IDENTITY,
    [Prefix] nvarchar(12) NULL,
    [ExpInvNo] nvarchar(15) NOT NULL,
    [Suffix] nvarchar(12) NOT NULL,
    [ExpInvDate] datetime2 NOT NULL,
    [ExpInvDateNow] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [KindOfAttention] nvarchar(100) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(250) NULL,
    [CurrId] int NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [IsCancel] bit NOT NULL,
    [CancelReason] nvarchar(120) NULL,
    [InvTally] bit NOT NULL,
    [StoreIssId] int NULL,
    [DcCumInv] bit NOT NULL,
    [EWayNo] nvarchar(15) NULL,
    [EWayDate] datetime2 NULL,
    [VehicleNo] nvarchar(13) NULL,
    [TransportMode] int NULL,
    [TransFrom] nvarchar(80) NULL,
    [TransTo] nvarchar(80) NULL,
    [SubSupplyType] int NULL,
    [SubSupplyDesc] nvarchar(200) NULL,
    [TransId] nvarchar(20) NULL,
    [TransName] nvarchar(100) NULL,
    [TransDocNo] nvarchar(15) NULL,
    [DriverNo] nvarchar(13) NULL,
    [InvShortClose] bit NOT NULL,
    [IsTaxRequired] bit NOT NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [Balance] decimal(18,4) NOT NULL,
    [TDSAmount] decimal(18,4) NOT NULL,
    [InvoiceRemovalDate] datetime2 NULL,
    [GoodsRemovalDate] datetime2 NULL,
    [CountryOfOrigin] nvarchar(max) NULL,
    [CountryOfDestination] nvarchar(max) NULL,
    [PreCarriage] nvarchar(max) NULL,
    [PlaceOfReceipt] nvarchar(max) NULL,
    [FlightOrVesselNo] nvarchar(max) NULL,
    [PortOfLoading] nvarchar(max) NULL,
    [PortOfDischarge] nvarchar(max) NULL,
    [FinalDestination] nvarchar(max) NULL,
    [GrossWeight] decimal(18,2) NULL,
    [NetWeight] decimal(18,2) NULL,
    [PackageDetails] nvarchar(max) NULL,
    [TransporterAddress] nvarchar(max) NULL,
    [TransporterName] nvarchar(max) NULL,
    [DocketNumber] nvarchar(max) NULL,
    [CompanyType] nvarchar(max) NULL,
    [Incoterm] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ExpInv] PRIMARY KEY ([ExpInvId]),
    CONSTRAINT [FK_ExpInv_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ExpInv_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ExpInv_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]),
    CONSTRAINT [FK_ExpInv_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [LabInv] (
    [LabInvId] int NOT NULL IDENTITY,
    [Prefix] nvarchar(10) NULL,
    [LabInvNo] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [LabInvDate] datetime2 NOT NULL,
    [DueDate] datetime2 NOT NULL,
    [LabInvDateNow] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [KindOfAttention] nvarchar(max) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(max) NULL,
    [CurrId] int NOT NULL,
    [LabInvTally] bit NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [InvCancel] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [CanceledBy] nvarchar(max) NULL,
    [ShortClose] bit NOT NULL,
    [CancelReason] nvarchar(300) NULL,
    [PayTerms] nvarchar(max) NULL,
    [DeliveryTems] nvarchar(max) NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [TDSAmount] decimal(18,2) NOT NULL,
    [Balance] decimal(18,4) NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [TermsId] int NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_LabInv] PRIMARY KEY ([LabInvId]),
    CONSTRAINT [FK_LabInv_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabInv_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabInv_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabInv_TermsAndConditions_TermsId] FOREIGN KEY ([TermsId]) REFERENCES [TermsAndConditions] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [LabourDcOutgoing] (
    [DcId] int NOT NULL IDENTITY,
    [CustId] int NOT NULL,
    [Prefix] nvarchar(10) NULL,
    [DcNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [DcDate] datetime2 NOT NULL,
    [DcDateNow] datetime2 NOT NULL,
    [TransportMode] int NOT NULL,
    [VehicleNo] nvarchar(20) NULL,
    [TransFrom] nvarchar(50) NULL,
    [TransTo] nvarchar(50) NULL,
    [NoOfItems] int NOT NULL,
    [DcCancel] bit NOT NULL,
    [DcTally] bit NOT NULL,
    [Remarks] nvarchar(250) NULL,
    [StoreIssId] int NOT NULL,
    [EwayNo] nvarchar(20) NULL,
    [EwayDate] datetime2 NULL,
    [DcSign] bit NOT NULL,
    [NonReturnDc] bit NOT NULL,
    [ReceivedReturnRM] bit NOT NULL,
    [SCNRejectReworkReturn] bit NOT NULL,
    [TransId] nvarchar(30) NULL,
    [TransName] nvarchar(100) NULL,
    [TransDocNo] nvarchar(30) NULL,
    [SubSupplyType] int NULL,
    [SubSupplyDesc] nvarchar(100) NULL,
    [KindofAttention] nvarchar(100) NULL,
    [CancelReason] nvarchar(150) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShippingId] int NULL,
    [WithoutPoDc] bit NOT NULL,
    [Manual] bit NOT NULL,
    [ShortClose] bit NOT NULL,
    [CanceledDate] datetime2 NULL,
    [RejectionReason] nvarchar(250) NULL,
    [ReduceInvAsPerRej] bit NOT NULL,
    [CanceledBy] nvarchar(50) NOT NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_LabourDcOutgoing] PRIMARY KEY ([DcId]),
    CONSTRAINT [FK_LabourDcOutgoing_CustomerIndirect_ShippingId] FOREIGN KEY ([ShippingId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcOutgoing_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourDcOutgoing_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [MfgDc] (
    [DcId] int NOT NULL IDENTITY,
    [CustId] int NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShippingId] int NULL,
    [IssueStoreId] int NOT NULL,
    [IsPurchaseReturn] bit NOT NULL,
    [VendorCode] int NULL,
    [RefGRNId] int NULL,
    [RefGRNNo] nvarchar(max) NULL,
    [ModeofTrasnport] nvarchar(max) NOT NULL,
    [VehicleNo] nvarchar(max) NOT NULL,
    [TransFrom] nvarchar(50) NULL,
    [TransTo] nvarchar(50) NULL,
    [TransId] nvarchar(100) NULL,
    [TransDocNo] nvarchar(100) NULL,
    [TransName] nvarchar(100) NULL,
    [SubSuppType] nvarchar(20) NULL,
    [EwayBillNo] nvarchar(max) NULL,
    [EwayBillDate] datetime2 NULL,
    [IsWithoutPoDc] bit NOT NULL,
    [DcShortClose] bit NOT NULL,
    [Prefix] nvarchar(10) NULL,
    [DcNo] nvarchar(15) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [DcDate] datetime2 NOT NULL,
    [DcDateNow] datetime2 NOT NULL,
    [Towards] nvarchar(300) NULL,
    [MainRemarks] nvarchar(500) NULL,
    [RejRemark] nvarchar(200) NULL,
    [DcCancel] bit NOT NULL,
    [CancelReason] nvarchar(120) NULL,
    [DcTally] bit NOT NULL,
    [ReduceInvAsPerRej] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MfgDc] PRIMARY KEY ([DcId]),
    CONSTRAINT [FK_MfgDc_CustomerIndirect_ShippingId] FOREIGN KEY ([ShippingId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgDc_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgDc_Stores_IssueStoreId] FOREIGN KEY ([IssueStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgDc_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [MfgInv] (
    [InvId] int NOT NULL IDENTITY,
    [Prefix] nvarchar(12) NULL,
    [InvNo] nvarchar(15) NOT NULL,
    [Suffix] nvarchar(12) NOT NULL,
    [InvDate] datetime2 NOT NULL,
    [InvDateNow] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [KindOfAttention] nvarchar(80) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NULL,
    [DeliveryTems] nvarchar(50) NULL,
    [PayTerms] nvarchar(50) NULL,
    [MainRemark] nvarchar(250) NULL,
    [CurrId] int NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [IsCancel] bit NOT NULL,
    [CancelReason] nvarchar(120) NULL,
    [InvTally] bit NOT NULL,
    [StoreIssId] int NULL,
    [DcCumInv] bit NOT NULL,
    [EWayNo] nvarchar(15) NULL,
    [EWayDate] datetime2 NULL,
    [VehicleNo] nvarchar(13) NULL,
    [TransportMode] int NULL,
    [TransFrom] nvarchar(80) NULL,
    [TransTo] nvarchar(80) NULL,
    [SubSupplyType] int NULL,
    [SubSupplyDesc] nvarchar(200) NULL,
    [TransId] nvarchar(20) NULL,
    [TransName] nvarchar(100) NULL,
    [TransDocNo] nvarchar(15) NULL,
    [DriverNo] nvarchar(10) NULL,
    [LcNo] nvarchar(20) NULL,
    [LcDate] datetime2 NULL,
    [LcExpiryDate] datetime2 NULL,
    [PoShortClose] bit NOT NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [Balance] decimal(18,4) NOT NULL,
    [TDSAmount] decimal(18,4) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MfgInv] PRIMARY KEY ([InvId]),
    CONSTRAINT [FK_MfgInv_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgInv_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgInv_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgInv_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [MfgPo] (
    [PoId] int NOT NULL IDENTITY,
    [MfgORLab] bit NOT NULL,
    [CustId] int NOT NULL,
    [KindOfAttention] nvarchar(max) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [CurrId] int NULL,
    [TodayVal] decimal(18,4) NOT NULL,
    [PoTypeId] int NULL,
    [SaleOrderNo] nvarchar(50) NULL,
    [PONo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [PODate] datetime2 NOT NULL,
    [PODateNow] datetime2 NOT NULL,
    [NoOfItems] int NOT NULL,
    [PayTerms] nvarchar(500) NULL,
    [DeliveryTerms] nvarchar(500) NULL,
    [MainRemark] nvarchar(500) NULL,
    [isRejTrackReq] bit NOT NULL,
    [IsOpenPO] bit NOT NULL,
    [PoTally] bit NOT NULL,
    [PoCancl] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [CancelReason] nvarchar(max) NULL,
    [CancelBy] nvarchar(max) NULL,
    [ShortClose] bit NOT NULL,
    [RejAndRet] bit NOT NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [OANo] nvarchar(50) NULL,
    [OADate] datetime2 NULL,
    [OAWONO] nvarchar(max) NULL,
    [OAWODate] datetime2 NULL,
    [OARemarks] nvarchar(max) NULL,
    [OATerms] nvarchar(max) NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MfgPo] PRIMARY KEY ([PoId]),
    CONSTRAINT [FK_MfgPo_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgPo_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgPo_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgPo_PoType_PoTypeId] FOREIGN KEY ([PoTypeId]) REFERENCES [PoType] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [MfgQuote] (
    [QuoteId] int NOT NULL IDENTITY,
    [MfgOrLab] bit NOT NULL,
    [Prefix] nvarchar(10) NULL,
    [QuoteNo] nvarchar(450) NOT NULL,
    [Suffix] nvarchar(450) NOT NULL,
    [QuoteDate] datetime2 NOT NULL,
    [DueDate] datetime2 NOT NULL,
    [QuoteDateNow] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [KindOfAttention] nvarchar(max) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(max) NULL,
    [CurrId] int NOT NULL,
    [QuotationTally] bit NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [IsCancel] bit NOT NULL,
    [CancelReason] nvarchar(max) NULL,
    [CancelDate] datetime2 NULL,
    [CancelBy] nvarchar(max) NULL,
    [ShortClose] bit NOT NULL,
    [PayTerms] nvarchar(max) NULL,
    [DeliveryTems] nvarchar(max) NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [TermsId] int NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MfgQuote] PRIMARY KEY ([QuoteId]),
    CONSTRAINT [FK_MfgQuote_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgQuote_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgQuote_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgQuote_TermsAndConditions_TermsId] FOREIGN KEY ([TermsId]) REFERENCES [TermsAndConditions] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [PerformaInv] (
    [InvId] int NOT NULL IDENTITY,
    [CustId] int NOT NULL,
    [KindOfAttention] nvarchar(max) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [CurrId] int NULL,
    [TodayVal] decimal(18,4) NOT NULL,
    [Prefix] nvarchar(max) NULL,
    [InvNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [InvDate] datetime2 NOT NULL,
    [InvDateNow] datetime2 NOT NULL,
    [NoOfItems] int NOT NULL,
    [PayTerms] nvarchar(500) NULL,
    [DeliveryTerms] nvarchar(500) NULL,
    [MainRemark] nvarchar(500) NULL,
    [InvCancl] bit NOT NULL,
    [CancelReason] nvarchar(max) NULL,
    [CancelDate] datetime2 NULL,
    [CancelBy] nvarchar(max) NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [BankId] int NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_PerformaInv] PRIMARY KEY ([InvId]),
    CONSTRAINT [FK_PerformaInv_Bank_BankId] FOREIGN KEY ([BankId]) REFERENCES [Bank] ([BankId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PerformaInv_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PerformaInv_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PerformaInv_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE
);

CREATE TABLE [EnquiryFeasibility] (
    [FesId] int NOT NULL IDENTITY,
    [FesNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(max) NULL,
    [FesDate] datetime2 NOT NULL,
    [FesDateNow] datetime2 NOT NULL,
    [RefEnqId] int NOT NULL,
    [RefEnqNo] nvarchar(20) NOT NULL,
    [RefEnqDate] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [Remark] nvarchar(500) NULL,
    [CompatibilityConfm] bit NOT NULL,
    [QuotRefNo] nvarchar(50) NULL,
    [PreparedBy] nvarchar(50) NOT NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_EnquiryFeasibility] PRIMARY KEY ([FesId]),
    CONSTRAINT [FK_EnquiryFeasibility_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EnquiryFeasibility_EnquirySales_RefEnqId] FOREIGN KEY ([RefEnqId]) REFERENCES [EnquirySales] ([EnquiryId]) ON DELETE NO ACTION
);

CREATE TABLE [EnquirySalesSub] (
    [EnquirySubId] int NOT NULL IDENTITY,
    [EnquiryId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [UOM] nvarchar(20) NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [Remark] nvarchar(250) NULL,
    [CostCenterId] int NULL,
    CONSTRAINT [PK_EnquirySalesSub] PRIMARY KEY ([EnquirySubId]),
    CONSTRAINT [FK_EnquirySalesSub_CostCenter_CostCenterId] FOREIGN KEY ([CostCenterId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_EnquirySalesSub_EnquirySales_EnquiryId] FOREIGN KEY ([EnquiryId]) REFERENCES [EnquirySales] ([EnquiryId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EnquirySalesSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [PurchaseInvoice] (
    [InvId] int NOT NULL IDENTITY,
    [InvNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [InvDate] datetime2 NOT NULL,
    [InvDateNow] datetime2 NOT NULL,
    [VendorCode] int NULL,
    [KindOfAttention] nvarchar(50) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NOT NULL,
    [MainRemark] nvarchar(500) NULL,
    [CurrId] int NOT NULL,
    [InvTally] bit NOT NULL,
    [IsAcptRejRewQtyRequired] bit NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [InvCancel] bit NOT NULL,
    [CancelReason] nvarchar(200) NULL,
    [CancelDate] datetime2 NULL,
    [CanceledBy] nvarchar(max) NULL,
    [ShortClose] bit NOT NULL,
    [EWayNo] nvarchar(max) NULL,
    [EWayDate] datetime2 NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,4) NOT NULL,
    [Balance] decimal(18,4) NOT NULL,
    [TDSAmount] decimal(18,4) NOT NULL,
    [TermsId] int NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_PurchaseInvoice] PRIMARY KEY ([InvId]),
    CONSTRAINT [FK_PurchaseInvoice_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseInvoice_VendorInDirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [VendorInDirect] ([AltVendorCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseInvoice_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseQuote] (
    [QuoteId] int NOT NULL IDENTITY,
    [PurchOrSub] bit NOT NULL,
    [QuoteNo] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [QuoteDate] datetime2 NOT NULL,
    [QuoteDateNow] datetime2 NOT NULL,
    [VendorCode] int NOT NULL,
    [KindOfAttention] nvarchar(max) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(max) NULL,
    [CurrId] int NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [TermsId] int NULL,
    [QuoteShortClose] bit NOT NULL,
    [QuotationTally] bit NOT NULL,
    [IsCancel] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [CancelReason] nvarchar(max) NULL,
    [CancelledBy] nvarchar(max) NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_PurchaseQuote] PRIMARY KEY ([QuoteId]),
    CONSTRAINT [FK_PurchaseQuote_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseQuote_TermsAndConditions_TermsId] FOREIGN KEY ([TermsId]) REFERENCES [TermsAndConditions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseQuote_VendorInDirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [VendorInDirect] ([AltVendorCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseQuote_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE CASCADE
);

CREATE TABLE [PurchPo] (
    [PoId] int NOT NULL IDENTITY,
    [PurchORSubCon] bit NOT NULL,
    [VendorCode] int NOT NULL,
    [KindOfAttention] nvarchar(max) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [CurrId] int NULL,
    [TodayVal] decimal(18,4) NOT NULL,
    [Prefix] nvarchar(10) NULL,
    [PONo] nvarchar(50) NOT NULL,
    [RevisionNo] int NULL,
    [IsRevision] bit NOT NULL,
    [RefRevisonPoid] int NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [PODate] datetime2 NOT NULL,
    [PODateNow] datetime2 NOT NULL,
    [NoOfItems] int NOT NULL,
    [PayTerms] nvarchar(500) NULL,
    [DeliveryTerms] nvarchar(500) NULL,
    [MainRemark] nvarchar(500) NULL,
    [TermsId] int NULL,
    [isRejTrackReq] bit NOT NULL,
    [IsOpenPO] bit NOT NULL,
    [PoTally] bit NOT NULL,
    [PoCancl] bit NOT NULL,
    [CancelReason] nvarchar(max) NULL,
    [CancelDate] datetime2 NULL,
    [CancelBy] nvarchar(max) NULL,
    [RejAndRet] bit NOT NULL,
    [PoShortClose] bit NOT NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NOT NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [AdvacewithOutTax] bit NOT NULL,
    [AdvanceAmtOrPer] bit NOT NULL,
    [AdvancePercent] decimal(18,2) NOT NULL,
    [AdvanceAmount] decimal(18,2) NOT NULL,
    [AdvanceAmountBal] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    [IsLevel1] bit NOT NULL,
    [IsLevel2] bit NOT NULL,
    [IsLevel3] bit NOT NULL,
    [IsLevel4] bit NOT NULL,
    [Level1Sign] nvarchar(max) NULL,
    [Level2Sign] nvarchar(max) NULL,
    [Level3Sign] nvarchar(max) NULL,
    [Level4Sign] nvarchar(max) NULL,
    [Authorized] bit NOT NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [ApprovalDate] datetime2 NULL,
    [IsRejected] bit NOT NULL,
    [RejectReason] nvarchar(max) NULL,
    CONSTRAINT [PK_PurchPo] PRIMARY KEY ([PoId]),
    CONSTRAINT [FK_PurchPo_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchPo_TermsAndConditions_TermsId] FOREIGN KEY ([TermsId]) REFERENCES [TermsAndConditions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchPo_VendorInDirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [VendorInDirect] ([AltVendorCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchPo_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE CASCADE
);

CREATE TABLE [SubConDcOut] (
    [DcId] int NOT NULL IDENTITY,
    [Prefix] nvarchar(20) NULL,
    [DcNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(25) NULL,
    [DcDate] datetime2 NOT NULL,
    [DcDateNow] datetime2 NOT NULL,
    [StoreIssId] int NOT NULL,
    [NoOfItems] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [MainRemark] nvarchar(300) NULL,
    [DcTally] bit NOT NULL,
    [VendorCode] int NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [VehicleNo] nvarchar(13) NULL,
    [ModeOfTransportId] int NULL,
    [TransFrom] nvarchar(25) NULL,
    [TransTo] nvarchar(25) NULL,
    [SubSupplyType] int NULL,
    [SubSupplyDesc] nvarchar(200) NULL,
    [EwayTransId] nvarchar(20) NULL,
    [EwayTransName] nvarchar(100) NULL,
    [EwayTransDocNo] nvarchar(15) NULL,
    [EwayBillDate] datetime2 NULL,
    [EwayBillNumber] nvarchar(150) NULL,
    [DcVal] float NULL,
    [MainRemarks] nvarchar(250) NULL,
    [DcSign] bit NOT NULL,
    [Cancel] bit NOT NULL,
    [CancelReason] nvarchar(250) NULL,
    [IsVendor] bit NOT NULL,
    [DiffItemsOutIn] bit NOT NULL,
    [IsManualMaterialOut] bit NOT NULL,
    [IsWithoutPoDc] bit NOT NULL,
    [IsPurchaseRework] bit NOT NULL,
    [ContactPerson] nvarchar(50) NULL,
    [ContactNumber] nvarchar(13) NULL,
    [CreatedBy] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_SubConDcOut] PRIMARY KEY ([DcId]),
    CONSTRAINT [FK_SubConDcOut_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SubConDcOut_VendorInDirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [VendorInDirect] ([AltVendorCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConDcOut_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [SubConInv] (
    [InvId] int NOT NULL IDENTITY,
    [InvNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [InvDate] datetime2 NOT NULL,
    [InvDateNow] datetime2 NOT NULL,
    [VendorCode] int NULL,
    [KindOfAttention] nvarchar(50) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NOT NULL,
    [MainRemark] nvarchar(500) NULL,
    [CurrId] int NOT NULL,
    [InvTally] bit NOT NULL,
    [IsAcptRejRewQtyRequired] bit NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [InvCancel] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [EWayNo] nvarchar(max) NULL,
    [EWayDate] datetime2 NULL,
    [TotalGrossAmount] decimal(18,4) NOT NULL,
    [IsItemWiseDiscAmtOrPerReq] bit NOT NULL,
    [DiscAmtOrPer] bit NULL,
    [DiscountPercent] decimal(18,4) NOT NULL,
    [DiscountAmount] decimal(18,4) NOT NULL,
    [TotalBasicAmount] decimal(18,4) NOT NULL,
    [FreightCharges] decimal(18,4) NOT NULL,
    [PackingAmtOrPer] bit NOT NULL,
    [PackingPercent] decimal(18,4) NOT NULL,
    [PackingCharges] decimal(18,4) NOT NULL,
    [InsuranceAmtOrPer] bit NOT NULL,
    [InsurancePercent] decimal(18,4) NOT NULL,
    [InsuranceCharges] decimal(18,4) NOT NULL,
    [CGstRate] decimal(18,3) NOT NULL,
    [SGstRate] decimal(18,3) NOT NULL,
    [IGstRate] decimal(18,3) NOT NULL,
    [TotalCGSTAmount] decimal(18,4) NOT NULL,
    [TotalSGSTAmount] decimal(18,4) NOT NULL,
    [TotalIGSTAmount] decimal(18,4) NOT NULL,
    [OtherCharges] decimal(18,4) NOT NULL,
    [TCSAmtOrPer] bit NOT NULL,
    [TCSPercent] decimal(18,4) NOT NULL,
    [TCSAmount] decimal(18,4) NOT NULL,
    [TotalTaxable] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,4) NOT NULL,
    [Balance] decimal(18,4) NOT NULL,
    [TDSAmount] decimal(18,4) NOT NULL,
    [TermsId] int NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    [CancelReason] nvarchar(200) NULL,
    CONSTRAINT [PK_SubConInv] PRIMARY KEY ([InvId]),
    CONSTRAINT [FK_SubConInv_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SubConInv_VendorInDirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [VendorInDirect] ([AltVendorCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConInv_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [ProcessFlowChart] (
    [SubId] int NOT NULL IDENTITY,
    [Id] int NOT NULL,
    [CompItemId] int NOT NULL,
    [RMId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ProcId] int NOT NULL,
    [RmWt] decimal(18,2) NOT NULL,
    [CompWt] decimal(18,2) NOT NULL,
    [ScrapWt] decimal(18,2) NOT NULL,
    [ScrapEndBit] int NULL,
    [MachId] int NULL,
    [VendorCode] int NULL,
    [Remarks] nvarchar(max) NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [Program] nvarchar(max) NULL,
    [CycleTime] time NOT NULL,
    [SettingTime] time NOT NULL,
    [SubProcess] int NOT NULL,
    [UseSameSubProcess] bit NOT NULL,
    [GroupKey] nvarchar(max) NULL,
    [BOM] bit NOT NULL,
    [Inspection] bit NOT NULL,
    [ProcessSkip] bit NOT NULL,
    CONSTRAINT [PK_ProcessFlowChart] PRIMARY KEY ([SubId]),
    CONSTRAINT [FK_ProcessFlowChart_CompMaster_Id] FOREIGN KEY ([Id]) REFERENCES [CompMaster] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProcessFlowChart_Item_CompItemId] FOREIGN KEY ([CompItemId]) REFERENCES [Item] ([ItemId]),
    CONSTRAINT [FK_ProcessFlowChart_Item_RMId] FOREIGN KEY ([RMId]) REFERENCES [Item] ([ItemId]),
    CONSTRAINT [FK_ProcessFlowChart_Machine_MachId] FOREIGN KEY ([MachId]) REFERENCES [Machine] ([MachineId]),
    CONSTRAINT [FK_ProcessFlowChart_Process_ProcId] FOREIGN KEY ([ProcId]) REFERENCES [Process] ([ProcessId]),
    CONSTRAINT [FK_ProcessFlowChart_RawMaterial_ScrapEndBit] FOREIGN KEY ([ScrapEndBit]) REFERENCES [RawMaterial] ([RMId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProcessFlowChart_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode])
);

CREATE TABLE [CalibrationHistory] (
    [CalibrateId] int NOT NULL IDENTITY,
    [InstrumentId] int NOT NULL,
    [PrevDate] datetime2 NULL,
    [CalibrateNo] nvarchar(250) NOT NULL,
    [CalibrateStatus] nvarchar(250) NULL,
    [CalibrateCancl] bit NOT NULL,
    [CancelDate] datetime2 NULL,
    [CancelReason] nvarchar(max) NULL,
    [Authorised] nvarchar(250) NULL,
    [CalibrateDetails] nvarchar(250) NULL,
    [ExpectedCalibrate] datetime2 NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_CalibrationHistory] PRIMARY KEY ([CalibrateId]),
    CONSTRAINT [FK_CalibrationHistory_InstrumentDetails_InstrumentId] FOREIGN KEY ([InstrumentId]) REFERENCES [InstrumentDetails] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [StockIssueTrack] (
    [IssueTrackId] int NOT NULL IDENTITY,
    [IssueId] int NOT NULL,
    [AddId] int NOT NULL,
    [UsedQty] decimal(18,3) NOT NULL,
    [StockIssueIssueId] int NULL,
    CONSTRAINT [PK_StockIssueTrack] PRIMARY KEY ([IssueTrackId]),
    CONSTRAINT [FK_StockIssueTrack_StockAdd_AddId] FOREIGN KEY ([AddId]) REFERENCES [StockAdd] ([AddId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueTrack_StockIssue_IssueId] FOREIGN KEY ([IssueId]) REFERENCES [StockIssue] ([IssueId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueTrack_StockIssue_StockIssueIssueId] FOREIGN KEY ([StockIssueIssueId]) REFERENCES [StockIssue] ([IssueId]) ON DELETE NO ACTION
);

CREATE TABLE [ToolCribReturnSubs] (
    [TCReturnSubId] int NOT NULL IDENTITY,
    [TCReturnId] int NOT NULL,
    [SlNo] int NOT NULL,
    [RefTCIssueSubId] int NULL,
    [ItemId] int NOT NULL,
    [AccpQty] decimal(18,3) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RejRemark] nvarchar(100) NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [RewRemark] nvarchar(100) NULL,
    [Remark] nvarchar(100) NULL,
    CONSTRAINT [PK_ToolCribReturnSubs] PRIMARY KEY ([TCReturnSubId]),
    CONSTRAINT [FK_ToolCribReturnSubs_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ToolCribReturnSubs_ToolCribIssueSub_RefTCIssueSubId] FOREIGN KEY ([RefTCIssueSubId]) REFERENCES [ToolCribIssueSub] ([TCIssueSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ToolCribReturnSubs_ToolCribReturns_TCReturnId] FOREIGN KEY ([TCReturnId]) REFERENCES [ToolCribReturns] ([TCReturnId]) ON DELETE CASCADE
);

CREATE TABLE [SCNGenSub] (
    [SCNGenSubId] int NOT NULL IDENTITY,
    [IsFromBOM] bit NOT NULL,
    [RefBomId] int NULL,
    [SCNGenId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [UtlQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [Remark] nvarchar(500) NULL,
    [BatchNo] nvarchar(50) NULL,
    [Make] nvarchar(50) NULL,
    [RackNo] nvarchar(50) NULL,
    [CostId] int NULL,
    CONSTRAINT [PK_SCNGenSub] PRIMARY KEY ([SCNGenSubId]),
    CONSTRAINT [FK_SCNGenSub_AssmblyDef_RefBomId] FOREIGN KEY ([RefBomId]) REFERENCES [AssmblyDef] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SCNGenSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SCNGenSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SCNGenSub_SCNGen_SCNGenId] FOREIGN KEY ([SCNGenId]) REFERENCES [SCNGen] ([SCNGenId]) ON DELETE CASCADE
);

CREATE TABLE [MaterialIssNoteSub] (
    [MINSubId] int NOT NULL IDENTITY,
    [MINId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [UtlQty] decimal(18,3) NOT NULL,
    [IssueQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [Remark] nvarchar(500) NULL,
    [BatchNo] nvarchar(50) NULL,
    [Make] nvarchar(50) NULL,
    [RackNo] nvarchar(50) NULL,
    [CostId] int NULL,
    CONSTRAINT [PK_MaterialIssNoteSub] PRIMARY KEY ([MINSubId]),
    CONSTRAINT [FK_MaterialIssNoteSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialIssNoteSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MaterialIssNoteSub_MaterialIssNote_MINId] FOREIGN KEY ([MINId]) REFERENCES [MaterialIssNote] ([MINId]) ON DELETE CASCADE
);

CREATE TABLE [StoreInterTransSub] (
    [ISTSubId] int NOT NULL IDENTITY,
    [ISTId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [BatchNo] nvarchar(max) NULL,
    [Remark] nvarchar(500) NULL,
    CONSTRAINT [PK_StoreInterTransSub] PRIMARY KEY ([ISTSubId]),
    CONSTRAINT [FK_StoreInterTransSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_StoreInterTransSub_StoreInterTrans_ISTId] FOREIGN KEY ([ISTId]) REFERENCES [StoreInterTrans] ([ISTId]) ON DELETE CASCADE
);

CREATE TABLE [ContractReview] (
    [Id] int NOT NULL IDENTITY,
    [Prefix] nvarchar(10) NULL,
    [ContractNo] nvarchar(25) NOT NULL,
    [Suffix] nvarchar(12) NOT NULL,
    [ContractDate] datetime2 NOT NULL,
    [ContractDateNow] datetime2 NOT NULL,
    [PoId] int NOT NULL,
    [RevisedBy] nvarchar(100) NOT NULL,
    [ApprovedBy] nvarchar(100) NOT NULL,
    [ReviewResult] bit NULL,
    [ReviewJson] nvarchar(max) NOT NULL,
    [OANo] nvarchar(30) NULL,
    [OADate] datetime2 NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ContractReview] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ContractReview_MfgPo_PoId] FOREIGN KEY ([PoId]) REFERENCES [MfgPo] ([PoId]) ON DELETE CASCADE
);

CREATE TABLE [RouteCard] (
    [RCId] int NOT NULL IDENTITY,
    [MfgOrLab] bit NOT NULL,
    [IsManual] bit NOT NULL,
    [RCNo] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [RCDate] datetime2 NOT NULL,
    [RCDateNow] datetime2 NULL,
    [RcQty] decimal(18,2) NOT NULL,
    [RcType] tinyint NOT NULL,
    [RcStatus] tinyint NOT NULL,
    [CustId] int NULL,
    [RefPoId] int NULL,
    [SelectedItemType] nvarchar(max) NULL,
    [CompItemId] int NOT NULL,
    [AssyId] int NULL,
    [SubAssyId] int NULL,
    [SubAssyId2] int NULL,
    [SubAssyId3] int NULL,
    [RMId] int NULL,
    [RMReqQty] decimal(18,3) NOT NULL,
    [RMWeight] decimal(18,3) NOT NULL,
    [RMBatchNo] nvarchar(max) NULL,
    [MainRemarks] nvarchar(max) NULL,
    [IssueStoreId] int NULL,
    [AddStoreId] int NULL,
    [BarCodeImage] varbinary(max) NULL,
    [QrCodeImage] varbinary(max) NULL,
    [CostId] int NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_RouteCard] PRIMARY KEY ([RCId]),
    CONSTRAINT [FK_RouteCard_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Item_CompItemId] FOREIGN KEY ([CompItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_RouteCard_Item_RMId] FOREIGN KEY ([RMId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Item_SubAssyId] FOREIGN KEY ([SubAssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Item_SubAssyId2] FOREIGN KEY ([SubAssyId2]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Item_SubAssyId3] FOREIGN KEY ([SubAssyId3]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_MfgPo_RefPoId] FOREIGN KEY ([RefPoId]) REFERENCES [MfgPo] ([PoId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCard_Stores_IssueStoreId] FOREIGN KEY ([IssueStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [EnquiryFeasibilitySub] (
    [FesSubId] int NOT NULL IDENTITY,
    [FesId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [TypeOfProject] nvarchar(max) NULL,
    [BaseMaterial] nvarchar(max) NULL,
    [ToolRequired] nvarchar(max) NULL,
    [SpclReqOutsource] nvarchar(max) NULL,
    [TechCapaBilities] nvarchar(max) NULL,
    [DelvryTrms] nvarchar(max) NULL,
    [ManHrReq] decimal(18,2) NOT NULL,
    [RiskIfAny] nvarchar(max) NULL,
    [SpclReqCustomer] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    [CompbltyConfm] nvarchar(max) NULL,
    [StockAvail] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_EnquiryFeasibilitySub] PRIMARY KEY ([FesSubId]),
    CONSTRAINT [FK_EnquiryFeasibilitySub_EnquiryFeasibility_FesId] FOREIGN KEY ([FesId]) REFERENCES [EnquiryFeasibility] ([FesId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EnquiryFeasibilitySub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [MfgQuoteSub] (
    [QuoteSubId] int NOT NULL IDENTITY,
    [QuoteId] int NOT NULL,
    [SlNo] int NOT NULL,
    [RFQ] nvarchar(max) NULL,
    [RefEnqSubId] int NULL,
    [ItemId] int NOT NULL,
    [CostId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [Quotetally] bit NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    CONSTRAINT [PK_MfgQuoteSub] PRIMARY KEY ([QuoteSubId]),
    CONSTRAINT [FK_MfgQuoteSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgQuoteSub_EnquirySalesSub_RefEnqSubId] FOREIGN KEY ([RefEnqSubId]) REFERENCES [EnquirySalesSub] ([EnquirySubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgQuoteSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgQuoteSub_MfgQuote_QuoteId] FOREIGN KEY ([QuoteId]) REFERENCES [MfgQuote] ([QuoteId]) ON DELETE CASCADE
);

CREATE TABLE [ContractReviewSub] (
    [SubId] int NOT NULL IDENTITY,
    [Id] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Issue] nvarchar(50) NULL,
    [Qty] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [Remarks] nvarchar(200) NULL,
    [FurtherRevision] nvarchar(100) NULL,
    [DeliveryTerms] nvarchar(100) NULL,
    [LeadTime] nvarchar(100) NULL,
    [ModeOfTransport] nvarchar(100) NULL,
    [Type] nvarchar(50) NOT NULL,
    [CustomerSplReq] nvarchar(100) NULL,
    [RiskOrderAccept] nvarchar(100) NULL,
    CONSTRAINT [PK_ContractReviewSub] PRIMARY KEY ([SubId]),
    CONSTRAINT [FK_ContractReviewSub_ContractReview_Id] FOREIGN KEY ([Id]) REFERENCES [ContractReview] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ContractReviewSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [RouteCardSub] (
    [RCSubId] int NOT NULL IDENTITY,
    [RCId] int NOT NULL,
    [SlNo] int NOT NULL,
    [UseSameSeq] bit NOT NULL,
    [GroupKey] nvarchar(max) NULL,
    [SeqNo] int NULL,
    [ProcessId] int NOT NULL,
    [ItemIdIn] int NULL,
    [ItemIdOut] int NULL,
    [TotalQty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [IssuedQty] decimal(18,3) NOT NULL,
    [WipQty] decimal(18,3) NOT NULL,
    [AccQty] decimal(18,3) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [NextProcessQty] decimal(18,3) NOT NULL,
    [MachineId] int NULL,
    [VendorId] int NULL,
    [ProcessCost] decimal(18,2) NOT NULL,
    [CycleTime] time NULL,
    [SettingTime] time NULL,
    [IsBOM] bit NOT NULL,
    [IsInspection] bit NOT NULL,
    [IsProcessSkip] bit NOT NULL,
    [ProcessSkipReason] nvarchar(250) NULL,
    [IsFinalProcess] bit NOT NULL,
    [ProcessStatus] tinyint NOT NULL,
    CONSTRAINT [PK_RouteCardSub] PRIMARY KEY ([RCSubId]),
    CONSTRAINT [FK_RouteCardSub_Item_ItemIdIn] FOREIGN KEY ([ItemIdIn]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCardSub_Item_ItemIdOut] FOREIGN KEY ([ItemIdOut]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCardSub_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCardSub_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE CASCADE,
    CONSTRAINT [FK_RouteCardSub_RouteCard_RCId] FOREIGN KEY ([RCId]) REFERENCES [RouteCard] ([RCId]) ON DELETE CASCADE,
    CONSTRAINT [FK_RouteCardSub_Vendor_VendorId] FOREIGN KEY ([VendorId]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [MfgPoSub] (
    [PoSubId] int NOT NULL IDENTITY,
    [PoId] int NOT NULL,
    [SlNo] int NOT NULL,
    [LineNo] int NULL,
    [ItemId] int NOT NULL,
    [RefQuoteSubId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [DueDate] datetime2 NOT NULL,
    [WoNO] nvarchar(max) NULL,
    [IndentBalQty] decimal(18,3) NOT NULL,
    [WOBalQty] decimal(18,3) NOT NULL,
    [PerformaBalQty] decimal(18,3) NOT NULL,
    [RouteCardBalQty] decimal(18,3) NOT NULL,
    [ProdCompBalQty] decimal(18,3) NOT NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [IsAnnexure] bit NOT NULL,
    [CostId] int NULL,
    [Remark] nvarchar(500) NULL,
    CONSTRAINT [PK_MfgPoSub] PRIMARY KEY ([PoSubId]),
    CONSTRAINT [FK_MfgPoSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgPoSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgPoSub_MfgPo_PoId] FOREIGN KEY ([PoId]) REFERENCES [MfgPo] ([PoId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgPoSub_MfgQuoteSub_RefQuoteSubId] FOREIGN KEY ([RefQuoteSubId]) REFERENCES [MfgQuoteSub] ([QuoteSubId]) ON DELETE NO ACTION
);

CREATE TABLE [AssemblyPoComponentTracker] (
    [Id] int NOT NULL IDENTITY,
    [PoId] int NULL,
    [PoSubId] int NULL,
    [AssyId] int NULL,
    [ComponentId] int NULL,
    [MaxAllowedQty] decimal(18,2) NOT NULL,
    [IssuedQty] decimal(18,2) NOT NULL,
    [RemainingQty] decimal(18,2) NOT NULL,
    [IsCompleted] bit NOT NULL,
    [LastUpdated] datetime2 NOT NULL,
    [MfgPoPoId] int NULL,
    CONSTRAINT [PK_AssemblyPoComponentTracker] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AssemblyPoComponentTracker_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssemblyPoComponentTracker_Item_ComponentId] FOREIGN KEY ([ComponentId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssemblyPoComponentTracker_MfgPoSub_PoSubId] FOREIGN KEY ([PoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE CASCADE,
    CONSTRAINT [FK_AssemblyPoComponentTracker_MfgPo_MfgPoPoId] FOREIGN KEY ([MfgPoPoId]) REFERENCES [MfgPo] ([PoId]) ON DELETE NO ACTION
);

CREATE TABLE [JobOrder] (
    [JobId] int NOT NULL IDENTITY,
    [MfgORLab] bit NOT NULL,
    [IsManual] bit NOT NULL,
    [JobNo] nvarchar(10) NOT NULL,
    [Suffix] nvarchar(10) NOT NULL,
    [JobDate] datetime2 NOT NULL,
    [CustId] int NULL,
    [RefPoId] int NULL,
    [RefPoSubId] int NULL,
    [POQty] decimal(18,3) NOT NULL,
    [JobOrderQty] decimal(18,3) NOT NULL,
    [JobBalQty] decimal(18,3) NOT NULL,
    [JobTally] bit NOT NULL,
    [Remark] nvarchar(300) NULL,
    [AssyId] int NULL,
    [UtilQty] decimal(18,3) NOT NULL,
    [Cancel] bit NOT NULL,
    [CancelReason] nvarchar(300) NULL,
    [ParentJobId] int NULL,
    [CreatedBy] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_JobOrder] PRIMARY KEY ([JobId]),
    CONSTRAINT [FK_JobOrder_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_JobOrder_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_JobOrder_JobOrder_ParentJobId] FOREIGN KEY ([ParentJobId]) REFERENCES [JobOrder] ([JobId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_JobOrder_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_JobOrder_MfgPo_RefPoId] FOREIGN KEY ([RefPoId]) REFERENCES [MfgPo] ([PoId]) ON DELETE NO ACTION
);

CREATE TABLE [LabourGRNSub] (
    [GRNSubId] int NOT NULL IDENTITY,
    [GRNId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [DCQty] decimal(18,3) NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,2) NULL,
    [WONo] nvarchar(30) NULL,
    [RowRemarks] nvarchar(150) NULL,
    [CostId] int NULL,
    [HeatNo] nvarchar(30) NULL,
    [BatchNo] nvarchar(30) NULL,
    [ItemCancel] bit NOT NULL,
    [CancelItemReason] nvarchar(max) NULL,
    [RefPoSubId] int NULL,
    [TransType] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_LabourGRNSub] PRIMARY KEY ([GRNSubId]),
    CONSTRAINT [FK_LabourGRNSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourGRNSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourGRNSub_LabourGRN_GRNId] FOREIGN KEY ([GRNId]) REFERENCES [LabourGRN] ([GRNId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourGRNSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION
);

CREATE TABLE [MaterialReqSub] (
    [MreqSubId] int NOT NULL IDENTITY,
    [MreqId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NULL,
    [CustId] int NULL,
    [PurchQty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [DueDate] datetime2 NOT NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(250) NULL,
    [VendorCode] int NULL,
    [CostId] int NULL,
    [RefPoSubId] int NULL,
    [RefPoId] int NULL,
    [TotalGross] decimal(18,4) NOT NULL,
    [Remark] nvarchar(500) NULL,
    [RefBomId] int NULL,
    [MainAssyId] int NULL,
    [MfgPoIndentQty] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_MaterialReqSub] PRIMARY KEY ([MreqSubId]),
    CONSTRAINT [FK_MaterialReqSub_AssmblyDef_RefBomId] FOREIGN KEY ([RefBomId]) REFERENCES [AssmblyDef] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialReqSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialReqSub_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialReqSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialReqSub_MaterialReq_MreqId] FOREIGN KEY ([MreqId]) REFERENCES [MaterialReq] ([MreqId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MaterialReqSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialReqSub_MfgPo_RefPoId] FOREIGN KEY ([RefPoId]) REFERENCES [MfgPo] ([PoId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MaterialReqSub_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [PerformaInvSub] (
    [InvSubId] int NOT NULL IDENTITY,
    [InvId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [RefPoSubId] int NULL,
    [RefPoNo] nvarchar(max) NULL,
    [RefPoDate] datetime2 NULL,
    [Qty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [DueDate] datetime2 NOT NULL,
    [CostId] int NULL,
    [Remark] nvarchar(500) NULL,
    CONSTRAINT [PK_PerformaInvSub] PRIMARY KEY ([InvSubId]),
    CONSTRAINT [FK_PerformaInvSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PerformaInvSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PerformaInvSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PerformaInvSub_PerformaInv_InvId] FOREIGN KEY ([InvId]) REFERENCES [PerformaInv] ([InvId]) ON DELETE CASCADE
);

CREATE TABLE [ProductionIssueCompSub] (
    [IssueSubId] int NOT NULL IDENTITY,
    [SlNo] int NOT NULL,
    [IssueId] int NOT NULL,
    [TransType] nvarchar(max) NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [ProcessCost] decimal(18,4) NOT NULL,
    [RcSubId] int NULL,
    [ProcessId] int NULL,
    [MachineId] int NULL,
    [RefPoSubId] int NULL,
    [CostId] int NULL,
    [Remark] nvarchar(300) NULL,
    [BatchNo] nvarchar(100) NULL,
    [HeatNo] nvarchar(max) NULL,
    CONSTRAINT [PK_ProductionIssueCompSub] PRIMARY KEY ([IssueSubId]),
    CONSTRAINT [FK_ProductionIssueCompSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueCompSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionIssueCompSub_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueCompSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueCompSub_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueCompSub_ProductionIssueComp_IssueId] FOREIGN KEY ([IssueId]) REFERENCES [ProductionIssueComp] ([IssueId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionIssueCompSub_RouteCardSub_RcSubId] FOREIGN KEY ([RcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION
);

CREATE TABLE [JobOrderSub] (
    [JobSubId] int NOT NULL IDENTITY,
    [JobId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [UtilQty] decimal(18,3) NOT NULL,
    [ReqQty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(300) NULL,
    [CostId] int NULL,
    CONSTRAINT [PK_JobOrderSub] PRIMARY KEY ([JobSubId]),
    CONSTRAINT [FK_JobOrderSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_JobOrderSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_JobOrderSub_JobOrder_JobId] FOREIGN KEY ([JobId]) REFERENCES [JobOrder] ([JobId]) ON DELETE CASCADE
);

CREATE TABLE [LabourSCNSub] (
    [SCNSubId] int NOT NULL IDENTITY,
    [SCNId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [AcceptQty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,2) NOT NULL,
    [RejectQty] decimal(18,3) NOT NULL,
    [ReworkQty] decimal(18,3) NOT NULL,
    [SCNBalQty] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [RefGRNSubId] int NULL,
    [CostId] int NULL,
    [ItemCancel] bit NOT NULL,
    [Remark] nvarchar(500) NULL,
    [InspectionNo] nvarchar(50) NULL,
    [NCRNo] nvarchar(50) NULL,
    [CancelItemReason] nvarchar(250) NULL,
    [QtyConvert] decimal(18,3) NULL,
    [HeatNo] nvarchar(30) NULL,
    [BatchNo] nvarchar(30) NULL,
    CONSTRAINT [PK_LabourSCNSub] PRIMARY KEY ([SCNSubId]),
    CONSTRAINT [FK_LabourSCNSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourSCNSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourSCNSub_LabourGRNSub_RefGRNSubId] FOREIGN KEY ([RefGRNSubId]) REFERENCES [LabourGRNSub] ([GRNSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourSCNSub_LabourSCN_SCNId] FOREIGN KEY ([SCNId]) REFERENCES [LabourSCN] ([SCNId]) ON DELETE CASCADE
);

CREATE TABLE [EnquiryPurchasesub] (
    [EnquirySubId] int NOT NULL IDENTITY,
    [SlNo] int NOT NULL,
    [EnquiryId] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [Remark] nvarchar(250) NULL,
    [CostCenterId] int NULL,
    [RefMReqSubId] int NULL,
    [DueDate] datetime2 NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(500) NULL,
    CONSTRAINT [PK_EnquiryPurchasesub] PRIMARY KEY ([EnquirySubId]),
    CONSTRAINT [FK_EnquiryPurchasesub_CostCenter_CostCenterId] FOREIGN KEY ([CostCenterId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_EnquiryPurchasesub_EnquiryPurchase_EnquiryId] FOREIGN KEY ([EnquiryId]) REFERENCES [EnquiryPurchase] ([EnquiryId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EnquiryPurchasesub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EnquiryPurchasesub_MaterialReqSub_RefMReqSubId] FOREIGN KEY ([RefMReqSubId]) REFERENCES [MaterialReqSub] ([MreqSubId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionIssueAssySub] (
    [IssueSubId] int NOT NULL IDENTITY,
    [IssueId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [IssueQty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [Remark] nvarchar(300) NULL,
    [BatchNo] nvarchar(100) NULL,
    [RefJobOrderSubId] int NOT NULL,
    [RefJobId] int NOT NULL,
    [AssyId] int NULL,
    [CostId] int NULL,
    CONSTRAINT [PK_ProductionIssueAssySub] PRIMARY KEY ([IssueSubId]),
    CONSTRAINT [FK_ProductionIssueAssySub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueAssySub_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueAssySub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueAssySub_JobOrderSub_RefJobOrderSubId] FOREIGN KEY ([RefJobOrderSubId]) REFERENCES [JobOrderSub] ([JobSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueAssySub_JobOrder_RefJobId] FOREIGN KEY ([RefJobId]) REFERENCES [JobOrder] ([JobId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionIssueAssySub_ProductionIssueAssy_IssueId] FOREIGN KEY ([IssueId]) REFERENCES [ProductionIssueAssy] ([IssueId]) ON DELETE CASCADE
);

CREATE TABLE [LabourDcOutgoingSub] (
    [DcSubId] int NOT NULL IDENTITY,
    [DcId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,2) NOT NULL,
    [BalQty] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [RejectQty] decimal(18,2) NULL,
    [ReworkQty] decimal(18,2) NULL,
    [RejectRowRem] nvarchar(250) NULL,
    [AltQty] decimal(18,2) NULL,
    [DcRowRem] nvarchar(250) NULL,
    [CostId] int NULL,
    [ItemCancel] bit NOT NULL,
    [CancelItemReason] nvarchar(max) NULL,
    [RefSCNSubId] int NULL,
    [RefGRNSubId] int NULL,
    [RefPoSubId] int NULL,
    [RcSubIds] nvarchar(200) NULL,
    [BatchNo] nvarchar(30) NULL,
    [WONo] nvarchar(30) NULL,
    [HeatNo] nvarchar(30) NULL,
    [RCNos] nvarchar(50) NULL,
    [TransType] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_LabourDcOutgoingSub] PRIMARY KEY ([DcSubId]),
    CONSTRAINT [FK_LabourDcOutgoingSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcOutgoingSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourDcOutgoingSub_LabourDcOutgoing_DcId] FOREIGN KEY ([DcId]) REFERENCES [LabourDcOutgoing] ([DcId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourDcOutgoingSub_LabourGRNSub_RefGRNSubId] FOREIGN KEY ([RefGRNSubId]) REFERENCES [LabourGRNSub] ([GRNSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcOutgoingSub_LabourSCNSub_RefSCNSubId] FOREIGN KEY ([RefSCNSubId]) REFERENCES [LabourSCNSub] ([SCNSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcOutgoingSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION
);

CREATE TABLE [EnquiryPurchaseVendorAssign] (
    [EnqPurchVendorId] int NOT NULL IDENTITY,
    [EnquiryId] int NULL,
    [VendorCode] int NULL,
    [EnquirySubId] int NULL,
    [Qty] decimal(18,2) NOT NULL,
    [BalQty] decimal(18,2) NOT NULL,
    [Rate] decimal(18,2) NULL,
    [Remarks] nvarchar(max) NULL,
    [ItemStatus] tinyint NOT NULL,
    CONSTRAINT [PK_EnquiryPurchaseVendorAssign] PRIMARY KEY ([EnqPurchVendorId]),
    CONSTRAINT [FK_EnquiryPurchaseVendorAssign_EnquiryPurchase_EnquiryId] FOREIGN KEY ([EnquiryId]) REFERENCES [EnquiryPurchase] ([EnquiryId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_EnquiryPurchaseVendorAssign_EnquiryPurchasesub_EnquirySubId] FOREIGN KEY ([EnquirySubId]) REFERENCES [EnquiryPurchasesub] ([EnquirySubId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EnquiryPurchaseVendorAssign_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE NO ACTION
);

CREATE TABLE [LabInvSub] (
    [LabInvSubId] int NOT NULL IDENTITY,
    [LabInvId] int NOT NULL,
    [SlNo] int NOT NULL,
    [RFQ] nvarchar(max) NULL,
    [RefDcSubId] int NULL,
    [LabourDcOutgoingSubDcSubId] int NULL,
    [RefDcNo] nvarchar(max) NULL,
    [RefDcDate] datetime2 NULL,
    [ItemId] int NOT NULL,
    [CostId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [ItemCancel] bit NOT NULL,
    [CancelItemReason] nvarchar(max) NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [Remarks] nvarchar(max) NULL,
    CONSTRAINT [PK_LabInvSub] PRIMARY KEY ([LabInvSubId]),
    CONSTRAINT [FK_LabInvSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabInvSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabInvSub_LabInv_LabInvId] FOREIGN KEY ([LabInvId]) REFERENCES [LabInv] ([LabInvId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabInvSub_LabourDcOutgoingSub_LabourDcOutgoingSubDcSubId] FOREIGN KEY ([LabourDcOutgoingSubDcSubId]) REFERENCES [LabourDcOutgoingSub] ([DcSubId]) ON DELETE NO ACTION
);

CREATE TABLE [LabourDcReturnCompTrack] (
    [TrackId] int NOT NULL IDENTITY,
    [RefDcSubId] int NULL,
    [RefSCNSubId] int NULL,
    [RefGRNSubId] int NOT NULL,
    [RefPoSubId] int NULL,
    [ItemIdIn] int NULL,
    [QtyIn] decimal(18,2) NULL,
    [ItemIdOut] int NULL,
    [QtyOut] decimal(18,2) NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LabourDcOutgoingDcId] int NULL,
    CONSTRAINT [PK_LabourDcReturnCompTrack] PRIMARY KEY ([TrackId]),
    CONSTRAINT [FK_LabourDcReturnCompTrack_Item_ItemIdIn] FOREIGN KEY ([ItemIdIn]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcReturnCompTrack_Item_ItemIdOut] FOREIGN KEY ([ItemIdOut]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcReturnCompTrack_LabourDcOutgoingSub_RefDcSubId] FOREIGN KEY ([RefDcSubId]) REFERENCES [LabourDcOutgoingSub] ([DcSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcReturnCompTrack_LabourDcOutgoing_LabourDcOutgoingDcId] FOREIGN KEY ([LabourDcOutgoingDcId]) REFERENCES [LabourDcOutgoing] ([DcId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcReturnCompTrack_LabourGRNSub_RefGRNSubId] FOREIGN KEY ([RefGRNSubId]) REFERENCES [LabourGRNSub] ([GRNSubId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LabourDcReturnCompTrack_LabourSCNSub_RefSCNSubId] FOREIGN KEY ([RefSCNSubId]) REFERENCES [LabourSCNSub] ([SCNSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LabourDcReturnCompTrack_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseQuoteSub] (
    [QuoteSubId] int NOT NULL IDENTITY,
    [QuoteId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [CostId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [RefEnqVendorAssignId] int NULL,
    [QuoteTally] bit NOT NULL,
    [ItemCancel] bit NOT NULL,
    [ItemShortClose] bit NOT NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [LineDiscountPercent] decimal(18,2) NULL,
    [LineDiscountAmount] decimal(18,2) NULL,
    [LineBasicAmount] decimal(18,2) NOT NULL,
    [LineCGSTRate] decimal(18,2) NULL,
    [LineSGSTRate] decimal(18,2) NULL,
    [LineIGSTRate] decimal(18,2) NULL,
    [Remarks] nvarchar(max) NULL,
    CONSTRAINT [PK_PurchaseQuoteSub] PRIMARY KEY ([QuoteSubId]),
    CONSTRAINT [FK_PurchaseQuoteSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseQuoteSub_EnquiryPurchaseVendorAssign_RefEnqVendorAssignId] FOREIGN KEY ([RefEnqVendorAssignId]) REFERENCES [EnquiryPurchaseVendorAssign] ([EnqPurchVendorId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseQuoteSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseQuoteSub_PurchaseQuote_QuoteId] FOREIGN KEY ([QuoteId]) REFERENCES [PurchaseQuote] ([QuoteId]) ON DELETE CASCADE
);

CREATE TABLE [PurchPoSub] (
    [PoSubId] int NOT NULL IDENTITY,
    [PoId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [RefQuoteSubId] int NULL,
    [RefMReqSubId] int NULL,
    [ProcessId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [DueDate] datetime2 NOT NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [CostId] int NULL,
    [Remark] nvarchar(500) NULL,
    CONSTRAINT [PK_PurchPoSub] PRIMARY KEY ([PoSubId]),
    CONSTRAINT [FK_PurchPoSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchPoSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchPoSub_MaterialReqSub_RefMReqSubId] FOREIGN KEY ([RefMReqSubId]) REFERENCES [MaterialReqSub] ([MreqSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchPoSub_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchPoSub_PurchPo_PoId] FOREIGN KEY ([PoId]) REFERENCES [PurchPo] ([PoId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchPoSub_PurchaseQuoteSub_RefQuoteSubId] FOREIGN KEY ([RefQuoteSubId]) REFERENCES [PurchaseQuoteSub] ([QuoteSubId]) ON DELETE NO ACTION
);

CREATE TABLE [SubConDcOutSub] (
    [DcSubId] int NOT NULL IDENTITY,
    [SlNo] int NOT NULL,
    [DcId] int NOT NULL,
    [TransType] nvarchar(10) NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [ProcessCost] decimal(18,4) NOT NULL,
    [RcSubId] int NULL,
    [ProcessId] int NULL,
    [MachineId] int NULL,
    [RefPoSubId] int NULL,
    [CostId] int NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(300) NULL,
    [Remark] nvarchar(300) NULL,
    [BatchNo] nvarchar(100) NULL,
    [HeatNo] nvarchar(50) NULL,
    CONSTRAINT [PK_SubConDcOutSub] PRIMARY KEY ([DcSubId]),
    CONSTRAINT [FK_SubConDcOutSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConDcOutSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SubConDcOutSub_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConDcOutSub_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConDcOutSub_PurchPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConDcOutSub_RouteCardSub_RcSubId] FOREIGN KEY ([RcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConDcOutSub_SubConDcOut_DcId] FOREIGN KEY ([DcId]) REFERENCES [SubConDcOut] ([DcId]) ON DELETE CASCADE
);

CREATE TABLE [SubConGRNSub] (
    [GRNSubId] int NOT NULL IDENTITY,
    [GRNId] int NOT NULL,
    [SlNo] int NOT NULL,
    [TransType] nvarchar(max) NOT NULL,
    [ItemId] int NULL,
    [Qty] decimal(18,3) NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,3) NOT NULL,
    [CategoryCode] int NULL,
    [RefDcSubId] int NULL,
    [RefPoSubId] int NULL,
    [RefRcSubId] int NULL,
    [ProcessId] int NULL,
    [MachineId] int NULL,
    [CostId] int NULL,
    [Remarks] nvarchar(250) NULL,
    CONSTRAINT [PK_SubConGRNSub] PRIMARY KEY ([GRNSubId]),
    CONSTRAINT [FK_SubConGRNSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNSub_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNSub_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNSub_PurchPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNSub_RouteCardSub_RefRcSubId] FOREIGN KEY ([RefRcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNSub_SubConDcOutSub_RefDcSubId] FOREIGN KEY ([RefDcSubId]) REFERENCES [SubConDcOutSub] ([DcSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNSub_SubConGRN_GRNId] FOREIGN KEY ([GRNId]) REFERENCES [SubConGRN] ([GRNId]) ON DELETE CASCADE
);

CREATE TABLE [SubConGRNTrack] (
    [TrackId] int NOT NULL IDENTITY,
    [RefGRNSubId] int NOT NULL,
    [RefRcSubId] int NULL,
    [RefDCSubId] int NULL,
    [RefPoSubId] int NULL,
    [ItemIdIn] int NULL,
    [QtyIn] decimal(18,2) NULL,
    [ItemIdOut] int NULL,
    [QtyOut] decimal(18,2) NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [SubConGRNGRNId] int NULL,
    CONSTRAINT [PK_SubConGRNTrack] PRIMARY KEY ([TrackId]),
    CONSTRAINT [FK_SubConGRNTrack_Item_ItemIdIn] FOREIGN KEY ([ItemIdIn]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNTrack_Item_ItemIdOut] FOREIGN KEY ([ItemIdOut]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNTrack_PurchPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNTrack_RouteCardSub_RefRcSubId] FOREIGN KEY ([RefRcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNTrack_SubConDcOutSub_RefDCSubId] FOREIGN KEY ([RefDCSubId]) REFERENCES [SubConDcOutSub] ([DcSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConGRNTrack_SubConGRNSub_RefGRNSubId] FOREIGN KEY ([RefGRNSubId]) REFERENCES [SubConGRNSub] ([GRNSubId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SubConGRNTrack_SubConGRN_SubConGRNGRNId] FOREIGN KEY ([SubConGRNGRNId]) REFERENCES [SubConGRN] ([GRNId]) ON DELETE NO ACTION
);

CREATE TABLE [SubConSCNSub] (
    [SCNSubId] int NOT NULL IDENTITY,
    [SCNId] int NOT NULL,
    [RefGRNSubId] int NULL,
    [RcSubId] int NULL,
    [PoSubId] int NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [AccQty] decimal(18,3) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RejReason] nvarchar(max) NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [RewReason] nvarchar(max) NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,3) NOT NULL,
    [InsNO] nvarchar(max) NULL,
    [NCRNo] nvarchar(max) NULL,
    [CostId] int NULL,
    [Remark] nvarchar(250) NULL,
    CONSTRAINT [PK_SubConSCNSub] PRIMARY KEY ([SCNSubId]),
    CONSTRAINT [FK_SubConSCNSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConSCNSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SubConSCNSub_PurchPoSub_PoSubId] FOREIGN KEY ([PoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConSCNSub_RouteCardSub_RcSubId] FOREIGN KEY ([RcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConSCNSub_SubConGRNSub_RefGRNSubId] FOREIGN KEY ([RefGRNSubId]) REFERENCES [SubConGRNSub] ([GRNSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConSCNSub_SubConSCN_SCNId] FOREIGN KEY ([SCNId]) REFERENCES [SubConSCN] ([SCNId]) ON DELETE CASCADE
);

CREATE TABLE [SubConInvSub] (
    [InvSubId] int NOT NULL IDENTITY,
    [InvId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [RefSCNSubId] int NULL,
    [CostId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [RejectQty] decimal(18,3) NOT NULL,
    [ReworkQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,3) NULL,
    [LineBasicAmount] decimal(18,3) NOT NULL,
    [LineCGSTRate] decimal(18,3) NULL,
    [LineSGSTRate] decimal(18,3) NULL,
    [LineIGSTRate] decimal(18,3) NULL,
    [Remarks] nvarchar(300) NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [CancelItemReason] nvarchar(200) NULL,
    CONSTRAINT [PK_SubConInvSub] PRIMARY KEY ([InvSubId]),
    CONSTRAINT [FK_SubConInvSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SubConInvSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SubConInvSub_SubConInv_InvId] FOREIGN KEY ([InvId]) REFERENCES [SubConInv] ([InvId]) ON DELETE CASCADE,
    CONSTRAINT [FK_SubConInvSub_SubConSCNSub_RefSCNSubId] FOREIGN KEY ([RefSCNSubId]) REFERENCES [SubConSCNSub] ([SCNSubId]) ON DELETE NO ACTION
);

CREATE TABLE [DailyLeaveRecord] (
    [DailyLeaveRecordID] int NOT NULL IDENTITY,
    [Date] datetime2 NOT NULL,
    [IsWeekend] bit NOT NULL,
    [DayType] nvarchar(max) NOT NULL,
    [LeaveApplicationID] int NOT NULL,
    CONSTRAINT [PK_DailyLeaveRecord] PRIMARY KEY ([DailyLeaveRecordID])
);

CREATE TABLE [EmployeeLeaveBalance] (
    [LeaveBalanceID] int NOT NULL IDENTITY,
    [EmployeeID] int NOT NULL,
    [LeaveTypeId] int NOT NULL,
    [Year] int NOT NULL,
    [TotalAllocatedLeave] decimal(18,2) NOT NULL,
    [LeavesTaken] decimal(18,2) NOT NULL,
    [Balance] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_EmployeeLeaveBalance] PRIMARY KEY ([LeaveBalanceID]),
    CONSTRAINT [FK_EmployeeLeaveBalance_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([LeaveTypeId]) ON DELETE CASCADE
);

CREATE TABLE [ExpInvSub] (
    [ExpInvSubId] int NOT NULL IDENTITY,
    [ExpInvId] int NOT NULL,
    [SlNo] int NOT NULL,
    [RefDcSubId] int NULL,
    [RefPoSubId] int NULL,
    [ItemId] int NOT NULL,
    [CostId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(150) NULL,
    [Remarks] nvarchar(200) NULL,
    [RcSubIds] nvarchar(200) NULL,
    [WeightPerPiece] decimal(18,2) NULL,
    [PackateDetails] nvarchar(max) NULL,
    CONSTRAINT [PK_ExpInvSub] PRIMARY KEY ([ExpInvSubId]),
    CONSTRAINT [FK_ExpInvSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ExpInvSub_ExpInv_ExpInvId] FOREIGN KEY ([ExpInvId]) REFERENCES [ExpInv] ([ExpInvId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ExpInvSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ExpInvSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION
);

CREATE TABLE [FinalInspection] (
    [Id] int NOT NULL IDENTITY,
    [InspectNo] nvarchar(250) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [InspectDate] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,2) NOT NULL,
    [BalQty] decimal(18,2) NULL,
    [InspectBy] nvarchar(250) NULL,
    [Description] nvarchar(250) NULL,
    [PONo] nvarchar(250) NULL,
    [Remarks] nvarchar(250) NULL,
    [InspectData] NVARCHAR(MAX) NULL,
    [TotRows] int NULL,
    [DcType] nvarchar(250) NULL,
    [DCNo] nvarchar(250) NULL,
    [DcDate] datetime2 NOT NULL,
    [RefMfgDcSubID] int NULL,
    [RefLabDcID] nvarchar(max) NULL,
    [CostCenter] nvarchar(250) NULL,
    [InsDateNow] datetime2 NULL,
    [AcceptQty] decimal(18,2) NULL,
    [NCrDate] datetime2 NULL,
    [NCRNo] nvarchar(250) NOT NULL,
    [NCRQty] decimal(18,2) NULL,
    [RejQty] decimal(18,2) NULL,
    [ReWork] decimal(18,2) NULL,
    [BatchNo] nvarchar(250) NULL,
    [SheetSlNo] int NOT NULL,
    [IsRandom] bit NOT NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_FinalInspection] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FinalInspection_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_FinalInspection_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [IncomingInspections] (
    [Id] int NOT NULL IDENTITY,
    [Suffix] nvarchar(max) NOT NULL,
    [InspectNo] nvarchar(250) NULL,
    [InspectDate] datetime2 NULL,
    [DcType] nvarchar(max) NULL,
    [Grnno] nvarchar(max) NOT NULL,
    [DCNo] nvarchar(250) NULL,
    [ProductionLogId] bigint NULL,
    [RefPurchaseGRNSubId] int NULL,
    [RefProductionAssyGRNSubId] int NULL,
    [RefProductionCompGRNSubId] int NULL,
    [DcDate] datetime2 NULL,
    [Qty] decimal(18,2) NULL,
    [BalQty] decimal(18,2) NULL,
    [AcceptQty] decimal(18,2) NULL,
    [RejQty] decimal(18,2) NULL,
    [ReWorkQty] decimal(18,2) NULL,
    [SuppId] int NULL,
    [ItemId] int NOT NULL,
    [IsRandom] bit NOT NULL,
    [InspectBy] nvarchar(250) NULL,
    [Remarks] nvarchar(250) NULL,
    [InspectionData] nvarchar(max) NULL,
    [TotRows] int NOT NULL,
    [CostCenter] nvarchar(max) NULL,
    [InsDateNow] datetime2 NULL,
    [NCrDate] datetime2 NULL,
    [NCRNo] nvarchar(250) NULL,
    [NCRQty] decimal(18,2) NOT NULL,
    [BatchNo] nvarchar(250) NULL,
    [SheetSlNo] int NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    [ProcessId] int NULL,
    [NoDimensionEntry] bit NOT NULL,
    CONSTRAINT [PK_IncomingInspections] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_IncomingInspections_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_IncomingInspections_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionLog] (
    [LogId] bigint NOT NULL IDENTITY,
    [LogNo] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(50) NOT NULL,
    [LogDate] datetime2 NOT NULL,
    [LogDateNow] datetime2 NOT NULL,
    [RCId] int NULL,
    [RCQty] decimal(18,3) NOT NULL,
    [RCProcessId] int NULL,
    [ProcessId] int NULL,
    [ProcessCost] decimal(18,2) NOT NULL,
    [CycleTime] time NULL,
    [SettingTime] time NULL,
    [ShiftId] int NULL,
    [ShiftStartTime] time NULL,
    [ShiftEndTime] time NULL,
    [StartTime] time NULL,
    [EndTime] time NULL,
    [TotalHours] decimal(18,2) NOT NULL,
    [MachineIdleTime] decimal(18,2) NOT NULL,
    [MachineId] int NULL,
    [Operator] nvarchar(max) NOT NULL,
    [CustId] int NULL,
    [ItemIdOut] int NULL,
    [QtyOut] decimal(18,3) NOT NULL,
    [QtyOutPerUnit] decimal(18,3) NOT NULL,
    [ItemIdIn] int NULL,
    [InputQty] decimal(18,3) NOT NULL,
    [BatchNo] nvarchar(50) NULL,
    [AccQty] decimal(18,3) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RejReason] nvarchar(max) NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [RewReason] nvarchar(max) NULL,
    [RewProcessId] int NULL,
    [IssueStoreId] int NULL,
    [AddStoreId] int NULL,
    [ReturnQty] decimal(18,3) NOT NULL,
    [ReturnReason] nvarchar(max) NULL,
    [CostId] int NULL,
    [IsQcRequired] bit NOT NULL,
    [InspectId] int NULL,
    [Possible] decimal(18,2) NOT NULL,
    [ExpectedQty] decimal(18,2) NOT NULL,
    [TargetQtyForTotalHours] decimal(18,2) NOT NULL,
    [EfficiencyPercent] decimal(18,2) NOT NULL,
    [BonusEfficiencyPercent] decimal(18,2) NOT NULL,
    [EffectiveWorkingMinutes] decimal(18,2) NOT NULL,
    [LogStatus] bit NOT NULL,
    [Remark] nvarchar(300) NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [UpdatedDate] datetime2 NULL,
    CONSTRAINT [PK_ProductionLog] PRIMARY KEY ([LogId]),
    CONSTRAINT [FK_ProductionLog_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_IncomingInspections_InspectId] FOREIGN KEY ([InspectId]) REFERENCES [IncomingInspections] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Item_ItemIdIn] FOREIGN KEY ([ItemIdIn]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Item_ItemIdOut] FOREIGN KEY ([ItemIdOut]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Process_RewProcessId] FOREIGN KEY ([RewProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_RouteCardSub_RCProcessId] FOREIGN KEY ([RCProcessId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_RouteCard_RCId] FOREIGN KEY ([RCId]) REFERENCES [RouteCard] ([RCId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_ShiftAllocation_ShiftId] FOREIGN KEY ([ShiftId]) REFERENCES [ShiftAllocation] ([ShiftId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Stores_AddStoreId] FOREIGN KEY ([AddStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLog_Stores_IssueStoreId] FOREIGN KEY ([IssueStoreId]) REFERENCES [Stores] ([StoreId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionReturnAssySub] (
    [ReturnSubId] int NOT NULL IDENTITY,
    [ReturnId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NULL,
    [QtyReturned] decimal(18,3) NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,3) NOT NULL,
    [RefJobOrderId] int NULL,
    [RefIssueSubId] int NULL,
    [CostId] int NULL,
    [Remarks] nvarchar(250) NULL,
    [InspectId] int NULL,
    CONSTRAINT [PK_ProductionReturnAssySub] PRIMARY KEY ([ReturnSubId]),
    CONSTRAINT [FK_ProductionReturnAssySub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssySub_IncomingInspections_InspectId] FOREIGN KEY ([InspectId]) REFERENCES [IncomingInspections] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssySub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssySub_JobOrder_RefJobOrderId] FOREIGN KEY ([RefJobOrderId]) REFERENCES [JobOrder] ([JobId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssySub_ProductionIssueAssySub_RefIssueSubId] FOREIGN KEY ([RefIssueSubId]) REFERENCES [ProductionIssueAssySub] ([IssueSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssySub_ProductionReturnAssy_ReturnId] FOREIGN KEY ([ReturnId]) REFERENCES [ProductionReturnAssy] ([ReturnId]) ON DELETE CASCADE
);

CREATE TABLE [ProductionReturnCompSub] (
    [ReturnSubId] int NOT NULL IDENTITY,
    [ReturnId] int NOT NULL,
    [SlNo] int NOT NULL,
    [TransType] nvarchar(max) NOT NULL,
    [ItemId] int NULL,
    [Qty] decimal(18,3) NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,3) NOT NULL,
    [CategoryCode] int NULL,
    [RefIssueSubId] int NULL,
    [RefPoSubId] int NULL,
    [RefRcSubId] int NULL,
    [ProcessId] int NULL,
    [MachineId] int NULL,
    [CostId] int NULL,
    [Remarks] nvarchar(250) NULL,
    [InspectId] int NULL,
    CONSTRAINT [PK_ProductionReturnCompSub] PRIMARY KEY ([ReturnSubId]),
    CONSTRAINT [FK_ProductionReturnCompSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompSub_IncomingInspections_InspectId] FOREIGN KEY ([InspectId]) REFERENCES [IncomingInspections] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompSub_Machine_MachineId] FOREIGN KEY ([MachineId]) REFERENCES [Machine] ([MachineId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompSub_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompSub_ProductionIssueCompSub_RefIssueSubId] FOREIGN KEY ([RefIssueSubId]) REFERENCES [ProductionIssueCompSub] ([IssueSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompSub_ProductionReturnComp_ReturnId] FOREIGN KEY ([ReturnId]) REFERENCES [ProductionReturnComp] ([ReturnId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionReturnCompSub_RouteCardSub_RefRcSubId] FOREIGN KEY ([RefRcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseGRNSub] (
    [GRNSubId] int NOT NULL IDENTITY,
    [GRNId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [DNQty] decimal(18,3) NOT NULL,
    [ExtraQty] decimal(18,3) NOT NULL,
    [ExtraBalQty] decimal(18,3) NOT NULL,
    [SCNRejRevertedPOQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [IsOpenPo] bit NOT NULL,
    [RefPoSubId] int NULL,
    [CostId] int NULL,
    [ItemCancel] bit NOT NULL,
    [Remark] nvarchar(max) NULL,
    [HeatNo] nvarchar(max) NULL,
    [BatchNo] nvarchar(30) NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [InspectId] int NULL,
    CONSTRAINT [PK_PurchaseGRNSub] PRIMARY KEY ([GRNSubId]),
    CONSTRAINT [FK_PurchaseGRNSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseGRNSub_IncomingInspections_InspectId] FOREIGN KEY ([InspectId]) REFERENCES [IncomingInspections] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseGRNSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseGRNSub_PurchPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseGRNSub_PurchaseGRN_GRNId] FOREIGN KEY ([GRNId]) REFERENCES [PurchaseGRN] ([GRNId]) ON DELETE CASCADE
);

CREATE TABLE [ProductionLogSub] (
    [LogSubId] bigint NOT NULL IDENTITY,
    [LogId] bigint NOT NULL,
    [LogSettingId] int NOT NULL,
    [ProductionStopageSettingsId] int NULL,
    [StopageTime] time NULL,
    CONSTRAINT [PK_ProductionLogSub] PRIMARY KEY ([LogSubId]),
    CONSTRAINT [FK_ProductionLogSub_ProductionLogSetting_ProductionStopageSettingsId] FOREIGN KEY ([ProductionStopageSettingsId]) REFERENCES [ProductionLogSetting] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionLogSub_ProductionLog_LogId] FOREIGN KEY ([LogId]) REFERENCES [ProductionLog] ([LogId]) ON DELETE CASCADE
);

CREATE TABLE [ProductionReturnAssyTrack] (
    [TrackId] int NOT NULL IDENTITY,
    [RefReturnSubId] int NOT NULL,
    [RefJobOrderId] int NULL,
    [RefIssueSubId] int NULL,
    [ReturnItemId] int NULL,
    [ReturnQty] decimal(18,2) NULL,
    [IssueItemId] int NULL,
    [IssueQty] decimal(18,2) NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ProductionReturnAssyReturnId] int NULL,
    CONSTRAINT [PK_ProductionReturnAssyTrack] PRIMARY KEY ([TrackId]),
    CONSTRAINT [FK_ProductionReturnAssyTrack_Item_IssueItemId] FOREIGN KEY ([IssueItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssyTrack_Item_ReturnItemId] FOREIGN KEY ([ReturnItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssyTrack_JobOrder_RefJobOrderId] FOREIGN KEY ([RefJobOrderId]) REFERENCES [JobOrder] ([JobId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssyTrack_ProductionIssueAssySub_RefIssueSubId] FOREIGN KEY ([RefIssueSubId]) REFERENCES [ProductionIssueAssySub] ([IssueSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnAssyTrack_ProductionReturnAssySub_RefReturnSubId] FOREIGN KEY ([RefReturnSubId]) REFERENCES [ProductionReturnAssySub] ([ReturnSubId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionReturnAssyTrack_ProductionReturnAssy_ProductionReturnAssyReturnId] FOREIGN KEY ([ProductionReturnAssyReturnId]) REFERENCES [ProductionReturnAssy] ([ReturnId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionSCNAssySub] (
    [SCNSubId] int NOT NULL IDENTITY,
    [SCNId] int NOT NULL,
    [RefReturnSubId] int NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [AccQty] decimal(18,3) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RejReason] nvarchar(max) NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [RewReason] nvarchar(max) NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,3) NOT NULL,
    [InsNO] nvarchar(max) NULL,
    [NCRNo] nvarchar(max) NULL,
    [CostId] int NULL,
    [Remark] nvarchar(250) NULL,
    CONSTRAINT [PK_ProductionSCNAssySub] PRIMARY KEY ([SCNSubId]),
    CONSTRAINT [FK_ProductionSCNAssySub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionSCNAssySub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionSCNAssySub_ProductionReturnAssySub_RefReturnSubId] FOREIGN KEY ([RefReturnSubId]) REFERENCES [ProductionReturnAssySub] ([ReturnSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionSCNAssySub_ProductionSCNAssy_SCNId] FOREIGN KEY ([SCNId]) REFERENCES [ProductionSCNAssy] ([SCNId]) ON DELETE CASCADE
);

CREATE TABLE [ProductionReturnCompTrack] (
    [TrackId] int NOT NULL IDENTITY,
    [RefReturnSubId] int NOT NULL,
    [RefRcSubId] int NULL,
    [RefIssueSubId] int NULL,
    [ItemIdIn] int NULL,
    [QtyIn] decimal(18,2) NULL,
    [ItemIdOut] int NULL,
    [QtyOut] decimal(18,2) NULL,
    [CreatedBy] nvarchar(50) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ProductionReturnCompReturnId] int NULL,
    CONSTRAINT [PK_ProductionReturnCompTrack] PRIMARY KEY ([TrackId]),
    CONSTRAINT [FK_ProductionReturnCompTrack_Item_ItemIdIn] FOREIGN KEY ([ItemIdIn]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompTrack_Item_ItemIdOut] FOREIGN KEY ([ItemIdOut]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompTrack_ProductionIssueCompSub_RefIssueSubId] FOREIGN KEY ([RefIssueSubId]) REFERENCES [ProductionIssueCompSub] ([IssueSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompTrack_ProductionReturnCompSub_RefReturnSubId] FOREIGN KEY ([RefReturnSubId]) REFERENCES [ProductionReturnCompSub] ([ReturnSubId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionReturnCompTrack_ProductionReturnComp_ProductionReturnCompReturnId] FOREIGN KEY ([ProductionReturnCompReturnId]) REFERENCES [ProductionReturnComp] ([ReturnId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionReturnCompTrack_RouteCardSub_RefRcSubId] FOREIGN KEY ([RefRcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION
);

CREATE TABLE [ProductionSCNCompSub] (
    [SCNSubId] int NOT NULL IDENTITY,
    [SCNId] int NOT NULL,
    [RefReturnSubId] int NULL,
    [RcSubId] int NULL,
    [PoSubId] int NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [AccQty] decimal(18,3) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RejReason] nvarchar(max) NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [RewReason] nvarchar(max) NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,3) NOT NULL,
    [InsNO] nvarchar(max) NULL,
    [NCRNo] nvarchar(max) NULL,
    [CostId] int NULL,
    [Remark] nvarchar(250) NULL,
    CONSTRAINT [PK_ProductionSCNCompSub] PRIMARY KEY ([SCNSubId]),
    CONSTRAINT [FK_ProductionSCNCompSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionSCNCompSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionSCNCompSub_MfgPoSub_PoSubId] FOREIGN KEY ([PoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionSCNCompSub_ProductionReturnCompSub_RefReturnSubId] FOREIGN KEY ([RefReturnSubId]) REFERENCES [ProductionReturnCompSub] ([ReturnSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionSCNCompSub_ProductionSCNComp_SCNId] FOREIGN KEY ([SCNId]) REFERENCES [ProductionSCNComp] ([SCNId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductionSCNCompSub_RouteCardSub_RcSubId] FOREIGN KEY ([RcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseSCNSub] (
    [SCNSubId] int NOT NULL IDENTITY,
    [SCNId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [UnitConvert] decimal(18,3) NOT NULL,
    [AcceptQty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,2) NOT NULL,
    [RejectQty] decimal(18,3) NOT NULL,
    [RejectBalQty] decimal(18,2) NOT NULL,
    [ReworkQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [RefGRNSubId] int NULL,
    [RefPoSubId] int NULL,
    [CostId] int NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(250) NULL,
    [Remark] nvarchar(500) NULL,
    [InspectionNo] nvarchar(50) NULL,
    [NCRNo] nvarchar(50) NULL,
    [QtyConvert] decimal(18,3) NOT NULL,
    [HeatNo] nvarchar(30) NULL,
    [BatchNo] nvarchar(30) NULL,
    CONSTRAINT [PK_PurchaseSCNSub] PRIMARY KEY ([SCNSubId]),
    CONSTRAINT [FK_PurchaseSCNSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseSCNSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseSCNSub_PurchPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseSCNSub_PurchaseGRNSub_RefGRNSubId] FOREIGN KEY ([RefGRNSubId]) REFERENCES [PurchaseGRNSub] ([GRNSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseSCNSub_PurchaseSCN_SCNId] FOREIGN KEY ([SCNId]) REFERENCES [PurchaseSCN] ([SCNId]) ON DELETE CASCADE
);

CREATE TABLE [MfgDcSub] (
    [DcSubId] int NOT NULL IDENTITY,
    [DcId] int NOT NULL,
    [SlNo] int NOT NULL,
    [LineId] nvarchar(max) NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [RefPoSubId] int NULL,
    [RefPoNo] nvarchar(max) NULL,
    [RefPoDate] datetime2 NULL,
    [PoDueDate] datetime2 NULL,
    [Remark] nvarchar(max) NULL,
    [ItemCancel] bit NOT NULL,
    [RejectQty] decimal(18,3) NOT NULL,
    [ReworkQty] decimal(18,3) NOT NULL,
    [RejRowRemark] nvarchar(200) NULL,
    [ItemCancelReason] nvarchar(150) NULL,
    [TypeOfPo] nvarchar(max) NOT NULL,
    [RcSubIds] nvarchar(200) NULL,
    [CostId] int NULL,
    [RefSCNSubId] int NULL,
    [InspectId] int NULL,
    CONSTRAINT [PK_MfgDcSub] PRIMARY KEY ([DcSubId]),
    CONSTRAINT [FK_MfgDcSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgDcSub_FinalInspection_InspectId] FOREIGN KEY ([InspectId]) REFERENCES [FinalInspection] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgDcSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgDcSub_MfgDc_DcId] FOREIGN KEY ([DcId]) REFERENCES [MfgDc] ([DcId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgDcSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgDcSub_PurchaseSCNSub_RefSCNSubId] FOREIGN KEY ([RefSCNSubId]) REFERENCES [PurchaseSCNSub] ([SCNSubId]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseInvoiceSub] (
    [InvSubId] int NOT NULL IDENTITY,
    [InvId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [RefPoSubId] int NULL,
    [RefSCNSubId] int NULL,
    [CostId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [RejectQty] decimal(18,3) NOT NULL,
    [ReworkQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,3) NULL,
    [LineBasicAmount] decimal(18,3) NOT NULL,
    [LineCGSTRate] decimal(18,3) NULL,
    [LineSGSTRate] decimal(18,3) NULL,
    [LineIGSTRate] decimal(18,3) NULL,
    [Remarks] nvarchar(300) NULL,
    [ItemCancel] bit NOT NULL,
    [CancelItemReason] nvarchar(200) NULL,
    CONSTRAINT [PK_PurchaseInvoiceSub] PRIMARY KEY ([InvSubId]),
    CONSTRAINT [FK_PurchaseInvoiceSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseInvoiceSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseInvoiceSub_PurchPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseInvoiceSub_PurchaseInvoice_InvId] FOREIGN KEY ([InvId]) REFERENCES [PurchaseInvoice] ([InvId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PurchaseInvoiceSub_PurchaseSCNSub_RefSCNSubId] FOREIGN KEY ([RefSCNSubId]) REFERENCES [PurchaseSCNSub] ([SCNSubId]) ON DELETE NO ACTION
);

CREATE TABLE [MfgInvSub] (
    [InvSubId] int NOT NULL IDENTITY,
    [InvId] int NOT NULL,
    [SlNo] int NOT NULL,
    [RefDcSubId] int NULL,
    [RefPoSubId] int NULL,
    [ItemId] int NOT NULL,
    [CostId] int NULL,
    [Qty] decimal(18,3) NOT NULL,
    [BalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(150) NULL,
    [Remarks] nvarchar(200) NULL,
    [RcSubIds] nvarchar(200) NULL,
    CONSTRAINT [PK_MfgInvSub] PRIMARY KEY ([InvSubId]),
    CONSTRAINT [FK_MfgInvSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgInvSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgInvSub_MfgDcSub_RefDcSubId] FOREIGN KEY ([RefDcSubId]) REFERENCES [MfgDcSub] ([DcSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MfgInvSub_MfgInv_InvId] FOREIGN KEY ([InvId]) REFERENCES [MfgInv] ([InvId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MfgInvSub_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION
);

CREATE TABLE [LeaveApplication] (
    [LeaveAppID] int NOT NULL IDENTITY,
    [LeaveApplicationNo] nvarchar(max) NOT NULL,
    [EmployeeID] int NOT NULL,
    [Department] nvarchar(max) NULL,
    [LeaveTypeId] int NOT NULL,
    [FromDate] datetime2 NOT NULL,
    [ToDate] datetime2 NOT NULL,
    [TotalDays] decimal(18,2) NOT NULL,
    [BalDaysBeforeLeaveApp] decimal(18,2) NOT NULL,
    [LeaveStatus] nvarchar(max) NULL,
    [Reason] nvarchar(max) NOT NULL,
    [AppliedDate] datetime2 NOT NULL,
    [Level1] bit NOT NULL,
    [Level2] bit NOT NULL,
    [Level3] bit NOT NULL,
    [Level1_Sign] nvarchar(max) NULL,
    [Level2_sign] nvarchar(max) NULL,
    [Level3_sign] nvarchar(max) NULL,
    [Authorized] bit NOT NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [ApprovalDate] datetime2 NULL,
    [RejectReason] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_LeaveApplication] PRIMARY KEY ([LeaveAppID]),
    CONSTRAINT [FK_LeaveApplication_LeaveType_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [LeaveType] ([LeaveTypeId]) ON DELETE CASCADE
);

CREATE TABLE [Staff] (
    [StaffID] int NOT NULL IDENTITY,
    [StaffRefId] nvarchar(150) NOT NULL,
    [StaffName] nvarchar(150) NOT NULL,
    [DOB] datetime2 NOT NULL,
    [Gender] nvarchar(25) NOT NULL,
    [Designation] nvarchar(150) NOT NULL,
    [Department] nvarchar(150) NOT NULL,
    [DOJ] datetime2 NOT NULL,
    [PhoneNo] nvarchar(13) NOT NULL,
    [Gmail] nvarchar(50) NULL,
    [presentAddr] nvarchar(250) NOT NULL,
    [permanentAddr] nvarchar(250) NULL,
    [RelationType] nvarchar(100) NOT NULL,
    [FatherHusbName] nvarchar(150) NULL,
    [City] nvarchar(150) NOT NULL,
    [Height] real NOT NULL,
    [BloodGroup] nvarchar(50) NULL,
    [Criteria] nvarchar(25) NULL,
    [Reporting] nvarchar(25) NOT NULL,
    [LngRead] nvarchar(250) NULL,
    [LngWrite] nvarchar(250) NULL,
    [LngSpeak] nvarchar(250) NULL,
    [TotExp] real NOT NULL,
    [RelExp] real NOT NULL,
    [Status] nvarchar(15) NOT NULL,
    [WorkingHrs] nvarchar(20) NULL,
    [GraceHrs] nvarchar(20) NULL,
    [OtCount] bit NOT NULL,
    [IsUser] bit NOT NULL,
    [OtherDet] nvarchar(max) NULL,
    [Img] varbinary(max) NULL,
    [UANNo] nvarchar(25) NULL,
    [Aadhaar] nvarchar(25) NULL,
    [PAN] nvarchar(25) NULL,
    [ESICodeNo] nvarchar(250) NULL,
    [PFCodeNo] nvarchar(250) NULL,
    [Password] nvarchar(150) NULL,
    [AccNo] nvarchar(25) NULL,
    [IFSC] nvarchar(50) NULL,
    [BankName] nvarchar(150) NULL,
    [BranchName] nvarchar(250) NULL,
    [BankAddress] nvarchar(250) NULL,
    [BankState] nvarchar(50) NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    [LeaveApplicationLeaveAppID] int NULL,
    CONSTRAINT [PK_Staff] PRIMARY KEY ([StaffID]),
    CONSTRAINT [FK_Staff_LeaveApplication_LeaveApplicationLeaveAppID] FOREIGN KEY ([LeaveApplicationLeaveAppID]) REFERENCES [LeaveApplication] ([LeaveAppID]) ON DELETE NO ACTION
);

CREATE TABLE [StaffEducation] (
    [Slno] int NOT NULL IDENTITY,
    [StaffID] int NOT NULL,
    [Degree] nvarchar(50) NULL,
    [Institution] nvarchar(150) NULL,
    [FromYear] nvarchar(30) NULL,
    [ToYear] nvarchar(30) NULL,
    CONSTRAINT [PK_StaffEducation] PRIMARY KEY ([Slno]),
    CONSTRAINT [FK_StaffEducation_Staff_StaffID] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE CASCADE
);

CREATE TABLE [StaffEmergency] (
    [SlNo] int NOT NULL IDENTITY,
    [StaffID] int NOT NULL,
    [Name] nvarchar(150) NULL,
    [Relation] nvarchar(50) NULL,
    [Landline] nvarchar(50) NULL,
    [MobileNo] nvarchar(50) NULL,
    CONSTRAINT [PK_StaffEmergency] PRIMARY KEY ([SlNo]),
    CONSTRAINT [FK_StaffEmergency_Staff_StaffID] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE CASCADE
);

CREATE TABLE [StaffFamilyDetail] (
    [Slno] int NOT NULL IDENTITY,
    [StaffID] int NOT NULL,
    [Name] nvarchar(100) NULL,
    [Relation] nvarchar(50) NULL,
    [Landline] nvarchar(20) NULL,
    [Mobno] nvarchar(20) NULL,
    CONSTRAINT [PK_StaffFamilyDetail] PRIMARY KEY ([Slno]),
    CONSTRAINT [FK_StaffFamilyDetail_Staff_StaffID] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE CASCADE
);

CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [StaffId] int NULL,
    [UserName] nvarchar(max) NOT NULL,
    [UserPassword] nvarchar(250) NOT NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [Role] int NOT NULL,
    [LevelAuthorization] bit NOT NULL,
    [EmailId] nvarchar(max) NULL,
    [EmailAppPassword] nvarchar(max) NULL,
    [EmailServerName] nvarchar(max) NULL,
    [EmailPortNo] nvarchar(max) NULL,
    [StateCodesCsv] nvarchar(max) NULL,
    [IsViewOnly] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES [Staff] ([StaffID]) ON DELETE NO ACTION
);

CREATE TABLE [UserAuthority] (
    [Id] int NOT NULL IDENTITY,
    [UserName] nvarchar(max) NOT NULL,
    [IsMfgQuote] bit NOT NULL,
    [IsMfgQuoteLevel] nvarchar(max) NULL,
    [IsPR] bit NOT NULL,
    [IsPRLevel] nvarchar(max) NULL,
    [IsPO] bit NOT NULL,
    [IsPOLevel] nvarchar(max) NULL,
    [IsPurchSCN] bit NOT NULL,
    [IsPurchSCNLevel] nvarchar(max) NULL,
    [IsSubConSCN] bit NOT NULL,
    [IsSubConSCNLevel] nvarchar(max) NULL,
    [IsProdAssySCN] bit NOT NULL,
    [IsProdAssySCNLevel] nvarchar(max) NULL,
    [IsProdCompSCN] bit NOT NULL,
    [IsProdCompSCNLevel] nvarchar(max) NULL,
    [IsLabourSCN] bit NOT NULL,
    [IsLabourSCNLevel] nvarchar(max) NULL,
    [IsLeave] bit NOT NULL,
    [IsLeaveLevel] nvarchar(max) NULL,
    [IsRc] bit NOT NULL,
    [IsRcLevel] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    [UserId] int NULL,
    CONSTRAINT [PK_UserAuthority] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserAuthority_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);

CREATE TABLE [UserRights] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [ScreenCode] int NOT NULL,
    [CanView] bit NOT NULL,
    [CanCreate] bit NOT NULL,
    [CanEdit] bit NOT NULL,
    [CanDelete] bit NOT NULL,
    [IsHide] bit NOT NULL,
    [CreatedDate] datetime2 NULL,
    [CreatedBy] nvarchar(100) NULL,
    [UpdatedDate] datetime2 NULL,
    [UpdatedBy] nvarchar(100) NULL,
    [Remarks] nvarchar(250) NULL,
    CONSTRAINT [PK_UserRights] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserRights_Screens_ScreenCode] FOREIGN KEY ([ScreenCode]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRights_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryCode', N'CategoryDesc', N'CategoryName', N'CreatedBy', N'CreatedDate', N'IsSystemDefined', N'ModifiedBy', N'ModifiedDate') AND [object_id] = OBJECT_ID(N'[Category]'))
    SET IDENTITY_INSERT [Category] ON;
INSERT INTO [Category] ([CategoryCode], [CategoryDesc], [CategoryName], [CreatedBy], [CreatedDate], [IsSystemDefined], [ModifiedBy], [ModifiedDate])
VALUES (1, N'Basic unprocessed materials used in the manufacturing of products.', N'RAW MATERIAL', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(2, N'Individual parts or elements that make up a final product or assembly.', N'COMPONENT', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(3, N'A group of components put together to form a complete unit or system.', N'ASSEMBLY', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(4, N'Tools used to remove material from a workpiece through cutting operations.', N'CUTTING TOOLS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(5, N'Devices used for measuring, inspecting, or testing during production.', N'GAUGES & INSTRUMENTS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(6, N'Custom supports or holders used to securely position workpieces during manufacturing.', N'FIXTURES', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(7, N'An assembled unit that is part of a larger final assembly.', N'SUB-ASSEMBLY', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(8, N'Partially completed products that require further processing before becoming final goods.', N'SEMI-FINISHED GOODS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(9, N'Standard items purchased from vendors and used directly in production or assembly.', N'BOUGHTOUT ITEMS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(10, N'Fluids used to reduce friction and wear between surfaces in contact.', N'OIL AND LUBRICANTS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(11, N'Completed products ready for sale or delivery.', N'FINISHED GOODS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(12, N'Replaceable cutting edges or tips used in machining operations.', N'INSERTS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(13, N'Physical assets used in production, such as machinery and equipment.', N'CAPITAL GOODS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(14, N'Mechanical components like screws, bolts, and nuts used to join objects together.', N'FASTENERS', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(15, N'Standardized items used commonly across different processes or assemblies.', N'STD ITEM', NULL, NULL, CAST(1 AS bit), NULL, NULL),
(16, N'General tools and equipment used in manufacturing or maintenance.', N'HARDWARE', NULL, NULL, CAST(1 AS bit), NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryCode', N'CategoryDesc', N'CategoryName', N'CreatedBy', N'CreatedDate', N'IsSystemDefined', N'ModifiedBy', N'ModifiedDate') AND [object_id] = OBJECT_ID(N'[Category]'))
    SET IDENTITY_INSERT [Category] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CurrId', N'CreatedBy', N'CreatedDate', N'CurrName', N'CurrSub', N'IsSystemDefined', N'ModifiedBy', N'ModifiedDate', N'Symbol') AND [object_id] = OBJECT_ID(N'[Currency]'))
    SET IDENTITY_INSERT [Currency] ON;
INSERT INTO [Currency] ([CurrId], [CreatedBy], [CreatedDate], [CurrName], [CurrSub], [IsSystemDefined], [ModifiedBy], [ModifiedDate], [Symbol])
VALUES (1, NULL, NULL, N'Rupees', N'Paise', CAST(1 AS bit), NULL, NULL, N'₹'),
(2, NULL, NULL, N'US Dollar', N'Cent', CAST(1 AS bit), NULL, NULL, N'$'),
(3, NULL, NULL, N'Euro', N'Cent', CAST(1 AS bit), NULL, NULL, N'€');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CurrId', N'CreatedBy', N'CreatedDate', N'CurrName', N'CurrSub', N'IsSystemDefined', N'ModifiedBy', N'ModifiedDate', N'Symbol') AND [object_id] = OBJECT_ID(N'[Currency]'))
    SET IDENTITY_INSERT [Currency] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'SamplesPerSheet', N'SettingName') AND [object_id] = OBJECT_ID(N'[InspectionSettings]'))
    SET IDENTITY_INSERT [InspectionSettings] ON;
INSERT INTO [InspectionSettings] ([Id], [SamplesPerSheet], [SettingName])
VALUES (1, 15, N'Samples Per Sheet');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'SamplesPerSheet', N'SettingName') AND [object_id] = OBJECT_ID(N'[InspectionSettings]'))
    SET IDENTITY_INSERT [InspectionSettings] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Definition', N'EfficiencyPerc', N'IsActive', N'ProdStopType') AND [object_id] = OBJECT_ID(N'[ProductionLogSetting]'))
    SET IDENTITY_INSERT [ProductionLogSetting] ON;
INSERT INTO [ProductionLogSetting] ([Id], [Definition], [EfficiencyPerc], [IsActive], [ProdStopType])
VALUES (1, N'Time spent on part inspection, testing, quality checks.', 100, CAST(1 AS bit), N'Testing'),
(2, N'Time lost due to machine failure or mechanical issues.', 100, CAST(1 AS bit), N'Machine Breakdown'),
(3, N'Delay due to tools not available or not issued.', 100, CAST(1 AS bit), N'Tool Shortage'),
(4, N'Machine stopped for loading and validating new NC program.', 100, CAST(1 AS bit), N'New Program Setup'),
(5, N'Waiting for fixture correction, availability, or repair.', 100, CAST(1 AS bit), N'Fixture Issue / No Fixture'),
(6, N'Operator not available due to workload distribution.', 100, CAST(1 AS bit), N'Waiting for Skilled Operator'),
(7, N'Operator in meeting or undergoing training.', 100, CAST(1 AS bit), N'Meeting / Training'),
(8, N'Delay due to material movement or preparation.', 100, CAST(1 AS bit), N'Waiting for Load'),
(9, N'Routine chip removal to maintain cutting efficiency.', 100, CAST(1 AS bit), N'Chip Clearing'),
(10, N'Delay for overhead crane or lifting equipment.', 100, CAST(1 AS bit), N'Waiting for Crane'),
(11, N'Machine stoppage for coolant refilling or circulation checks.', 100, CAST(1 AS bit), N'Coolant Refill / Level Low'),
(12, N'Shift absence resulting in machine idle time.', 100, CAST(1 AS bit), N'Operator Absent'),
(13, N'Scheduled maintenance activities.', 100, CAST(1 AS bit), N'Planned Maintenance'),
(14, N'Grid or internal power shutdown.', 100, CAST(1 AS bit), N'Power Failure'),
(15, N'Tool presetting or inspection outside machine.', 100, CAST(1 AS bit), N'Tool Inspection / Preset'),
(16, N'Lack of operator availability resulting in stoppage.', 0, CAST(1 AS bit), N'Operator Shortage'),
(17, N'Machine stopped due to defects requiring reprocessing.', 0, CAST(1 AS bit), N'Rework'),
(18, N'Changes done to NC program during production.', 0, CAST(1 AS bit), N'Program Editing'),
(19, N'Delay in receiving materials or consumables.', 0, CAST(1 AS bit), N'Store Delay'),
(20, N'Waiting for NC program transfer or file retrieval.', 0, CAST(1 AS bit), N'Program Search / Transfer'),
(21, N'Grinding delay due to part correction or inaccuracy.', 0, CAST(1 AS bit), N'Part Truing / Inaccuracy (Grinding)'),
(22, N'Stoppage due to incorrect raw material issued.', 0, CAST(1 AS bit), N'Wrong Material Issued'),
(23, N'Material found rejected before machining.', 0, CAST(1 AS bit), N'Material Quality Issue'),
(24, N'Scrap generated requiring stoppage.', 0, CAST(1 AS bit), N'In-Process Rejection'),
(25, N'Stoppage due to missing or unclear drawing.', 0, CAST(1 AS bit), N'Drawing Not Available'),
(26, N'Waiting for updated revision drawing or documents.', 0, CAST(1 AS bit), N'Revision Change Delay'),
(27, N'Stoppage due to missing inspection gauges.', 0, CAST(1 AS bit), N'Gauge / Instrument Unavailable'),
(28, N'Delays due to slow operation or incorrect methods.', 0, CAST(1 AS bit), N'Operator Low Productivity'),
(29, N'Operator not working despite machine availability.', 0, CAST(1 AS bit), N'Excess Idle Time'),
(30, N'Stoppage due to missing production documents.', 0, CAST(1 AS bit), N'Document Missing / Route Card Missing');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Definition', N'EfficiencyPerc', N'IsActive', N'ProdStopType') AND [object_id] = OBJECT_ID(N'[ProductionLogSetting]'))
    SET IDENTITY_INSERT [ProductionLogSetting] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (1, N'If enabled, the system will check whether the Material Weight is properly assigned for each component when saving an item.', N'Material Weight', CAST(1 AS bit), N'Items', N'Enable this option to validate component weight before saving the item.'),
(2, N'Enable this option if you want to grant users the ability to manage or lead operations within a specific state or region.', N'Assign State Leads', CAST(1 AS bit), N'Users', N'Allow assigning specific users as state-level leads'),
(3, N'When enabled, the system will automatically assign a unique SalesOrder number to each new quote created, following a predefined format or sequence.', N'Auto Generate SalesOrder No.', CAST(0 AS bit), N'Sales-Order', N'Automatically generate SalesOrder numbers for new PO'),
(4, N'When enabled, the user must manually define the process sequence, machine, and supplier for the Route Card instead of using predefined item routing.', N'Manual RC', CAST(0 AS bit), N'Route Card', N'Manual Process Allocation');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (1, CAST(0 AS bit), 1, N'User'),
(2, CAST(0 AS bit), 2, N'Category'),
(3, CAST(0 AS bit), 3, N'UOM'),
(4, CAST(0 AS bit), 4, N'State'),
(5, CAST(0 AS bit), 5, N'Currency'),
(6, CAST(0 AS bit), 6, N'User Rights'),
(7, CAST(0 AS bit), 7, N'Store'),
(8, CAST(0 AS bit), 8, N'Raw Material'),
(9, CAST(0 AS bit), 9, N'Factors'),
(10, CAST(0 AS bit), 10, N'Process'),
(11, CAST(0 AS bit), 11, N'Machine'),
(12, CAST(0 AS bit), 12, N'Grouping'),
(13, CAST(0 AS bit), 13, N'Item'),
(14, CAST(0 AS bit), 14, N'HSN Master'),
(15, CAST(0 AS bit), 15, N'Customer'),
(16, CAST(0 AS bit), 16, N'Expense'),
(17, CAST(0 AS bit), 17, N'Screen Management'),
(18, CAST(0 AS bit), 18, N'Vendor'),
(19, CAST(0 AS bit), 19, N'BOM'),
(20, CAST(0 AS bit), 20, N'Income'),
(21, CAST(0 AS bit), 21, N'Currency Today'),
(22, CAST(0 AS bit), 22, N'Bank'),
(23, CAST(0 AS bit), 23, N'Company'),
(24, CAST(0 AS bit), 24, N'Correspondences'),
(25, CAST(0 AS bit), 25, N'Master Upload'),
(26, CAST(0 AS bit), 26, N'Holiday List'),
(27, CAST(0 AS bit), 27, N'Staff'),
(28, CAST(0 AS bit), 28, N'LeaveType'),
(29, CAST(0 AS bit), 29, N'Employee Leave Balance'),
(30, CAST(0 AS bit), 30, N'Leave Application'),
(31, CAST(0 AS bit), 31, N'Project Type Master'),
(32, CAST(0 AS bit), 32, N'Cost-Center'),
(33, CAST(0 AS bit), 33, N'User Level Authorization'),
(34, CAST(0 AS bit), 34, N'Shift Allocation'),
(35, CAST(0 AS bit), 35, N'Item Rate-Updation'),
(36, CAST(1 AS bit), 36, N'Manufacturing Quotation'),
(37, CAST(0 AS bit), 37, N'Terms and Conditions'),
(38, CAST(0 AS bit), 38, N'Leads'),
(39, CAST(1 AS bit), 39, N'Enquiry Sales'),
(40, CAST(0 AS bit), 40, N'Authorization'),
(41, CAST(0 AS bit), 41, N'Sales Order'),
(42, CAST(0 AS bit), 42, N'Manufacturing DC');
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (43, CAST(0 AS bit), 43, N'General Settings'),
(44, CAST(0 AS bit), 44, N'Store Map'),
(45, CAST(0 AS bit), 45, N'Performa Invoice'),
(46, CAST(0 AS bit), 46, N'Stock-Add'),
(47, CAST(0 AS bit), 47, N'Material Requisition'),
(48, CAST(0 AS bit), 48, N'Material Issue-Note'),
(49, CAST(0 AS bit), 49, N'Enquiry Purchase'),
(50, CAST(0 AS bit), 50, N'Material Requirement Analysis'),
(51, CAST(0 AS bit), 51, N'Print Management'),
(52, CAST(0 AS bit), 52, N'Enquiry Feasibility'),
(53, CAST(0 AS bit), 53, N'Job Order'),
(54, CAST(0 AS bit), 54, N'Production Issue WO Assembly'),
(55, CAST(0 AS bit), 55, N'Production Return GRN Assembly'),
(56, CAST(0 AS bit), 56, N'Production SCN Assembly'),
(57, CAST(0 AS bit), 57, N'Tool-Crib Issue'),
(58, CAST(0 AS bit), 58, N'Tool-Crib Return'),
(59, CAST(0 AS bit), 59, N'Instant Search'),
(60, CAST(0 AS bit), 60, N'Route Card'),
(61, CAST(0 AS bit), 61, N'Production Log Setting'),
(62, CAST(0 AS bit), 62, N'Daily Production Log'),
(63, CAST(0 AS bit), 63, N'Process Flow-RC'),
(64, CAST(0 AS bit), 64, N'MaintenanceSchedule'),
(65, CAST(0 AS bit), 65, N'MaintenanceProcess'),
(66, CAST(0 AS bit), 66, N'BreakdownMaintenance'),
(67, CAST(0 AS bit), 67, N'CalibrationHistoryAndMaintenance'),
(68, CAST(0 AS bit), 68, N'Production Issue WO Component'),
(69, CAST(0 AS bit), 69, N'Inter Store Transfer'),
(70, CAST(0 AS bit), 70, N'Production Return Component'),
(71, CAST(0 AS bit), 71, N'Production SCN Component'),
(72, CAST(0 AS bit), 72, N'Contract Review'),
(73, CAST(0 AS bit), 73, N'Contract Review CheckList'),
(74, CAST(0 AS bit), 74, N'Stock Position'),
(75, CAST(0 AS bit), 75, N'Purchase-Quotation'),
(76, CAST(0 AS bit), 76, N'Purchase Order'),
(77, CAST(0 AS bit), 77, N'Purchase GRN'),
(78, CAST(0 AS bit), 78, N'Purchase SCN'),
(79, CAST(0 AS bit), 79, N'Purchase Invoice'),
(80, CAST(0 AS bit), 80, N'Manufacturing Invoice'),
(81, CAST(0 AS bit), 81, N'Sub-Contract DC-Out'),
(82, CAST(0 AS bit), 82, N'Sub-Contrect GRN'),
(83, CAST(0 AS bit), 83, N'Sub-Contract SCN'),
(84, CAST(0 AS bit), 84, N'Sub-Contract Invoice');
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (85, CAST(0 AS bit), 85, N'Export Invoice'),
(86, CAST(0 AS bit), 86, N'MasterInspection'),
(87, CAST(0 AS bit), 87, N'FinalInspection'),
(88, CAST(0 AS bit), 88, N'IncomingInspection'),
(89, CAST(0 AS bit), 89, N'InspectionSettings'),
(90, CAST(0 AS bit), 90, N'DefectInfo'),
(91, CAST(0 AS bit), 91, N'Assembly Requirement Analysis'),
(92, CAST(0 AS bit), 92, N'Labour GRN'),
(93, CAST(0 AS bit), 93, N'Labour SCN'),
(94, CAST(0 AS bit), 94, N'Labour Delivery Challan'),
(95, CAST(0 AS bit), 95, N'Labour Invoice');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ShiftId', N'BreakEndTime', N'BreakStartTime', N'CreatedBy', N'CreatedDate', N'EarlyLeaveAllowed', N'LateMarkAllowed', N'ModifiedBy', N'ModifiedDate', N'OverTimeAllowed', N'ShiftCode', N'ShiftEndTime', N'ShiftName', N'ShiftStartTime', N'TotalWorkingHours') AND [object_id] = OBJECT_ID(N'[ShiftAllocation]'))
    SET IDENTITY_INSERT [ShiftAllocation] ON;
INSERT INTO [ShiftAllocation] ([ShiftId], [BreakEndTime], [BreakStartTime], [CreatedBy], [CreatedDate], [EarlyLeaveAllowed], [LateMarkAllowed], [ModifiedBy], [ModifiedDate], [OverTimeAllowed], [ShiftCode], [ShiftEndTime], [ShiftName], [ShiftStartTime], [TotalWorkingHours])
VALUES (1, '10:30:00', '10:00:00', N'System', '2024-01-01T00:00:00.0000000', 10, 10, NULL, NULL, CAST(0 AS bit), N'A', '14:00:00', N'Morning Shift', '06:00:00', '08:00:00'),
(2, '18:30:00', '18:00:00', N'System', '2024-01-01T00:00:00.0000000', 10, 10, NULL, NULL, CAST(0 AS bit), N'B', '22:00:00', N'Evening Shift', '14:00:00', '08:00:00'),
(3, '02:30:00', '02:00:00', N'System', '2024-01-01T00:00:00.0000000', 10, 10, NULL, NULL, CAST(0 AS bit), N'C', '06:00:00', N'Night Shift', '22:00:00', '08:00:00'),
(4, '12:30:00', '12:00:00', N'System', '2024-01-01T00:00:00.0000000', 10, 10, NULL, NULL, CAST(0 AS bit), N'D', '16:00:00', N'Flex Day', '08:00:00', '08:00:00'),
(5, '04:30:00', '04:00:00', N'System', '2024-01-01T00:00:00.0000000', 10, 10, NULL, NULL, CAST(0 AS bit), N'G', '08:00:00', N'Graveyard Shift', '00:00:00', '08:00:00'),
(6, '13:30:00', '13:00:00', N'System', '2024-01-01T00:00:00.0000000', 10, 10, NULL, NULL, CAST(0 AS bit), N'E', '17:00:00', N'Executive Shift', '09:00:00', '08:00:00');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ShiftId', N'BreakEndTime', N'BreakStartTime', N'CreatedBy', N'CreatedDate', N'EarlyLeaveAllowed', N'LateMarkAllowed', N'ModifiedBy', N'ModifiedDate', N'OverTimeAllowed', N'ShiftCode', N'ShiftEndTime', N'ShiftName', N'ShiftStartTime', N'TotalWorkingHours') AND [object_id] = OBJECT_ID(N'[ShiftAllocation]'))
    SET IDENTITY_INSERT [ShiftAllocation] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StateCode', N'IsSystemDefined', N'StateName') AND [object_id] = OBJECT_ID(N'[State]'))
    SET IDENTITY_INSERT [State] ON;
INSERT INTO [State] ([StateCode], [IsSystemDefined], [StateName])
VALUES (1, CAST(1 AS bit), N'JAMMU AND KASHMIR'),
(2, CAST(1 AS bit), N'HIMACHAL PRADESH'),
(3, CAST(1 AS bit), N'PUNJAB'),
(4, CAST(1 AS bit), N'CHANDIGARH'),
(5, CAST(1 AS bit), N'UTTARAKHAND'),
(6, CAST(1 AS bit), N'HARYANA'),
(7, CAST(1 AS bit), N'DELHI'),
(8, CAST(1 AS bit), N'RAJASTHAN'),
(9, CAST(1 AS bit), N'UTTAR PRADESH'),
(10, CAST(1 AS bit), N'BIHAR'),
(11, CAST(1 AS bit), N'SIKKIM'),
(12, CAST(1 AS bit), N'ARUNACHAL PRADESH'),
(13, CAST(1 AS bit), N'NAGALAND'),
(14, CAST(1 AS bit), N'MANIPUR'),
(15, CAST(1 AS bit), N'MIZORAM'),
(16, CAST(1 AS bit), N'TRIPURA'),
(17, CAST(1 AS bit), N'MEGHALAYA'),
(18, CAST(1 AS bit), N'ASSAM'),
(19, CAST(1 AS bit), N'WEST BENGAL'),
(20, CAST(1 AS bit), N'JHARKHAND'),
(21, CAST(1 AS bit), N'ODISHA'),
(22, CAST(1 AS bit), N'CHHATTISGARH'),
(23, CAST(1 AS bit), N'MADHYA PRADESH'),
(24, CAST(1 AS bit), N'GUJARAT'),
(25, CAST(1 AS bit), N'DAMAN AND DIU'),
(26, CAST(1 AS bit), N'DADRA AND NAGAR HAVELI'),
(27, CAST(1 AS bit), N'MAHARASHTRA'),
(29, CAST(1 AS bit), N'KARNATAKA'),
(30, CAST(1 AS bit), N'GOA'),
(31, CAST(1 AS bit), N'LAKSHADWEEP'),
(32, CAST(1 AS bit), N'KERALA'),
(33, CAST(1 AS bit), N'TAMIL NADU'),
(34, CAST(1 AS bit), N'PUDUCHERRY'),
(35, CAST(1 AS bit), N'ANDAMAN AND NICOBAR'),
(36, CAST(1 AS bit), N'TELANGANA'),
(37, CAST(1 AS bit), N'ANDHRA PRADESH'),
(38, CAST(1 AS bit), N'LADAKH'),
(96, CAST(1 AS bit), N'OTHER COUNTRIES'),
(97, CAST(1 AS bit), N'Other Territory'),
(99, CAST(1 AS bit), N'OTHER COUNTRIES');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StateCode', N'IsSystemDefined', N'StateName') AND [object_id] = OBJECT_ID(N'[State]'))
    SET IDENTITY_INSERT [State] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StoreId', N'CanAdd', N'CanIssue', N'CreatedBy', N'CreatedDate', N'IsSystemDefined', N'ModifiedBy', N'ModifiedDate', N'StoreDesc', N'StoreName') AND [object_id] = OBJECT_ID(N'[Stores]'))
    SET IDENTITY_INSERT [Stores] ON;
INSERT INTO [Stores] ([StoreId], [CanAdd], [CanIssue], [CreatedBy], [CreatedDate], [IsSystemDefined], [ModifiedBy], [ModifiedDate], [StoreDesc], [StoreName])
VALUES (1, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Central store for all incoming and outgoing materials.', N'MAIN STORE'),
(2, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Stores all materials received directly from vendors.', N'PURCHASE STORE'),
(3, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Used for storing items related to subcontract operations.', N'SUB-CONTRACT STORE'),
(4, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Used for managing labour-related tools and materials.', N'LABOUR STORE'),
(5, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Holds raw materials and components for internal production use.', N'PRODUCTION STORE'),
(6, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Stores all rejected or defective materials after quality checks.', N'REJECTION STORE'),
(7, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Stores items that need rework or correction before reuse.', N'REWORK STORE'),
(8, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Stores finished products ready for dispatch or delivery.', N'FINISH GOODS (FG) STORE'),
(9, CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(1 AS bit), NULL, NULL, N'Handles items tracked and moved via route cards in production.', N'ROUTECARD STORE');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'StoreId', N'CanAdd', N'CanIssue', N'CreatedBy', N'CreatedDate', N'IsSystemDefined', N'ModifiedBy', N'ModifiedDate', N'StoreDesc', N'StoreName') AND [object_id] = OBJECT_ID(N'[Stores]'))
    SET IDENTITY_INSERT [Stores] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UnitCode', N'IsSystemDefined', N'UnitDescription') AND [object_id] = OBJECT_ID(N'[UOM]'))
    SET IDENTITY_INSERT [UOM] ON;
INSERT INTO [UOM] ([UnitCode], [IsSystemDefined], [UnitDescription])
VALUES (N'BAG', CAST(1 AS bit), N'BAGS'),
(N'BAL', CAST(1 AS bit), N'BALE'),
(N'BDL', CAST(1 AS bit), N'BUNDLES'),
(N'BKL', CAST(1 AS bit), N'BUCKLES'),
(N'BOU', CAST(1 AS bit), N'BILLION OF UNITS'),
(N'BOX', CAST(1 AS bit), N'BOX'),
(N'BTL', CAST(1 AS bit), N'BOTTLES'),
(N'BUN', CAST(1 AS bit), N'BUNCHES'),
(N'CAN', CAST(1 AS bit), N'CANS'),
(N'CBM', CAST(1 AS bit), N'CUBIC METERS'),
(N'CCM', CAST(1 AS bit), N'CUBIC CENTIMETERS'),
(N'CMS', CAST(1 AS bit), N'CENTIMETERS'),
(N'CTN', CAST(1 AS bit), N'CARTONS'),
(N'DOZ', CAST(1 AS bit), N'DOZENS'),
(N'DRM', CAST(1 AS bit), N'DRUMS'),
(N'GGK', CAST(1 AS bit), N'GREAT GROSS'),
(N'GMS', CAST(1 AS bit), N'GRAMMES'),
(N'GRS', CAST(1 AS bit), N'GROSS'),
(N'GYD', CAST(1 AS bit), N'GROSS YARDS'),
(N'HRS', CAST(1 AS bit), N'HOURS'),
(N'KGS', CAST(1 AS bit), N'KILOGRAMS'),
(N'KLR', CAST(1 AS bit), N'KILOLITRE'),
(N'KME', CAST(1 AS bit), N'KILOMETRE'),
(N'LTR', CAST(1 AS bit), N'LITRES'),
(N'MLS', CAST(1 AS bit), N'MILLI LITRES'),
(N'MLT', CAST(1 AS bit), N'MILILITRE'),
(N'MM', CAST(1 AS bit), N'Mili Meter'),
(N'MTR', CAST(1 AS bit), N'METERS'),
(N'MTS', CAST(1 AS bit), N'METRIC TON'),
(N'NOS', CAST(1 AS bit), N'NUMBERS'),
(N'OTH', CAST(1 AS bit), N'OTHERS'),
(N'PAC', CAST(1 AS bit), N'PACKS'),
(N'PCS', CAST(1 AS bit), N'PIECES'),
(N'PRS', CAST(1 AS bit), N'PAIRS'),
(N'QTL', CAST(1 AS bit), N'QUINTAL'),
(N'ROL', CAST(1 AS bit), N'ROLLS'),
(N'SCM', CAST(1 AS bit), N'Square Centimeter'),
(N'SET', CAST(1 AS bit), N'SETS'),
(N'SQF', CAST(1 AS bit), N'SQUARE FEET'),
(N'SQM', CAST(1 AS bit), N'SQUARE METERS'),
(N'SQY', CAST(1 AS bit), N'SQUARE YARDS'),
(N'TBS', CAST(1 AS bit), N'TABLETS');
INSERT INTO [UOM] ([UnitCode], [IsSystemDefined], [UnitDescription])
VALUES (N'TGM', CAST(1 AS bit), N'TEN GROSS'),
(N'THD', CAST(1 AS bit), N'THOUSANDS'),
(N'TON', CAST(1 AS bit), N'TONNES'),
(N'TUB', CAST(1 AS bit), N'TUBES'),
(N'UGS', CAST(1 AS bit), N'US GALLONS'),
(N'UNT', CAST(1 AS bit), N'UNITS'),
(N'YDS', CAST(1 AS bit), N'YARDS');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UnitCode', N'IsSystemDefined', N'UnitDescription') AND [object_id] = OBJECT_ID(N'[UOM]'))
    SET IDENTITY_INSERT [UOM] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedBy', N'CreatedDate', N'EmailAppPassword', N'EmailId', N'EmailPortNo', N'EmailServerName', N'IsActive', N'IsViewOnly', N'LevelAuthorization', N'ModifiedBy', N'ModifiedDate', N'PhoneNumber', N'Role', N'StaffId', N'StateCodesCsv', N'UserName', N'UserPassword') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([UserId], [CreatedBy], [CreatedDate], [EmailAppPassword], [EmailId], [EmailPortNo], [EmailServerName], [IsActive], [IsViewOnly], [LevelAuthorization], [ModifiedBy], [ModifiedDate], [PhoneNumber], [Role], [StaffId], [StateCodesCsv], [UserName], [UserPassword])
VALUES (1, NULL, NULL, NULL, N'admin@example.com', NULL, NULL, CAST(1 AS bit), CAST(0 AS bit), CAST(0 AS bit), NULL, NULL, N'9999999999', 0, NULL, NULL, N'Administrator', N'AQAAAAIAAYagAAAAEBDHR4whgjIYMVkEU8I4FUjARxtH1DI/eoKgzld07jJ5NSwY+iIDLIiFRt7Q1YxcYQ==');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedBy', N'CreatedDate', N'EmailAppPassword', N'EmailId', N'EmailPortNo', N'EmailServerName', N'IsActive', N'IsViewOnly', N'LevelAuthorization', N'ModifiedBy', N'ModifiedDate', N'PhoneNumber', N'Role', N'StaffId', N'StateCodesCsv', N'UserName', N'UserPassword') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FormName', N'ScreenName', N'SlNo', N'StoreId') AND [object_id] = OBJECT_ID(N'[StoreMap]'))
    SET IDENTITY_INSERT [StoreMap] ON;
INSERT INTO [StoreMap] ([Id], [FormName], [ScreenName], [SlNo], [StoreId])
VALUES (1, N'GRNForm', N'GRN - Purchase', 1, 2),
(2, N'SCNQualityForm', N'Store Credit Note - Quality', 2, 1),
(3, N'PMIssueForm', N'Produced Material - Issue', 3, 1),
(4, N'PMReturnForm', N'Produced Material - Return', 4, 5),
(5, N'SCNProductionForm', N'Store Credit Note - Production', 5, 1),
(6, N'SalesDCForm', N'Sales DC Outwards - Manufacturing', 6, 1),
(7, N'LabourDCInForm', N'Labour DC Inwards', 7, 4),
(8, N'LabourDCOutForm', N'Labour DC Outwards', 8, 1),
(9, N'SCNLabourForm', N'Store Credit Note - Labour', 9, 1),
(10, N'SubContractDCForm', N'SubContract DC Outwards', 10, 1),
(11, N'SubConGRNForm', N'SubCon GRN', 11, 3),
(12, N'SubConSCNForm', N'SubCon Store Credit Note', 12, 1),
(13, N'SCNGeneralForm', N'Store Credit Note - General', 13, 1),
(14, N'MaterialIssueForm', N'Material Issue Note', 14, 1),
(15, N'InterStoreTransferForm', N'Inter Store Transfer', 15, 1),
(16, N'ToolCribIssueForm', N'Tool Crib Issue Note', 16, 1),
(17, N'ToolCribReturnForm', N'Tool Crib Return Note', 17, 1),
(18, N'PurchaseReqForm', N'Purchase Requisition', 18, 1),
(19, N'PMIssueAssyForm', N'Produced Material Issue (IWO) Assy', 19, 1),
(20, N'PMReturnAssyForm', N'Produced Material Return (GRN) Assy', 20, 5),
(21, N'SCNProductionAssyForm', N'Store Credit Note - Production (GRN) Assy', 21, 1),
(22, N'ProdLogIssueForm', N'Production Log Issue Store', 22, 1),
(23, N'ProdLogReturnForm', N'Production Log Return Store', 23, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FormName', N'ScreenName', N'SlNo', N'StoreId') AND [object_id] = OBJECT_ID(N'[StoreMap]'))
    SET IDENTITY_INSERT [StoreMap] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] ON;
INSERT INTO [UserRights] ([Id], [CanCreate], [CanDelete], [CanEdit], [CanView], [CreatedBy], [CreatedDate], [IsHide], [Remarks], [ScreenCode], [UpdatedBy], [UpdatedDate], [UserId])
VALUES (1, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 1, NULL, NULL, 1),
(2, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 2, NULL, NULL, 1),
(3, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 3, NULL, NULL, 1),
(4, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 4, NULL, NULL, 1),
(5, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 5, NULL, NULL, 1),
(6, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 6, NULL, NULL, 1),
(7, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 7, NULL, NULL, 1),
(8, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 8, NULL, NULL, 1),
(9, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 9, NULL, NULL, 1),
(10, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 10, NULL, NULL, 1),
(11, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 11, NULL, NULL, 1),
(12, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 12, NULL, NULL, 1),
(13, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 13, NULL, NULL, 1),
(14, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 14, NULL, NULL, 1),
(15, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 15, NULL, NULL, 1),
(16, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 16, NULL, NULL, 1),
(17, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 17, NULL, NULL, 1),
(18, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 18, NULL, NULL, 1),
(19, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 19, NULL, NULL, 1),
(20, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 20, NULL, NULL, 1),
(21, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 21, NULL, NULL, 1),
(22, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 22, NULL, NULL, 1),
(23, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 23, NULL, NULL, 1),
(24, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 24, NULL, NULL, 1),
(25, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 25, NULL, NULL, 1),
(26, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 26, NULL, NULL, 1),
(27, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 27, NULL, NULL, 1),
(28, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 28, NULL, NULL, 1),
(29, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 29, NULL, NULL, 1),
(30, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 30, NULL, NULL, 1),
(31, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 31, NULL, NULL, 1),
(32, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 32, NULL, NULL, 1),
(33, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 33, NULL, NULL, 1),
(34, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 34, NULL, NULL, 1),
(35, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 35, NULL, NULL, 1),
(36, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 36, NULL, NULL, 1),
(37, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 37, NULL, NULL, 1),
(38, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 38, NULL, NULL, 1),
(39, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 39, NULL, NULL, 1),
(40, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 40, NULL, NULL, 1),
(41, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 41, NULL, NULL, 1),
(42, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 42, NULL, NULL, 1);
INSERT INTO [UserRights] ([Id], [CanCreate], [CanDelete], [CanEdit], [CanView], [CreatedBy], [CreatedDate], [IsHide], [Remarks], [ScreenCode], [UpdatedBy], [UpdatedDate], [UserId])
VALUES (43, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 43, NULL, NULL, 1),
(44, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 44, NULL, NULL, 1),
(45, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 45, NULL, NULL, 1),
(46, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 46, NULL, NULL, 1),
(47, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 47, NULL, NULL, 1),
(48, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 48, NULL, NULL, 1),
(49, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 49, NULL, NULL, 1),
(50, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 50, NULL, NULL, 1),
(51, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 51, NULL, NULL, 1),
(52, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 52, NULL, NULL, 1),
(53, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 53, NULL, NULL, 1),
(54, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 54, NULL, NULL, 1),
(55, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 55, NULL, NULL, 1),
(56, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 56, NULL, NULL, 1),
(57, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 57, NULL, NULL, 1),
(58, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 58, NULL, NULL, 1),
(59, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 59, NULL, NULL, 1),
(60, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 60, NULL, NULL, 1),
(61, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 61, NULL, NULL, 1),
(62, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 62, NULL, NULL, 1),
(63, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 63, NULL, NULL, 1),
(64, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 64, NULL, NULL, 1),
(65, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 65, NULL, NULL, 1),
(66, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 66, NULL, NULL, 1),
(67, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 67, NULL, NULL, 1),
(68, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 68, NULL, NULL, 1),
(69, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 69, NULL, NULL, 1),
(70, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 70, NULL, NULL, 1),
(71, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 71, NULL, NULL, 1),
(72, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 72, NULL, NULL, 1),
(73, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 73, NULL, NULL, 1),
(74, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 74, NULL, NULL, 1),
(75, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 75, NULL, NULL, 1),
(76, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 76, NULL, NULL, 1),
(77, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 77, NULL, NULL, 1),
(78, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 78, NULL, NULL, 1),
(79, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 79, NULL, NULL, 1),
(80, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 80, NULL, NULL, 1),
(81, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 81, NULL, NULL, 1),
(82, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 82, NULL, NULL, 1),
(83, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 83, NULL, NULL, 1),
(84, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 84, NULL, NULL, 1);
INSERT INTO [UserRights] ([Id], [CanCreate], [CanDelete], [CanEdit], [CanView], [CreatedBy], [CreatedDate], [IsHide], [Remarks], [ScreenCode], [UpdatedBy], [UpdatedDate], [UserId])
VALUES (85, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 85, NULL, NULL, 1),
(86, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 86, NULL, NULL, 1),
(87, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 87, NULL, NULL, 1),
(88, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 88, NULL, NULL, 1),
(89, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 89, NULL, NULL, 1),
(90, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 90, NULL, NULL, 1),
(91, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 91, NULL, NULL, 1),
(92, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 92, NULL, NULL, 1),
(93, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 93, NULL, NULL, 1),
(94, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 94, NULL, NULL, 1),
(95, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 95, NULL, NULL, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] OFF;

CREATE INDEX [IX_ApprovalHistory_ActionDate] ON [ApprovalHistory] ([ActionDate]);

CREATE INDEX [IX_ApprovalHistory_RecordId] ON [ApprovalHistory] ([RecordId]);

CREATE INDEX [IX_AssemblyModify_AssyId] ON [AssemblyModify] ([AssyId]);

CREATE INDEX [IX_AssemblyModify_ItemId] ON [AssemblyModify] ([ItemId]);

CREATE INDEX [IX_AssemblyModify_ProcessId] ON [AssemblyModify] ([ProcessId]);

CREATE INDEX [IX_AssemblyPoComponentTracker_AssyId] ON [AssemblyPoComponentTracker] ([AssyId]);

CREATE INDEX [IX_AssemblyPoComponentTracker_ComponentId] ON [AssemblyPoComponentTracker] ([ComponentId]);

CREATE INDEX [IX_AssemblyPoComponentTracker_MfgPoPoId] ON [AssemblyPoComponentTracker] ([MfgPoPoId]);

CREATE INDEX [IX_AssemblyPoComponentTracker_PoSubId] ON [AssemblyPoComponentTracker] ([PoSubId]);

CREATE UNIQUE INDEX [IX_AssmblyDef_AssmblyID_ItemId] ON [AssmblyDef] ([AssmblyID], [ItemId]);

CREATE INDEX [IX_AssmblyDef_CostId] ON [AssmblyDef] ([CostId]);

CREATE INDEX [IX_AssmblyDef_ItemId] ON [AssmblyDef] ([ItemId]);

CREATE INDEX [IX_AssmblyDef_ProcessId] ON [AssmblyDef] ([ProcessId]);

CREATE INDEX [IX_BreakdownMaintenance_MachineId] ON [BreakdownMaintenance] ([MachineId]);

CREATE INDEX [IX_CalibrationHistory_InstrumentId] ON [CalibrationHistory] ([InstrumentId]);

CREATE INDEX [IX_CompanyDetails_CurrencyCode] ON [CompanyDetails] ([CurrencyCode]);

CREATE INDEX [IX_CompanyDetails_StateCode] ON [CompanyDetails] ([StateCode]);

CREATE INDEX [IX_CompMaster_CompItemId] ON [CompMaster] ([CompItemId]);

CREATE INDEX [IX_CompMaster_RMId] ON [CompMaster] ([RMId]);

CREATE INDEX [IX_ContactPerson_CustId] ON [ContactPerson] ([CustId]);

CREATE INDEX [IX_ContactPerson_LeadId] ON [ContactPerson] ([LeadId]);

CREATE INDEX [IX_ContractReview_PoId] ON [ContractReview] ([PoId]);

CREATE INDEX [IX_ContractReviewSub_Id] ON [ContractReviewSub] ([Id]);

CREATE INDEX [IX_ContractReviewSub_ItemId] ON [ContractReviewSub] ([ItemId]);

CREATE INDEX [IX_CostCenter_CustId] ON [CostCenter] ([CustId]);

CREATE INDEX [IX_CostCenter_ProjectTypeId] ON [CostCenter] ([ProjectTypeId]);

CREATE INDEX [IX_CurrencyToday_CurrId] ON [CurrencyToday] ([CurrId]);

CREATE INDEX [IX_Customer_CurrId] ON [Customer] ([CurrId]);

CREATE INDEX [IX_Customer_StateId] ON [Customer] ([StateId]);

CREATE INDEX [IX_CustomerIndirect_CustId] ON [CustomerIndirect] ([CustId]);

CREATE INDEX [IX_DailyLeaveRecord_LeaveApplicationID] ON [DailyLeaveRecord] ([LeaveApplicationID]);

CREATE INDEX [IX_EmployeeLeaveBalance_EmployeeID] ON [EmployeeLeaveBalance] ([EmployeeID]);

CREATE INDEX [IX_EmployeeLeaveBalance_LeaveTypeId] ON [EmployeeLeaveBalance] ([LeaveTypeId]);

CREATE INDEX [IX_EnquiryFeasibility_CustId] ON [EnquiryFeasibility] ([CustId]);

CREATE INDEX [IX_EnquiryFeasibility_RefEnqId] ON [EnquiryFeasibility] ([RefEnqId]);

CREATE INDEX [IX_EnquiryFeasibilitySub_FesId] ON [EnquiryFeasibilitySub] ([FesId]);

CREATE INDEX [IX_EnquiryFeasibilitySub_ItemId] ON [EnquiryFeasibilitySub] ([ItemId]);

CREATE INDEX [IX_EnquiryPurchasesub_CostCenterId] ON [EnquiryPurchasesub] ([CostCenterId]);

CREATE INDEX [IX_EnquiryPurchasesub_EnquiryId] ON [EnquiryPurchasesub] ([EnquiryId]);

CREATE INDEX [IX_EnquiryPurchasesub_ItemId] ON [EnquiryPurchasesub] ([ItemId]);

CREATE INDEX [IX_EnquiryPurchasesub_RefMReqSubId] ON [EnquiryPurchasesub] ([RefMReqSubId]);

CREATE INDEX [IX_EnquiryPurchaseVendorAssign_EnquiryId] ON [EnquiryPurchaseVendorAssign] ([EnquiryId]);

CREATE INDEX [IX_EnquiryPurchaseVendorAssign_EnquirySubId] ON [EnquiryPurchaseVendorAssign] ([EnquirySubId]);

CREATE INDEX [IX_EnquiryPurchaseVendorAssign_VendorCode] ON [EnquiryPurchaseVendorAssign] ([VendorCode]);

CREATE INDEX [IX_EnquirySales_CustId] ON [EnquirySales] ([CustId]);

CREATE INDEX [IX_EnquirySalesSub_CostCenterId] ON [EnquirySalesSub] ([CostCenterId]);

CREATE INDEX [IX_EnquirySalesSub_EnquiryId] ON [EnquirySalesSub] ([EnquiryId]);

CREATE INDEX [IX_EnquirySalesSub_ItemId] ON [EnquirySalesSub] ([ItemId]);

CREATE INDEX [IX_ExpInv_CurrId] ON [ExpInv] ([CurrId]);

CREATE INDEX [IX_ExpInv_CustId] ON [ExpInv] ([CustId]);

CREATE INDEX [IX_ExpInv_ShipAddrsId] ON [ExpInv] ([ShipAddrsId]);

CREATE INDEX [IX_ExpInv_StoreIssId] ON [ExpInv] ([StoreIssId]);

CREATE INDEX [IX_ExpInvSub_CostId] ON [ExpInvSub] ([CostId]);

CREATE INDEX [IX_ExpInvSub_ExpInvId] ON [ExpInvSub] ([ExpInvId]);

CREATE INDEX [IX_ExpInvSub_ItemId] ON [ExpInvSub] ([ItemId]);

CREATE INDEX [IX_ExpInvSub_RefDcSubId] ON [ExpInvSub] ([RefDcSubId]);

CREATE INDEX [IX_ExpInvSub_RefPoSubId] ON [ExpInvSub] ([RefPoSubId]);

CREATE INDEX [IX_FinalInspection_CustId] ON [FinalInspection] ([CustId]);

CREATE INDEX [IX_FinalInspection_ItemId] ON [FinalInspection] ([ItemId]);

CREATE INDEX [IX_FinalInspection_RefMfgDcSubID] ON [FinalInspection] ([RefMfgDcSubID]);

CREATE INDEX [IX_FinalInspectionRef_ItemID] ON [FinalInspectionRef] ([ItemID]);

CREATE INDEX [IX_GroupingSub_Factors] ON [GroupingSub] ([Factors]);

CREATE INDEX [IX_GroupingSub_GroupingId] ON [GroupingSub] ([GroupingId]);

CREATE INDEX [IX_GroupingSub_Processid] ON [GroupingSub] ([Processid]);

CREATE INDEX [IX_IncomingInspectionRef_ItemID] ON [IncomingInspectionRef] ([ItemID]);

CREATE INDEX [IX_IncomingInspections_ItemId] ON [IncomingInspections] ([ItemId]);

CREATE INDEX [IX_IncomingInspections_ProcessId] ON [IncomingInspections] ([ProcessId]);

CREATE INDEX [IX_IncomingInspections_ProductionLogId] ON [IncomingInspections] ([ProductionLogId]);

CREATE INDEX [IX_IncomingInspections_RefProductionAssyGRNSubId] ON [IncomingInspections] ([RefProductionAssyGRNSubId]);

CREATE INDEX [IX_IncomingInspections_RefProductionCompGRNSubId] ON [IncomingInspections] ([RefProductionCompGRNSubId]);

CREATE INDEX [IX_IncomingInspections_RefPurchaseGRNSubId] ON [IncomingInspections] ([RefPurchaseGRNSubId]);

CREATE INDEX [IX_InspectionRef_ItemID] ON [InspectionRef] ([ItemID]);

CREATE INDEX [IX_InstrumentDetails_ItemId] ON [InstrumentDetails] ([ItemId]);

CREATE INDEX [IX_Item_CategoryCode] ON [Item] ([CategoryCode]);

CREATE INDEX [IX_Item_CreatedDate] ON [Item] ([CreatedDate]);

CREATE INDEX [IX_Item_Hide] ON [Item] ([Hide]);

CREATE INDEX [IX_Item_Hide_CreatedDate] ON [Item] ([Hide], [CreatedDate]);

CREATE INDEX [IX_Item_ItemCode] ON [Item] ([ItemCode]);

CREATE INDEX [IX_Item_ItemName] ON [Item] ([ItemName]);

CREATE INDEX [IX_Item_MeasureUnit] ON [Item] ([MeasureUnit]);

CREATE INDEX [IX_Item_RmId] ON [Item] ([RmId]);

CREATE INDEX [IX_ItemProductAssign_CustId] ON [ItemProductAssign] ([CustId]);

CREATE INDEX [IX_ItemProductAssign_ItemId] ON [ItemProductAssign] ([ItemId]);

CREATE INDEX [IX_ItemSub_CustomerId] ON [ItemSub] ([CustomerId]);

CREATE INDEX [IX_ItemSub_ItemId] ON [ItemSub] ([ItemId]);

CREATE INDEX [IX_ItemSub_VendorId] ON [ItemSub] ([VendorId]);

CREATE INDEX [IX_JobOrder_AssyId] ON [JobOrder] ([AssyId]);

CREATE INDEX [IX_JobOrder_CustId] ON [JobOrder] ([CustId]);

CREATE INDEX [IX_JobOrder_ParentJobId] ON [JobOrder] ([ParentJobId]);

CREATE INDEX [IX_JobOrder_RefPoId] ON [JobOrder] ([RefPoId]);

CREATE INDEX [IX_JobOrder_RefPoSubId] ON [JobOrder] ([RefPoSubId]);

CREATE INDEX [IX_JobOrderSub_CostId] ON [JobOrderSub] ([CostId]);

CREATE INDEX [IX_JobOrderSub_ItemId] ON [JobOrderSub] ([ItemId]);

CREATE INDEX [IX_JobOrderSub_JobId] ON [JobOrderSub] ([JobId]);

CREATE INDEX [IX_LabInv_CurrId] ON [LabInv] ([CurrId]);

CREATE INDEX [IX_LabInv_CustId] ON [LabInv] ([CustId]);

CREATE INDEX [IX_LabInv_ShipAddrsId] ON [LabInv] ([ShipAddrsId]);

CREATE INDEX [IX_LabInv_TermsId] ON [LabInv] ([TermsId]);

CREATE INDEX [IX_LabInvSub_CostId] ON [LabInvSub] ([CostId]);

CREATE INDEX [IX_LabInvSub_ItemId] ON [LabInvSub] ([ItemId]);

CREATE INDEX [IX_LabInvSub_LabInvId] ON [LabInvSub] ([LabInvId]);

CREATE INDEX [IX_LabInvSub_LabourDcOutgoingSubDcSubId] ON [LabInvSub] ([LabourDcOutgoingSubDcSubId]);

CREATE INDEX [IX_LabourDcOutgoing_CustId] ON [LabourDcOutgoing] ([CustId]);

CREATE INDEX [IX_LabourDcOutgoing_ShippingId] ON [LabourDcOutgoing] ([ShippingId]);

CREATE INDEX [IX_LabourDcOutgoing_StoreIssId] ON [LabourDcOutgoing] ([StoreIssId]);

CREATE INDEX [IX_LabourDcOutgoingSub_CostId] ON [LabourDcOutgoingSub] ([CostId]);

CREATE INDEX [IX_LabourDcOutgoingSub_DcId] ON [LabourDcOutgoingSub] ([DcId]);

CREATE INDEX [IX_LabourDcOutgoingSub_ItemId] ON [LabourDcOutgoingSub] ([ItemId]);

CREATE INDEX [IX_LabourDcOutgoingSub_RefGRNSubId] ON [LabourDcOutgoingSub] ([RefGRNSubId]);

CREATE INDEX [IX_LabourDcOutgoingSub_RefPoSubId] ON [LabourDcOutgoingSub] ([RefPoSubId]);

CREATE INDEX [IX_LabourDcOutgoingSub_RefSCNSubId] ON [LabourDcOutgoingSub] ([RefSCNSubId]);

CREATE INDEX [IX_LabourDcReturnCompTrack_ItemIdIn] ON [LabourDcReturnCompTrack] ([ItemIdIn]);

CREATE INDEX [IX_LabourDcReturnCompTrack_ItemIdOut] ON [LabourDcReturnCompTrack] ([ItemIdOut]);

CREATE INDEX [IX_LabourDcReturnCompTrack_LabourDcOutgoingDcId] ON [LabourDcReturnCompTrack] ([LabourDcOutgoingDcId]);

CREATE INDEX [IX_LabourDcReturnCompTrack_RefDcSubId] ON [LabourDcReturnCompTrack] ([RefDcSubId]);

CREATE INDEX [IX_LabourDcReturnCompTrack_RefGRNSubId] ON [LabourDcReturnCompTrack] ([RefGRNSubId]);

CREATE INDEX [IX_LabourDcReturnCompTrack_RefPoSubId] ON [LabourDcReturnCompTrack] ([RefPoSubId]);

CREATE INDEX [IX_LabourDcReturnCompTrack_RefSCNSubId] ON [LabourDcReturnCompTrack] ([RefSCNSubId]);

CREATE INDEX [IX_LabourGRN_AddStoreId] ON [LabourGRN] ([AddStoreId]);

CREATE INDEX [IX_LabourGRN_CustId] ON [LabourGRN] ([CustId]);

CREATE INDEX [IX_LabourGRNSub_CostId] ON [LabourGRNSub] ([CostId]);

CREATE INDEX [IX_LabourGRNSub_GRNId] ON [LabourGRNSub] ([GRNId]);

CREATE INDEX [IX_LabourGRNSub_ItemId] ON [LabourGRNSub] ([ItemId]);

CREATE INDEX [IX_LabourGRNSub_RefPoSubId] ON [LabourGRNSub] ([RefPoSubId]);

CREATE INDEX [IX_LabourSCN_CustId] ON [LabourSCN] ([CustId]);

CREATE INDEX [IX_LabourSCN_StoreIssId] ON [LabourSCN] ([StoreIssId]);

CREATE INDEX [IX_LabourSCN_StoreIssueStoreId] ON [LabourSCN] ([StoreIssueStoreId]);

CREATE INDEX [IX_LabourSCNSub_CostId] ON [LabourSCNSub] ([CostId]);

CREATE INDEX [IX_LabourSCNSub_ItemId] ON [LabourSCNSub] ([ItemId]);

CREATE INDEX [IX_LabourSCNSub_RefGRNSubId] ON [LabourSCNSub] ([RefGRNSubId]);

CREATE INDEX [IX_LabourSCNSub_SCNId] ON [LabourSCNSub] ([SCNId]);

CREATE INDEX [IX_Leads_CurrId] ON [Leads] ([CurrId]);

CREATE INDEX [IX_Leads_StateId] ON [Leads] ([StateId]);

CREATE INDEX [IX_LeaveApplication_EmployeeID] ON [LeaveApplication] ([EmployeeID]);

CREATE INDEX [IX_LeaveApplication_LeaveTypeId] ON [LeaveApplication] ([LeaveTypeId]);

CREATE INDEX [IX_MaintenanceSchedule_MachineId] ON [MaintenanceSchedule] ([MachineId]);

CREATE INDEX [IX_MasterInspection_ItemId] ON [MasterInspection] ([ItemId]);

CREATE INDEX [IX_MasterInspection_ProcessId] ON [MasterInspection] ([ProcessId]);

CREATE INDEX [IX_MaterialIssNote_AssyId] ON [MaterialIssNote] ([AssyId]);

CREATE INDEX [IX_MaterialIssNote_CostId] ON [MaterialIssNote] ([CostId]);

CREATE INDEX [IX_MaterialIssNote_StoreIssId] ON [MaterialIssNote] ([StoreIssId]);

CREATE INDEX [IX_MaterialIssNote_SubAssyId] ON [MaterialIssNote] ([SubAssyId]);

CREATE INDEX [IX_MaterialIssNote_SubAssyId2] ON [MaterialIssNote] ([SubAssyId2]);

CREATE INDEX [IX_MaterialIssNote_SubAssyId3] ON [MaterialIssNote] ([SubAssyId3]);

CREATE INDEX [IX_MaterialIssNoteSub_CostId] ON [MaterialIssNoteSub] ([CostId]);

CREATE INDEX [IX_MaterialIssNoteSub_ItemId] ON [MaterialIssNoteSub] ([ItemId]);

CREATE INDEX [IX_MaterialIssNoteSub_MINId] ON [MaterialIssNoteSub] ([MINId]);

CREATE INDEX [IX_MaterialReqSub_CostId] ON [MaterialReqSub] ([CostId]);

CREATE INDEX [IX_MaterialReqSub_CustId] ON [MaterialReqSub] ([CustId]);

CREATE INDEX [IX_MaterialReqSub_ItemId] ON [MaterialReqSub] ([ItemId]);

CREATE INDEX [IX_MaterialReqSub_MreqId] ON [MaterialReqSub] ([MreqId]);

CREATE INDEX [IX_MaterialReqSub_RefBomId] ON [MaterialReqSub] ([RefBomId]);

CREATE INDEX [IX_MaterialReqSub_RefPoId] ON [MaterialReqSub] ([RefPoId]);

CREATE INDEX [IX_MaterialReqSub_RefPoSubId] ON [MaterialReqSub] ([RefPoSubId]);

CREATE INDEX [IX_MaterialReqSub_VendorCode] ON [MaterialReqSub] ([VendorCode]);

CREATE INDEX [IX_MfgDc_CustId] ON [MfgDc] ([CustId]);

CREATE INDEX [IX_MfgDc_IssueStoreId] ON [MfgDc] ([IssueStoreId]);

CREATE INDEX [IX_MfgDc_ShippingId] ON [MfgDc] ([ShippingId]);

CREATE INDEX [IX_MfgDc_VendorCode] ON [MfgDc] ([VendorCode]);

CREATE INDEX [IX_MfgDcSub_CostId] ON [MfgDcSub] ([CostId]);

CREATE INDEX [IX_MfgDcSub_DcId] ON [MfgDcSub] ([DcId]);

CREATE INDEX [IX_MfgDcSub_InspectId] ON [MfgDcSub] ([InspectId]);

CREATE INDEX [IX_MfgDcSub_ItemId] ON [MfgDcSub] ([ItemId]);

CREATE INDEX [IX_MfgDcSub_RefPoSubId] ON [MfgDcSub] ([RefPoSubId]);

CREATE INDEX [IX_MfgDcSub_RefSCNSubId] ON [MfgDcSub] ([RefSCNSubId]);

CREATE INDEX [IX_MfgInv_CurrId] ON [MfgInv] ([CurrId]);

CREATE INDEX [IX_MfgInv_CustId] ON [MfgInv] ([CustId]);

CREATE INDEX [IX_MfgInv_ShipAddrsId] ON [MfgInv] ([ShipAddrsId]);

CREATE INDEX [IX_MfgInv_StoreIssId] ON [MfgInv] ([StoreIssId]);

CREATE INDEX [IX_MfgInvSub_CostId] ON [MfgInvSub] ([CostId]);

CREATE INDEX [IX_MfgInvSub_InvId] ON [MfgInvSub] ([InvId]);

CREATE INDEX [IX_MfgInvSub_ItemId] ON [MfgInvSub] ([ItemId]);

CREATE INDEX [IX_MfgInvSub_RefDcSubId] ON [MfgInvSub] ([RefDcSubId]);

CREATE INDEX [IX_MfgInvSub_RefPoSubId] ON [MfgInvSub] ([RefPoSubId]);

CREATE INDEX [IX_MfgPo_CurrId] ON [MfgPo] ([CurrId]);

CREATE INDEX [IX_MfgPo_CustId] ON [MfgPo] ([CustId]);

CREATE INDEX [IX_MfgPo_PoTypeId] ON [MfgPo] ([PoTypeId]);

CREATE INDEX [IX_MfgPo_ShipAddrsId] ON [MfgPo] ([ShipAddrsId]);

CREATE INDEX [IX_MfgPoSub_CostId] ON [MfgPoSub] ([CostId]);

CREATE INDEX [IX_MfgPoSub_ItemId] ON [MfgPoSub] ([ItemId]);

CREATE INDEX [IX_MfgPoSub_PoId] ON [MfgPoSub] ([PoId]);

CREATE INDEX [IX_MfgPoSub_RefQuoteSubId] ON [MfgPoSub] ([RefQuoteSubId]);

CREATE INDEX [IX_MfgQuote_CurrId] ON [MfgQuote] ([CurrId]);

CREATE INDEX [IX_MfgQuote_CustId] ON [MfgQuote] ([CustId]);

CREATE UNIQUE INDEX [IX_MfgQuote_QuoteNo_Suffix] ON [MfgQuote] ([QuoteNo], [Suffix]);

CREATE INDEX [IX_MfgQuote_ShipAddrsId] ON [MfgQuote] ([ShipAddrsId]);

CREATE INDEX [IX_MfgQuote_TermsId] ON [MfgQuote] ([TermsId]);

CREATE INDEX [IX_MfgQuoteSub_CostId] ON [MfgQuoteSub] ([CostId]);

CREATE INDEX [IX_MfgQuoteSub_ItemId] ON [MfgQuoteSub] ([ItemId]);

CREATE INDEX [IX_MfgQuoteSub_QuoteId] ON [MfgQuoteSub] ([QuoteId]);

CREATE INDEX [IX_MfgQuoteSub_RefEnqSubId] ON [MfgQuoteSub] ([RefEnqSubId]);

CREATE INDEX [IX_PerformaInv_BankId] ON [PerformaInv] ([BankId]);

CREATE INDEX [IX_PerformaInv_CurrId] ON [PerformaInv] ([CurrId]);

CREATE INDEX [IX_PerformaInv_CustId] ON [PerformaInv] ([CustId]);

CREATE INDEX [IX_PerformaInv_ShipAddrsId] ON [PerformaInv] ([ShipAddrsId]);

CREATE INDEX [IX_PerformaInvSub_CostId] ON [PerformaInvSub] ([CostId]);

CREATE INDEX [IX_PerformaInvSub_InvId] ON [PerformaInvSub] ([InvId]);

CREATE INDEX [IX_PerformaInvSub_ItemId] ON [PerformaInvSub] ([ItemId]);

CREATE INDEX [IX_PerformaInvSub_RefPoSubId] ON [PerformaInvSub] ([RefPoSubId]);

CREATE INDEX [IX_ProcessFlowChart_CompItemId] ON [ProcessFlowChart] ([CompItemId]);

CREATE INDEX [IX_ProcessFlowChart_Id] ON [ProcessFlowChart] ([Id]);

CREATE INDEX [IX_ProcessFlowChart_MachId] ON [ProcessFlowChart] ([MachId]);

CREATE INDEX [IX_ProcessFlowChart_ProcId] ON [ProcessFlowChart] ([ProcId]);

CREATE INDEX [IX_ProcessFlowChart_RMId] ON [ProcessFlowChart] ([RMId]);

CREATE INDEX [IX_ProcessFlowChart_ScrapEndBit] ON [ProcessFlowChart] ([ScrapEndBit]);

CREATE INDEX [IX_ProcessFlowChart_VendorCode] ON [ProcessFlowChart] ([VendorCode]);

CREATE INDEX [IX_ProductionIssueAssy_StoreIssId] ON [ProductionIssueAssy] ([StoreIssId]);

CREATE INDEX [IX_ProductionIssueAssySub_AssyId] ON [ProductionIssueAssySub] ([AssyId]);

CREATE INDEX [IX_ProductionIssueAssySub_CostId] ON [ProductionIssueAssySub] ([CostId]);

CREATE INDEX [IX_ProductionIssueAssySub_IssueId] ON [ProductionIssueAssySub] ([IssueId]);

CREATE INDEX [IX_ProductionIssueAssySub_ItemId] ON [ProductionIssueAssySub] ([ItemId]);

CREATE INDEX [IX_ProductionIssueAssySub_RefJobId] ON [ProductionIssueAssySub] ([RefJobId]);

CREATE INDEX [IX_ProductionIssueAssySub_RefJobOrderSubId] ON [ProductionIssueAssySub] ([RefJobOrderSubId]);

CREATE INDEX [IX_ProductionIssueComp_CustId] ON [ProductionIssueComp] ([CustId]);

CREATE INDEX [IX_ProductionIssueComp_StoreIssId] ON [ProductionIssueComp] ([StoreIssId]);

CREATE INDEX [IX_ProductionIssueCompSub_CostId] ON [ProductionIssueCompSub] ([CostId]);

CREATE INDEX [IX_ProductionIssueCompSub_IssueId] ON [ProductionIssueCompSub] ([IssueId]);

CREATE INDEX [IX_ProductionIssueCompSub_ItemId] ON [ProductionIssueCompSub] ([ItemId]);

CREATE INDEX [IX_ProductionIssueCompSub_MachineId] ON [ProductionIssueCompSub] ([MachineId]);

CREATE INDEX [IX_ProductionIssueCompSub_ProcessId] ON [ProductionIssueCompSub] ([ProcessId]);

CREATE INDEX [IX_ProductionIssueCompSub_RcSubId] ON [ProductionIssueCompSub] ([RcSubId]);

CREATE INDEX [IX_ProductionIssueCompSub_RefPoSubId] ON [ProductionIssueCompSub] ([RefPoSubId]);

CREATE INDEX [IX_ProductionLog_AddStoreId] ON [ProductionLog] ([AddStoreId]);

CREATE INDEX [IX_ProductionLog_CostId] ON [ProductionLog] ([CostId]);

CREATE INDEX [IX_ProductionLog_CustId] ON [ProductionLog] ([CustId]);

CREATE UNIQUE INDEX [IX_ProductionLog_InspectId] ON [ProductionLog] ([InspectId]) WHERE [InspectId] IS NOT NULL;

CREATE INDEX [IX_ProductionLog_IssueStoreId] ON [ProductionLog] ([IssueStoreId]);

CREATE INDEX [IX_ProductionLog_ItemIdIn] ON [ProductionLog] ([ItemIdIn]);

CREATE INDEX [IX_ProductionLog_ItemIdOut] ON [ProductionLog] ([ItemIdOut]);

CREATE INDEX [IX_ProductionLog_MachineId] ON [ProductionLog] ([MachineId]);

CREATE INDEX [IX_ProductionLog_ProcessId] ON [ProductionLog] ([ProcessId]);

CREATE INDEX [IX_ProductionLog_RCId] ON [ProductionLog] ([RCId]);

CREATE INDEX [IX_ProductionLog_RCProcessId] ON [ProductionLog] ([RCProcessId]);

CREATE INDEX [IX_ProductionLog_RewProcessId] ON [ProductionLog] ([RewProcessId]);

CREATE INDEX [IX_ProductionLog_ShiftId] ON [ProductionLog] ([ShiftId]);

CREATE INDEX [IX_ProductionLogSub_LogId] ON [ProductionLogSub] ([LogId]);

CREATE INDEX [IX_ProductionLogSub_ProductionStopageSettingsId] ON [ProductionLogSub] ([ProductionStopageSettingsId]);

CREATE INDEX [IX_ProductionReturnAssy_AddStoreId] ON [ProductionReturnAssy] ([AddStoreId]);

CREATE INDEX [IX_ProductionReturnAssySub_CostId] ON [ProductionReturnAssySub] ([CostId]);

CREATE INDEX [IX_ProductionReturnAssySub_InspectId] ON [ProductionReturnAssySub] ([InspectId]);

CREATE INDEX [IX_ProductionReturnAssySub_ItemId] ON [ProductionReturnAssySub] ([ItemId]);

CREATE INDEX [IX_ProductionReturnAssySub_RefIssueSubId] ON [ProductionReturnAssySub] ([RefIssueSubId]);

CREATE INDEX [IX_ProductionReturnAssySub_RefJobOrderId] ON [ProductionReturnAssySub] ([RefJobOrderId]);

CREATE INDEX [IX_ProductionReturnAssySub_ReturnId] ON [ProductionReturnAssySub] ([ReturnId]);

CREATE INDEX [IX_ProductionReturnAssyTrack_IssueItemId] ON [ProductionReturnAssyTrack] ([IssueItemId]);

CREATE INDEX [IX_ProductionReturnAssyTrack_ProductionReturnAssyReturnId] ON [ProductionReturnAssyTrack] ([ProductionReturnAssyReturnId]);

CREATE INDEX [IX_ProductionReturnAssyTrack_RefIssueSubId] ON [ProductionReturnAssyTrack] ([RefIssueSubId]);

CREATE INDEX [IX_ProductionReturnAssyTrack_RefJobOrderId] ON [ProductionReturnAssyTrack] ([RefJobOrderId]);

CREATE INDEX [IX_ProductionReturnAssyTrack_RefReturnSubId] ON [ProductionReturnAssyTrack] ([RefReturnSubId]);

CREATE INDEX [IX_ProductionReturnAssyTrack_ReturnItemId] ON [ProductionReturnAssyTrack] ([ReturnItemId]);

CREATE INDEX [IX_ProductionReturnComp_AddStoreId] ON [ProductionReturnComp] ([AddStoreId]);

CREATE INDEX [IX_ProductionReturnComp_CustId] ON [ProductionReturnComp] ([CustId]);

CREATE INDEX [IX_ProductionReturnCompSub_CostId] ON [ProductionReturnCompSub] ([CostId]);

CREATE INDEX [IX_ProductionReturnCompSub_InspectId] ON [ProductionReturnCompSub] ([InspectId]);

CREATE INDEX [IX_ProductionReturnCompSub_ItemId] ON [ProductionReturnCompSub] ([ItemId]);

CREATE INDEX [IX_ProductionReturnCompSub_MachineId] ON [ProductionReturnCompSub] ([MachineId]);

CREATE INDEX [IX_ProductionReturnCompSub_ProcessId] ON [ProductionReturnCompSub] ([ProcessId]);

CREATE INDEX [IX_ProductionReturnCompSub_RefIssueSubId] ON [ProductionReturnCompSub] ([RefIssueSubId]);

CREATE INDEX [IX_ProductionReturnCompSub_RefPoSubId] ON [ProductionReturnCompSub] ([RefPoSubId]);

CREATE INDEX [IX_ProductionReturnCompSub_RefRcSubId] ON [ProductionReturnCompSub] ([RefRcSubId]);

CREATE INDEX [IX_ProductionReturnCompSub_ReturnId] ON [ProductionReturnCompSub] ([ReturnId]);

CREATE INDEX [IX_ProductionReturnCompTrack_ItemIdIn] ON [ProductionReturnCompTrack] ([ItemIdIn]);

CREATE INDEX [IX_ProductionReturnCompTrack_ItemIdOut] ON [ProductionReturnCompTrack] ([ItemIdOut]);

CREATE INDEX [IX_ProductionReturnCompTrack_ProductionReturnCompReturnId] ON [ProductionReturnCompTrack] ([ProductionReturnCompReturnId]);

CREATE INDEX [IX_ProductionReturnCompTrack_RefIssueSubId] ON [ProductionReturnCompTrack] ([RefIssueSubId]);

CREATE INDEX [IX_ProductionReturnCompTrack_RefRcSubId] ON [ProductionReturnCompTrack] ([RefRcSubId]);

CREATE INDEX [IX_ProductionReturnCompTrack_RefReturnSubId] ON [ProductionReturnCompTrack] ([RefReturnSubId]);

CREATE INDEX [IX_ProductionSCNAssy_AddStoreId] ON [ProductionSCNAssy] ([AddStoreId]);

CREATE INDEX [IX_ProductionSCNAssy_IssueStoreId] ON [ProductionSCNAssy] ([IssueStoreId]);

CREATE INDEX [IX_ProductionSCNAssySub_CostId] ON [ProductionSCNAssySub] ([CostId]);

CREATE INDEX [IX_ProductionSCNAssySub_ItemId] ON [ProductionSCNAssySub] ([ItemId]);

CREATE INDEX [IX_ProductionSCNAssySub_RefReturnSubId] ON [ProductionSCNAssySub] ([RefReturnSubId]);

CREATE INDEX [IX_ProductionSCNAssySub_SCNId] ON [ProductionSCNAssySub] ([SCNId]);

CREATE INDEX [IX_ProductionSCNComp_AddStoreId] ON [ProductionSCNComp] ([AddStoreId]);

CREATE INDEX [IX_ProductionSCNComp_IssueStoreId] ON [ProductionSCNComp] ([IssueStoreId]);

CREATE INDEX [IX_ProductionSCNCompSub_CostId] ON [ProductionSCNCompSub] ([CostId]);

CREATE INDEX [IX_ProductionSCNCompSub_ItemId] ON [ProductionSCNCompSub] ([ItemId]);

CREATE INDEX [IX_ProductionSCNCompSub_PoSubId] ON [ProductionSCNCompSub] ([PoSubId]);

CREATE INDEX [IX_ProductionSCNCompSub_RcSubId] ON [ProductionSCNCompSub] ([RcSubId]);

CREATE INDEX [IX_ProductionSCNCompSub_RefReturnSubId] ON [ProductionSCNCompSub] ([RefReturnSubId]);

CREATE INDEX [IX_ProductionSCNCompSub_SCNId] ON [ProductionSCNCompSub] ([SCNId]);

CREATE INDEX [IX_PurchaseGRN_AddStoreId] ON [PurchaseGRN] ([AddStoreId]);

CREATE INDEX [IX_PurchaseGRN_VendorCode] ON [PurchaseGRN] ([VendorCode]);

CREATE INDEX [IX_PurchaseGRNSub_CostId] ON [PurchaseGRNSub] ([CostId]);

CREATE INDEX [IX_PurchaseGRNSub_GRNId] ON [PurchaseGRNSub] ([GRNId]);

CREATE INDEX [IX_PurchaseGRNSub_InspectId] ON [PurchaseGRNSub] ([InspectId]);

CREATE INDEX [IX_PurchaseGRNSub_ItemId] ON [PurchaseGRNSub] ([ItemId]);

CREATE INDEX [IX_PurchaseGRNSub_RefPoSubId] ON [PurchaseGRNSub] ([RefPoSubId]);

CREATE INDEX [IX_PurchaseInvoice_CurrId] ON [PurchaseInvoice] ([CurrId]);

CREATE INDEX [IX_PurchaseInvoice_ShipAddrsId] ON [PurchaseInvoice] ([ShipAddrsId]);

CREATE INDEX [IX_PurchaseInvoice_VendorCode] ON [PurchaseInvoice] ([VendorCode]);

CREATE INDEX [IX_PurchaseInvoiceSub_CostId] ON [PurchaseInvoiceSub] ([CostId]);

CREATE INDEX [IX_PurchaseInvoiceSub_InvId] ON [PurchaseInvoiceSub] ([InvId]);

CREATE INDEX [IX_PurchaseInvoiceSub_ItemId] ON [PurchaseInvoiceSub] ([ItemId]);

CREATE INDEX [IX_PurchaseInvoiceSub_RefPoSubId] ON [PurchaseInvoiceSub] ([RefPoSubId]);

CREATE INDEX [IX_PurchaseInvoiceSub_RefSCNSubId] ON [PurchaseInvoiceSub] ([RefSCNSubId]);

CREATE INDEX [IX_PurchaseQuote_CurrId] ON [PurchaseQuote] ([CurrId]);

CREATE INDEX [IX_PurchaseQuote_ShipAddrsId] ON [PurchaseQuote] ([ShipAddrsId]);

CREATE INDEX [IX_PurchaseQuote_TermsId] ON [PurchaseQuote] ([TermsId]);

CREATE INDEX [IX_PurchaseQuote_VendorCode] ON [PurchaseQuote] ([VendorCode]);

CREATE INDEX [IX_PurchaseQuoteSub_CostId] ON [PurchaseQuoteSub] ([CostId]);

CREATE INDEX [IX_PurchaseQuoteSub_ItemId] ON [PurchaseQuoteSub] ([ItemId]);

CREATE INDEX [IX_PurchaseQuoteSub_QuoteId] ON [PurchaseQuoteSub] ([QuoteId]);

CREATE INDEX [IX_PurchaseQuoteSub_RefEnqVendorAssignId] ON [PurchaseQuoteSub] ([RefEnqVendorAssignId]);

CREATE INDEX [IX_PurchaseSCN_AddStoreId] ON [PurchaseSCN] ([AddStoreId]);

CREATE INDEX [IX_PurchaseSCN_StoreIssId] ON [PurchaseSCN] ([StoreIssId]);

CREATE INDEX [IX_PurchaseSCN_VendorCode] ON [PurchaseSCN] ([VendorCode]);

CREATE INDEX [IX_PurchaseSCNSub_CostId] ON [PurchaseSCNSub] ([CostId]);

CREATE INDEX [IX_PurchaseSCNSub_ItemId] ON [PurchaseSCNSub] ([ItemId]);

CREATE INDEX [IX_PurchaseSCNSub_RefGRNSubId] ON [PurchaseSCNSub] ([RefGRNSubId]);

CREATE INDEX [IX_PurchaseSCNSub_RefPoSubId] ON [PurchaseSCNSub] ([RefPoSubId]);

CREATE INDEX [IX_PurchaseSCNSub_SCNId] ON [PurchaseSCNSub] ([SCNId]);

CREATE INDEX [IX_PurchPo_CurrId] ON [PurchPo] ([CurrId]);

CREATE INDEX [IX_PurchPo_ShipAddrsId] ON [PurchPo] ([ShipAddrsId]);

CREATE INDEX [IX_PurchPo_TermsId] ON [PurchPo] ([TermsId]);

CREATE INDEX [IX_PurchPo_VendorCode] ON [PurchPo] ([VendorCode]);

CREATE INDEX [IX_PurchPoSub_CostId] ON [PurchPoSub] ([CostId]);

CREATE INDEX [IX_PurchPoSub_ItemId] ON [PurchPoSub] ([ItemId]);

CREATE INDEX [IX_PurchPoSub_PoId] ON [PurchPoSub] ([PoId]);

CREATE INDEX [IX_PurchPoSub_ProcessId] ON [PurchPoSub] ([ProcessId]);

CREATE INDEX [IX_PurchPoSub_RefMReqSubId] ON [PurchPoSub] ([RefMReqSubId]);

CREATE INDEX [IX_PurchPoSub_RefQuoteSubId] ON [PurchPoSub] ([RefQuoteSubId]);

CREATE INDEX [IX_RouteCard_AddStoreId] ON [RouteCard] ([AddStoreId]);

CREATE INDEX [IX_RouteCard_AssyId] ON [RouteCard] ([AssyId]);

CREATE INDEX [IX_RouteCard_CompItemId] ON [RouteCard] ([CompItemId]);

CREATE INDEX [IX_RouteCard_CostId] ON [RouteCard] ([CostId]);

CREATE INDEX [IX_RouteCard_CustId] ON [RouteCard] ([CustId]);

CREATE INDEX [IX_RouteCard_IssueStoreId] ON [RouteCard] ([IssueStoreId]);

CREATE INDEX [IX_RouteCard_RefPoId] ON [RouteCard] ([RefPoId]);

CREATE INDEX [IX_RouteCard_RMId] ON [RouteCard] ([RMId]);

CREATE INDEX [IX_RouteCard_SubAssyId] ON [RouteCard] ([SubAssyId]);

CREATE INDEX [IX_RouteCard_SubAssyId2] ON [RouteCard] ([SubAssyId2]);

CREATE INDEX [IX_RouteCard_SubAssyId3] ON [RouteCard] ([SubAssyId3]);

CREATE INDEX [IX_RouteCardSub_ItemIdIn] ON [RouteCardSub] ([ItemIdIn]);

CREATE INDEX [IX_RouteCardSub_ItemIdOut] ON [RouteCardSub] ([ItemIdOut]);

CREATE INDEX [IX_RouteCardSub_MachineId] ON [RouteCardSub] ([MachineId]);

CREATE INDEX [IX_RouteCardSub_ProcessId] ON [RouteCardSub] ([ProcessId]);

CREATE INDEX [IX_RouteCardSub_RCId] ON [RouteCardSub] ([RCId]);

CREATE INDEX [IX_RouteCardSub_VendorId] ON [RouteCardSub] ([VendorId]);

CREATE INDEX [IX_SCNGen_AssyId] ON [SCNGen] ([AssyId]);

CREATE INDEX [IX_SCNGen_StoreId] ON [SCNGen] ([StoreId]);

CREATE INDEX [IX_SCNGen_SubAssyId] ON [SCNGen] ([SubAssyId]);

CREATE INDEX [IX_SCNGen_SubAssyId2] ON [SCNGen] ([SubAssyId2]);

CREATE INDEX [IX_SCNGen_SubAssyId3] ON [SCNGen] ([SubAssyId3]);

CREATE INDEX [IX_SCNGenSub_CostId] ON [SCNGenSub] ([CostId]);

CREATE INDEX [IX_SCNGenSub_ItemId] ON [SCNGenSub] ([ItemId]);

CREATE INDEX [IX_SCNGenSub_RefBomId] ON [SCNGenSub] ([RefBomId]);

CREATE INDEX [IX_SCNGenSub_SCNGenId] ON [SCNGenSub] ([SCNGenId]);

CREATE INDEX [IX_Staff_LeaveApplicationLeaveAppID] ON [Staff] ([LeaveApplicationLeaveAppID]);

CREATE INDEX [IX_StaffEducation_StaffID] ON [StaffEducation] ([StaffID]);

CREATE INDEX [IX_StaffEmergency_StaffID] ON [StaffEmergency] ([StaffID]);

CREATE INDEX [IX_StaffFamilyDetail_StaffID] ON [StaffFamilyDetail] ([StaffID]);

CREATE INDEX [IX_StockAdd_ItemId] ON [StockAdd] ([ItemId]);

CREATE INDEX [IX_StockAdd_ScreenCode] ON [StockAdd] ([ScreenCode]);

CREATE INDEX [IX_StockAdd_StoreId] ON [StockAdd] ([StoreId]);

CREATE INDEX [IX_StockIssue_ItemId] ON [StockIssue] ([ItemId]);

CREATE INDEX [IX_StockIssue_ScreenCode] ON [StockIssue] ([ScreenCode]);

CREATE INDEX [IX_StockIssue_StoreId] ON [StockIssue] ([StoreId]);

CREATE INDEX [IX_StockIssueTrack_AddId] ON [StockIssueTrack] ([AddId]);

CREATE INDEX [IX_StockIssueTrack_IssueId] ON [StockIssueTrack] ([IssueId]);

CREATE INDEX [IX_StockIssueTrack_StockIssueIssueId] ON [StockIssueTrack] ([StockIssueIssueId]);

CREATE INDEX [IX_StoreInterTrans_CostId] ON [StoreInterTrans] ([CostId]);

CREATE INDEX [IX_StoreInterTrans_StoreAddId] ON [StoreInterTrans] ([StoreAddId]);

CREATE INDEX [IX_StoreInterTrans_StoreIssueId] ON [StoreInterTrans] ([StoreIssueId]);

CREATE INDEX [IX_StoreInterTransSub_ISTId] ON [StoreInterTransSub] ([ISTId]);

CREATE INDEX [IX_StoreInterTransSub_ItemId] ON [StoreInterTransSub] ([ItemId]);

CREATE INDEX [IX_StoreMap_StoreId] ON [StoreMap] ([StoreId]);

CREATE INDEX [IX_SubConDcOut_ShipAddrsId] ON [SubConDcOut] ([ShipAddrsId]);

CREATE INDEX [IX_SubConDcOut_StoreIssId] ON [SubConDcOut] ([StoreIssId]);

CREATE INDEX [IX_SubConDcOut_VendorCode] ON [SubConDcOut] ([VendorCode]);

CREATE INDEX [IX_SubConDcOutSub_CostId] ON [SubConDcOutSub] ([CostId]);

CREATE INDEX [IX_SubConDcOutSub_DcId] ON [SubConDcOutSub] ([DcId]);

CREATE INDEX [IX_SubConDcOutSub_ItemId] ON [SubConDcOutSub] ([ItemId]);

CREATE INDEX [IX_SubConDcOutSub_MachineId] ON [SubConDcOutSub] ([MachineId]);

CREATE INDEX [IX_SubConDcOutSub_ProcessId] ON [SubConDcOutSub] ([ProcessId]);

CREATE INDEX [IX_SubConDcOutSub_RcSubId] ON [SubConDcOutSub] ([RcSubId]);

CREATE INDEX [IX_SubConDcOutSub_RefPoSubId] ON [SubConDcOutSub] ([RefPoSubId]);

CREATE INDEX [IX_SubConGRN_AddStoreId] ON [SubConGRN] ([AddStoreId]);

CREATE INDEX [IX_SubConGRN_VendorCode] ON [SubConGRN] ([VendorCode]);

CREATE INDEX [IX_SubConGRNSub_CostId] ON [SubConGRNSub] ([CostId]);

CREATE INDEX [IX_SubConGRNSub_GRNId] ON [SubConGRNSub] ([GRNId]);

CREATE INDEX [IX_SubConGRNSub_ItemId] ON [SubConGRNSub] ([ItemId]);

CREATE INDEX [IX_SubConGRNSub_MachineId] ON [SubConGRNSub] ([MachineId]);

CREATE INDEX [IX_SubConGRNSub_ProcessId] ON [SubConGRNSub] ([ProcessId]);

CREATE INDEX [IX_SubConGRNSub_RefDcSubId] ON [SubConGRNSub] ([RefDcSubId]);

CREATE INDEX [IX_SubConGRNSub_RefPoSubId] ON [SubConGRNSub] ([RefPoSubId]);

CREATE INDEX [IX_SubConGRNSub_RefRcSubId] ON [SubConGRNSub] ([RefRcSubId]);

CREATE INDEX [IX_SubConGRNTrack_ItemIdIn] ON [SubConGRNTrack] ([ItemIdIn]);

CREATE INDEX [IX_SubConGRNTrack_ItemIdOut] ON [SubConGRNTrack] ([ItemIdOut]);

CREATE INDEX [IX_SubConGRNTrack_RefDCSubId] ON [SubConGRNTrack] ([RefDCSubId]);

CREATE INDEX [IX_SubConGRNTrack_RefGRNSubId] ON [SubConGRNTrack] ([RefGRNSubId]);

CREATE INDEX [IX_SubConGRNTrack_RefPoSubId] ON [SubConGRNTrack] ([RefPoSubId]);

CREATE INDEX [IX_SubConGRNTrack_RefRcSubId] ON [SubConGRNTrack] ([RefRcSubId]);

CREATE INDEX [IX_SubConGRNTrack_SubConGRNGRNId] ON [SubConGRNTrack] ([SubConGRNGRNId]);

CREATE INDEX [IX_SubConInv_CurrId] ON [SubConInv] ([CurrId]);

CREATE INDEX [IX_SubConInv_ShipAddrsId] ON [SubConInv] ([ShipAddrsId]);

CREATE INDEX [IX_SubConInv_VendorCode] ON [SubConInv] ([VendorCode]);

CREATE INDEX [IX_SubConInvSub_CostId] ON [SubConInvSub] ([CostId]);

CREATE INDEX [IX_SubConInvSub_InvId] ON [SubConInvSub] ([InvId]);

CREATE INDEX [IX_SubConInvSub_ItemId] ON [SubConInvSub] ([ItemId]);

CREATE INDEX [IX_SubConInvSub_RefSCNSubId] ON [SubConInvSub] ([RefSCNSubId]);

CREATE INDEX [IX_SubConSCN_AddStoreId] ON [SubConSCN] ([AddStoreId]);

CREATE INDEX [IX_SubConSCN_IssueStoreId] ON [SubConSCN] ([IssueStoreId]);

CREATE INDEX [IX_SubConSCN_VendorCode] ON [SubConSCN] ([VendorCode]);

CREATE INDEX [IX_SubConSCNSub_CostId] ON [SubConSCNSub] ([CostId]);

CREATE INDEX [IX_SubConSCNSub_ItemId] ON [SubConSCNSub] ([ItemId]);

CREATE INDEX [IX_SubConSCNSub_PoSubId] ON [SubConSCNSub] ([PoSubId]);

CREATE INDEX [IX_SubConSCNSub_RcSubId] ON [SubConSCNSub] ([RcSubId]);

CREATE INDEX [IX_SubConSCNSub_RefGRNSubId] ON [SubConSCNSub] ([RefGRNSubId]);

CREATE INDEX [IX_SubConSCNSub_SCNId] ON [SubConSCNSub] ([SCNId]);

CREATE INDEX [IX_ToolCribIssue_CategoryCode] ON [ToolCribIssue] ([CategoryCode]);

CREATE INDEX [IX_ToolCribIssue_StoreId] ON [ToolCribIssue] ([StoreId]);

CREATE INDEX [IX_ToolCribIssueSub_ItemId] ON [ToolCribIssueSub] ([ItemId]);

CREATE INDEX [IX_ToolCribIssueSub_TCIssueId] ON [ToolCribIssueSub] ([TCIssueId]);

CREATE INDEX [IX_ToolCribReturns_StoreId] ON [ToolCribReturns] ([StoreId]);

CREATE INDEX [IX_ToolCribReturnSubs_ItemId] ON [ToolCribReturnSubs] ([ItemId]);

CREATE INDEX [IX_ToolCribReturnSubs_RefTCIssueSubId] ON [ToolCribReturnSubs] ([RefTCIssueSubId]);

CREATE INDEX [IX_ToolCribReturnSubs_TCReturnId] ON [ToolCribReturnSubs] ([TCReturnId]);

CREATE INDEX [IX_UserAuthority_UserId] ON [UserAuthority] ([UserId]);

CREATE INDEX [IX_UserRights_ScreenCode] ON [UserRights] ([ScreenCode]);

CREATE INDEX [IX_UserRights_UserId] ON [UserRights] ([UserId]);

CREATE INDEX [IX_Users_StaffId] ON [Users] ([StaffId]);

CREATE INDEX [IX_Vendor_CurrId] ON [Vendor] ([CurrId]);

CREATE INDEX [IX_Vendor_StateCode] ON [Vendor] ([StateCode]);

CREATE INDEX [IX_VendorContact_VendorCode] ON [VendorContact] ([VendorCode]);

CREATE INDEX [IX_VendorInDirect_VendorCode] ON [VendorInDirect] ([VendorCode]);

ALTER TABLE [DailyLeaveRecord] ADD CONSTRAINT [FK_DailyLeaveRecord_LeaveApplication_LeaveApplicationID] FOREIGN KEY ([LeaveApplicationID]) REFERENCES [LeaveApplication] ([LeaveAppID]) ON DELETE CASCADE;

ALTER TABLE [EmployeeLeaveBalance] ADD CONSTRAINT [FK_EmployeeLeaveBalance_Staff_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [Staff] ([StaffID]) ON DELETE CASCADE;

ALTER TABLE [ExpInvSub] ADD CONSTRAINT [FK_ExpInvSub_MfgDcSub_RefDcSubId] FOREIGN KEY ([RefDcSubId]) REFERENCES [MfgDcSub] ([DcSubId]) ON DELETE NO ACTION;

ALTER TABLE [FinalInspection] ADD CONSTRAINT [FK_FinalInspection_MfgDcSub_RefMfgDcSubID] FOREIGN KEY ([RefMfgDcSubID]) REFERENCES [MfgDcSub] ([DcSubId]) ON DELETE NO ACTION;

ALTER TABLE [IncomingInspections] ADD CONSTRAINT [FK_IncomingInspections_ProductionLog_ProductionLogId] FOREIGN KEY ([ProductionLogId]) REFERENCES [ProductionLog] ([LogId]) ON DELETE NO ACTION;

ALTER TABLE [IncomingInspections] ADD CONSTRAINT [FK_IncomingInspections_ProductionReturnAssySub_RefProductionAssyGRNSubId] FOREIGN KEY ([RefProductionAssyGRNSubId]) REFERENCES [ProductionReturnAssySub] ([ReturnSubId]) ON DELETE NO ACTION;

ALTER TABLE [IncomingInspections] ADD CONSTRAINT [FK_IncomingInspections_ProductionReturnCompSub_RefProductionCompGRNSubId] FOREIGN KEY ([RefProductionCompGRNSubId]) REFERENCES [ProductionReturnCompSub] ([ReturnSubId]) ON DELETE NO ACTION;

ALTER TABLE [IncomingInspections] ADD CONSTRAINT [FK_IncomingInspections_PurchaseGRNSub_RefPurchaseGRNSubId] FOREIGN KEY ([RefPurchaseGRNSubId]) REFERENCES [PurchaseGRNSub] ([GRNSubId]) ON DELETE NO ACTION;

ALTER TABLE [LeaveApplication] ADD CONSTRAINT [FK_LeaveApplication_Staff_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [Staff] ([StaffID]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260211073311_SyncWithProduction', N'9.0.5');

COMMIT;
GO

