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
    [BookTypeDc] tinyint NOT NULL,
    [BookTypeInvoice] tinyint NOT NULL,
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
    [ModeofTrasnport] int NOT NULL,
    [VehicleNo] nvarchar(max) NOT NULL,
    [TransFrom] nvarchar(50) NULL,
    [TransTo] nvarchar(50) NULL,
    [TransId] nvarchar(100) NULL,
    [TransDocNo] nvarchar(100) NULL,
    [TransName] nvarchar(100) NULL,
    [SubSuppType] int NULL,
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
    [PresentAddr] nvarchar(250) NOT NULL,
    [PermanentAddr] nvarchar(250) NULL,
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
    [UANNo] nvarchar(12) NULL,
    [Aadhaar] nvarchar(12) NULL,
    [PAN] nvarchar(10) NULL,
    [ESICodeNo] nvarchar(10) NULL,
    [PFCodeNo] nvarchar(20) NULL,
    [Password] nvarchar(150) NULL,
    [AccNo] nvarchar(18) NULL,
    [IFSC] nvarchar(11) NULL,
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
    [FromYear] nvarchar(4) NULL,
    [ToYear] nvarchar(4) NULL,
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
    [Address] nvarchar(250) NULL,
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
    [UserName] nvarchar(100) NOT NULL,
    [UserPassword] nvarchar(250) NOT NULL,
    [PhoneNumber] nvarchar(15) NULL,
    [IsActive] bit NOT NULL,
    [Role] int NOT NULL,
    [LevelAuthorization] bit NOT NULL,
    [EmailId] nvarchar(150) NULL,
    [EmailAppPassword] nvarchar(250) NULL,
    [EmailServerName] nvarchar(150) NULL,
    [EmailPortNo] nvarchar(10) NULL,
    [StateCodesCsv] nvarchar(max) NULL,
    [IsViewOnly] bit NOT NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [FK_Users_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES [Staff] ([StaffID]) ON DELETE NO ACTION
);

CREATE TABLE [UserAuthority] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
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
    CONSTRAINT [PK_UserAuthority] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserAuthority_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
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

CREATE INDEX [IX_User_CreatedDate] ON [Users] ([CreatedDate]);

CREATE UNIQUE INDEX [IX_User_EmailId] ON [Users] ([EmailId]) WHERE [EmailId] IS NOT NULL;

CREATE INDEX [IX_User_Paging] ON [Users] ([CreatedDate], [UserId]);

CREATE INDEX [IX_User_PhoneNumber] ON [Users] ([PhoneNumber]);

CREATE INDEX [IX_User_Role_IsActive] ON [Users] ([Role], [IsActive]);

CREATE INDEX [IX_User_StaffId] ON [Users] ([StaffId]);

CREATE UNIQUE INDEX [IX_User_UserName] ON [Users] ([UserName]);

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
VALUES (N'20260217110637_InitialCreate', N'9.0.5');

DECLARE @var sysname;
SELECT @var = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Grouping]') AND [c].[name] = N'ModifiedBy');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Grouping] DROP CONSTRAINT [' + @var + '];');
ALTER TABLE [Grouping] ALTER COLUMN [ModifiedBy] nvarchar(max) NULL;

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Grouping]') AND [c].[name] = N'FRCNo');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Grouping] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [Grouping] ALTER COLUMN [FRCNo] nvarchar(100) NOT NULL;

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Grouping]') AND [c].[name] = N'CreatedBy');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Grouping] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [Grouping] ALTER COLUMN [CreatedBy] nvarchar(max) NULL;

CREATE INDEX [IX_Item_RevItemId] ON [Item] ([RevItemId]);

CREATE INDEX [IX_Customer_CustId] ON [Customer] ([CustId]);

CREATE INDEX [IX_Customer_CustName] ON [Customer] ([CustName]) INCLUDE ([GSTNo], [ContactNo], [StateId], [CurrId], [Inactive]);

CREATE UNIQUE INDEX [IX_Customer_GSTNo] ON [Customer] ([GSTNo]);

CREATE INDEX [IX_Customer_Inactive] ON [Customer] ([Inactive]);

CREATE INDEX [IX_Customer_Inactive_CustName] ON [Customer] ([Inactive], [CustName]);

CREATE UNIQUE INDEX [IX_Customer_PANNo] ON [Customer] ([PANNo]) WHERE [PANNo] IS NOT NULL;

ALTER TABLE [Item] ADD CONSTRAINT [FK_Item_Item_RevItemId] FOREIGN KEY ([RevItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260222170311_AddInDexingToCustomer', N'9.0.5');

ALTER TABLE [Item] ADD [IslabItem] bit NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260225044025_AddIsLabItemToDb', N'9.0.5');

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Item]') AND [c].[name] = N'IslabItem');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Item] DROP CONSTRAINT [' + @var3 + '];');
UPDATE [Item] SET [IslabItem] = CAST(0 AS bit) WHERE [IslabItem] IS NULL;
ALTER TABLE [Item] ALTER COLUMN [IslabItem] bit NOT NULL;
ALTER TABLE [Item] ADD DEFAULT CAST(0 AS bit) FOR [IslabItem];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260225055308_ChangeNullToNullableAsIsLabItem', N'9.0.5');

CREATE TABLE [RouteCardRelease] (
    [RouteCardReleaseId] int NOT NULL IDENTITY,
    [PoId] int NULL,
    [PoSubId] int NULL,
    [AssemblyItemId] int NOT NULL,
    [PoQty] decimal(18,3) NOT NULL,
    [ReleaseQty] decimal(18,3) NOT NULL,
    [ReleaseBalQty] decimal(18,3) NOT NULL,
    [ReleasedBy] nvarchar(max) NOT NULL,
    [ReleasedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_RouteCardRelease] PRIMARY KEY ([RouteCardReleaseId]),
    CONSTRAINT [FK_RouteCardRelease_Item_AssemblyItemId] FOREIGN KEY ([AssemblyItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_RouteCardRelease_MfgPoSub_PoSubId] FOREIGN KEY ([PoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RouteCardRelease_MfgPo_PoId] FOREIGN KEY ([PoId]) REFERENCES [MfgPo] ([PoId]) ON DELETE NO ACTION
);

CREATE TABLE [RouteCardReleaseSub] (
    [RouteCardReleaseSubId] int NOT NULL IDENTITY,
    [RouteCardReleaseId] int NOT NULL,
    [ComponentItemId] int NOT NULL,
    [CumulativeUtilQty] decimal(18,3) NOT NULL,
    [RequiredQty] decimal(18,3) NOT NULL,
    [IssuedQty] decimal(18,3) NOT NULL,
    [RemainingQty] decimal(18,3) NOT NULL,
    [IsCompleted] bit NOT NULL,
    CONSTRAINT [PK_RouteCardReleaseSub] PRIMARY KEY ([RouteCardReleaseSubId]),
    CONSTRAINT [FK_RouteCardReleaseSub_Item_ComponentItemId] FOREIGN KEY ([ComponentItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_RouteCardReleaseSub_RouteCardRelease_RouteCardReleaseId] FOREIGN KEY ([RouteCardReleaseId]) REFERENCES [RouteCardRelease] ([RouteCardReleaseId]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (96, CAST(0 AS bit), 96, N'Route Card Release');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] ON;
INSERT INTO [UserRights] ([Id], [CanCreate], [CanDelete], [CanEdit], [CanView], [CreatedBy], [CreatedDate], [IsHide], [Remarks], [ScreenCode], [UpdatedBy], [UpdatedDate], [UserId])
VALUES (96, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 96, NULL, NULL, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] OFF;

CREATE INDEX [IX_RouteCardRelease_AssemblyItemId] ON [RouteCardRelease] ([AssemblyItemId]);

CREATE INDEX [IX_RouteCardRelease_PoId] ON [RouteCardRelease] ([PoId]);

CREATE INDEX [IX_RouteCardRelease_PoSubId] ON [RouteCardRelease] ([PoSubId]);

CREATE INDEX [IX_RouteCardReleaseSub_ComponentItemId] ON [RouteCardReleaseSub] ([ComponentItemId]);

CREATE INDEX [IX_RouteCardReleaseSub_RouteCardReleaseId] ON [RouteCardReleaseSub] ([RouteCardReleaseId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260228134840_AddRoutecardReleseAndSubToDb', N'9.0.5');

ALTER TABLE [RouteCardRelease] ADD [CustId] int NOT NULL DEFAULT 0;

ALTER TABLE [RouteCardRelease] ADD [RcReleaseDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [RouteCardRelease] ADD [RcReleaseNo] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [RouteCardRelease] ADD [Suffix] nvarchar(max) NOT NULL DEFAULT N'';

CREATE INDEX [IX_RouteCardRelease_CustId] ON [RouteCardRelease] ([CustId]);

ALTER TABLE [RouteCardRelease] ADD CONSTRAINT [FK_RouteCardRelease_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260302104845_AddNewFieldsThatInRouteCardReleaseToDb', N'9.0.5');

ALTER TABLE [RouteCardReleaseSub] ADD [SlNo] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260302132415_AddSlNoToRoutecardreleaseSub', N'9.0.5');

ALTER TABLE [RouteCardRelease] ADD [ModifiedBy] nvarchar(max) NULL;

ALTER TABLE [RouteCardRelease] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260303062544_AddAudictFieldsToRcRelease', N'9.0.5');

ALTER TABLE [RouteCardReleaseSub] ADD [CostId] int NULL;

CREATE INDEX [IX_RouteCardReleaseSub_CostId] ON [RouteCardReleaseSub] ([CostId]);

ALTER TABLE [RouteCardReleaseSub] ADD CONSTRAINT [FK_RouteCardReleaseSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260303071017_AdCostIdToRouteCardRelese', N'9.0.5');

ALTER TABLE [RouteCardRelease] ADD [RcReleaseTally] bit NOT NULL DEFAULT CAST(0 AS bit);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (97, CAST(0 AS bit), 97, N'Excel Upload');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] ON;
INSERT INTO [UserRights] ([Id], [CanCreate], [CanDelete], [CanEdit], [CanView], [CreatedBy], [CreatedDate], [IsHide], [Remarks], [ScreenCode], [UpdatedBy], [UpdatedDate], [UserId])
VALUES (97, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 97, NULL, NULL, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260304055613_AddExcelUploadScreenAndRcReleaseTally', N'9.0.5');

ALTER TABLE [LabourGRNSub] ADD [GroupId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260304072532_AddPendingMigrations', N'9.0.5');

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LabourGRNSub]') AND [c].[name] = N'GroupId');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [LabourGRNSub] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [LabourGRNSub] DROP COLUMN [GroupId];

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (5, N'When this setting is enabled, the Rate field in Labour GRN becomes non-editable. The system will automatically take the rate from the Reference PO, and the rate cannot be modified.', N'Rate Control', CAST(0 AS bit), N'Labour GRN', N'Rate Lock Setting'),
(6, N'When this setting is enabled, the Rate field in Labour Delivery Challan becomes non-editable. The system will automatically take the rate from the Reference PO, and the rate cannot be modified.', N'Rate Control', CAST(0 AS bit), N'Labour Delivery Challan', N'Rate Lock Setting'),
(7, N'When this setting is enabled, the Rate field in Labour Invoice becomes non-editable. The system will automatically take the rate from the Reference PO, and the rate cannot be modified.', N'Rate Control', CAST(0 AS bit), N'Labour Invoice', N'Rate Lock Setting');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260304102334_AddExistingChanges', N'9.0.5');

CREATE TABLE [ItemCustomerAssign] (
    [Id] int NOT NULL IDENTITY,
    [CustomerId] int NULL,
    [ItemId] int NULL,
    CONSTRAINT [PK_ItemCustomerAssign] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ItemCustomerAssign_Customer_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ItemCustomerAssign_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION
);

CREATE INDEX [IX_ItemCustomerAssign_CustomerId] ON [ItemCustomerAssign] ([CustomerId]);

CREATE INDEX [IX_ItemCustomerAssign_ItemId] ON [ItemCustomerAssign] ([ItemId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260304120653_Add_ItemCustomerAssign_Tabel_To_Db', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (8, N'When this setting is enabled, transaction screens will load only those items that are allocated to the selected customer in the Item Master (Item Customer Assign). If disabled, all active items will be available for selection regardless of customer allocation.', N'Customer-Based Item Restriction', CAST(0 AS bit), N'Items', N'Restrict Item Loading Based on Customer Allocation');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260304131453_Insert_ScrenManagemnet_CustomerBasedItemRestriction', N'9.0.5');

CREATE INDEX [IX_Item_Hide_ItemCode] ON [Item] ([Hide], [ItemCode]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260305070626_Add-IndexingToTheItemScreenAndItemCusttomerAssign', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (9, N'When this setting is enabled, the Output Item in the Labour GRN must be the same as the Input Item selected in the transaction. The system will restrict users from selecting a different Output Item. If disabled, users can select any item as the Output Item in the Labour GRN process.', N'Restrict Out Item Same As In Item', CAST(0 AS bit), N'Labour GRN', N'Ensure Output Item Matches Input Item in Labour GRN');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260305115036_AddLabourGrnSetting', N'9.0.5');

ALTER TABLE [MfgPoSub] ADD [ItemSpecification] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260305125750_AdditemSpecificationToSalesPo', N'9.0.5');

CREATE INDEX [IX_Item_Specification] ON [Item] ([Specification]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260305132145_AddItemSpecificationAlsoIndex', N'9.0.5');

ALTER TABLE [LabourGRNSub] ADD [GroupId] int NULL;

ALTER TABLE [LabourGRN] ADD [IsOutItemSameAsInItem] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260306061042_AddGroupIdAndIsSamItemInAndOutToDb', N'9.0.5');

ALTER TABLE [LabourGRNSub] ADD [ItemSpecification] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260306123654_AddItemSpecificationinLabourGrnSub', N'9.0.5');

ALTER TABLE [LabourGRN] ADD [CancelBy] nvarchar(150) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260307193609_AddCancelByToLabourGen', N'9.0.5');

ALTER TABLE [LabourSCNSub] ADD [UnitConvert] decimal(18,3) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260308100234_AddLabourGRNAndSCNChangesToDb', N'9.0.5');

ALTER TABLE [Item] ADD [TotalArea] decimal(18,3) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260310132438_AddItemSqureToDb', N'9.0.5');

ALTER TABLE [LabourDcOutgoing] ADD [IsOutItemSameAsInItem] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260312093122_AddNewFieldISSameOutAsInItem', N'9.0.5');

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LabourDcOutgoing]') AND [c].[name] = N'IsOutItemSameAsInItem');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [LabourDcOutgoing] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [LabourDcOutgoing] DROP COLUMN [IsOutItemSameAsInItem];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260312184632_RemoveISSMaeAsOutItemInDcOutGoing', N'9.0.5');

ALTER TABLE [UserAuthority] ADD [IsSalesPo] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [UserAuthority] ADD [IsSalesPoLevel] nvarchar(max) NULL;

ALTER TABLE [MfgQuote] ADD [ApprovalDate] datetime2 NULL;

ALTER TABLE [MfgQuote] ADD [ApprovedBy] nvarchar(max) NULL;

ALTER TABLE [MfgQuote] ADD [ApprovedDate] datetime2 NULL;

ALTER TABLE [MfgQuote] ADD [IsAuthorized] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgQuote] ADD [IsLevel1] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgQuote] ADD [IsLevel2] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgQuote] ADD [IsLevel3] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgQuote] ADD [IsRejected] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgQuote] ADD [LastApproved] nvarchar(100) NULL;

ALTER TABLE [MfgQuote] ADD [Level1Sign] nvarchar(100) NULL;

ALTER TABLE [MfgQuote] ADD [Level2Sign] nvarchar(100) NULL;

ALTER TABLE [MfgQuote] ADD [Level3Sign] nvarchar(100) NULL;

ALTER TABLE [MfgQuote] ADD [RejectReason] nvarchar(250) NULL;

ALTER TABLE [MfgPo] ADD [ApprovalDate] datetime2 NULL;

ALTER TABLE [MfgPo] ADD [ApprovedBy] nvarchar(max) NULL;

ALTER TABLE [MfgPo] ADD [ApprovedDate] datetime2 NULL;

ALTER TABLE [MfgPo] ADD [IsAuthorized] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgPo] ADD [IsLevel1] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgPo] ADD [IsLevel2] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgPo] ADD [IsLevel3] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgPo] ADD [IsRejected] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgPo] ADD [LastApproved] nvarchar(100) NULL;

ALTER TABLE [MfgPo] ADD [Level1Sign] nvarchar(100) NULL;

ALTER TABLE [MfgPo] ADD [Level2Sign] nvarchar(100) NULL;

ALTER TABLE [MfgPo] ADD [Level3Sign] nvarchar(100) NULL;

ALTER TABLE [MfgPo] ADD [RejectReason] nvarchar(250) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260313132003_AddAthorizationFields', N'9.0.5');

ALTER TABLE [LabourDcReturnCompTrack] DROP CONSTRAINT [FK_LabourDcReturnCompTrack_LabourDcOutgoing_LabourDcOutgoingDcId];

EXEC sp_rename N'[LabourDcReturnCompTrack].[LabourDcOutgoingDcId]', N'RefDcId', 'COLUMN';

EXEC sp_rename N'[LabourDcReturnCompTrack].[IX_LabourDcReturnCompTrack_LabourDcOutgoingDcId]', N'IX_LabourDcReturnCompTrack_RefDcId', 'INDEX';

ALTER TABLE [LabourDcReturnCompTrack] ADD CONSTRAINT [FK_LabourDcReturnCompTrack_LabourDcOutgoing_RefDcId] FOREIGN KEY ([RefDcId]) REFERENCES [LabourDcOutgoing] ([DcId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260314144857_AddRefcIdTrackToDcTrack', N'9.0.5');

ALTER TABLE [LabourDcReturnCompTrack] DROP CONSTRAINT [FK_LabourDcReturnCompTrack_LabourDcOutgoing_RefDcId];

EXEC sp_rename N'[LabourDcReturnCompTrack].[RefDcId]', N'LabourDcOutgoingDcId', 'COLUMN';

EXEC sp_rename N'[LabourDcReturnCompTrack].[IX_LabourDcReturnCompTrack_RefDcId]', N'IX_LabourDcReturnCompTrack_LabourDcOutgoingDcId', 'INDEX';

ALTER TABLE [LabourDcReturnCompTrack] ADD CONSTRAINT [FK_LabourDcReturnCompTrack_LabourDcOutgoing_LabourDcOutgoingDcId] FOREIGN KEY ([LabourDcOutgoingDcId]) REFERENCES [LabourDcOutgoing] ([DcId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260314161440_RemovetheNewlyAddedField', N'9.0.5');

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LabInvSub]') AND [c].[name] = N'RefDcDate');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [LabInvSub] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [LabInvSub] DROP COLUMN [RefDcDate];

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LabInvSub]') AND [c].[name] = N'RefDcNo');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [LabInvSub] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [LabInvSub] DROP COLUMN [RefDcNo];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315050001_initialdatabase', N'9.0.5');

ALTER TABLE [MfgInvSub] ADD [CrBalQty] decimal(18,3) NULL;

ALTER TABLE [MfgInv] ADD [ACKNO] nvarchar(53) NULL;

ALTER TABLE [MfgInv] ADD [ACKNODate] datetime2 NULL;

ALTER TABLE [MfgInv] ADD [IRNNo] nvarchar(160) NULL;

ALTER TABLE [MfgInv] ADD [InvType] nvarchar(5) NULL;

ALTER TABLE [MfgInv] ADD [IsManualInvNo] bit NULL;

ALTER TABLE [MfgInv] ADD [SignedInvoiceQrCode] nvarchar(max) NULL;

ALTER TABLE [MfgDc] ADD [IsManualDcNo] bit NULL;

ALTER TABLE [MfgDc] ADD [SubSupplyDesc] nvarchar(100) NULL;

ALTER TABLE [LabInvSub] ADD [CrBalQty] decimal(18,3) NULL;

ALTER TABLE [LabInv] ADD [ACKNO] nvarchar(53) NULL;

ALTER TABLE [LabInv] ADD [ACKNODate] datetime2 NULL;

ALTER TABLE [LabInv] ADD [IRNNo] nvarchar(160) NULL;

ALTER TABLE [LabInv] ADD [InvType] nvarchar(5) NULL;

ALTER TABLE [LabInv] ADD [IsManualInvNo] bit NULL;

ALTER TABLE [LabInv] ADD [SignedInvoiceQrCode] nvarchar(max) NULL;

ALTER TABLE [ExpInvSub] ADD [CrBalQty] decimal(18,3) NULL;

ALTER TABLE [ExpInv] ADD [ACKNO] nvarchar(53) NULL;

ALTER TABLE [ExpInv] ADD [ACKNODate] datetime2 NULL;

ALTER TABLE [ExpInv] ADD [IRNNo] nvarchar(160) NULL;

ALTER TABLE [ExpInv] ADD [InvType] nvarchar(5) NULL;

ALTER TABLE [ExpInv] ADD [IsManualInvNo] bit NULL;

ALTER TABLE [ExpInv] ADD [SignedInvoiceQrCode] nvarchar(max) NULL;

ALTER TABLE [CompanyDetails] ADD [APIEinvoiceLicenseKey] nvarchar(max) NULL;

ALTER TABLE [CompanyDetails] ADD [EwayCommodityCode] nvarchar(30) NULL;

ALTER TABLE [CompanyDetails] ADD [EwayPassword] nvarchar(80) NULL;

ALTER TABLE [CompanyDetails] ADD [EwayURL] nvarchar(200) NULL;

ALTER TABLE [CompanyDetails] ADD [EwayUser] nvarchar(80) NULL;

ALTER TABLE [CompanyDetails] ADD [GSTAddress] nvarchar(250) NULL;

ALTER TABLE [CompanyDetails] ADD [LegalName] nvarchar(150) NULL;

CREATE TABLE [CreditNote] (
    [CrId] int NOT NULL IDENTITY,
    [Prefix] nvarchar(12) NULL,
    [CreditNo] nvarchar(15) NOT NULL,
    [Suffix] nvarchar(12) NOT NULL,
    [CreditDate] datetime2 NOT NULL,
    [CreditDateNow] datetime2 NOT NULL,
    [CustId] int NOT NULL,
    [KindOfAttention] nvarchar(80) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(250) NULL,
    [CurrId] int NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [IsManualInvNo] bit NULL,
    [Rejection] bit NULL,
    [RateDifference] bit NULL,
    [Sales] bit NULL,
    [Labour] bit NULL,
    [Export] bit NULL,
    [ACKNO] nvarchar(53) NULL,
    [IRNNo] nvarchar(160) NULL,
    [SignedInvoiceQrCode] nvarchar(max) NULL,
    [ACKNODate] datetime2 NULL,
    [InvType] nvarchar(5) NULL,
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
    [GrandTotal] decimal(18,2) NOT NULL,
    [Balance] decimal(18,4) NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_CreditNote] PRIMARY KEY ([CrId]),
    CONSTRAINT [FK_CreditNote_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_CreditNote_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CreditNote_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE NO ACTION
);

CREATE TABLE [DcRunningNumber] (
    [Id] int NOT NULL IDENTITY,
    [DcType] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(20) NOT NULL,
    [LastNumber] bigint NOT NULL,
    CONSTRAINT [PK_DcRunningNumber] PRIMARY KEY ([Id])
);

CREATE TABLE [InvoiceAutoRunningNumber] (
    [Id] int NOT NULL IDENTITY,
    [InvoiceType] nvarchar(50) NOT NULL,
    [Suffix] nvarchar(20) NOT NULL,
    [LastNumber] bigint NOT NULL,
    CONSTRAINT [PK_InvoiceAutoRunningNumber] PRIMARY KEY ([Id])
);

CREATE TABLE [CreditNoteSub] (
    [CrSubId] int NOT NULL IDENTITY,
    [CrId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [CrDrQty] decimal(18,3) NOT NULL,
    [CrDrUnitPrice] decimal(18,3) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [Remarks] nvarchar(200) NULL,
    [RefInvSubId] int NULL,
    [RefPoSubId] int NULL,
    [CostId] int NULL,
    CONSTRAINT [PK_CreditNoteSub] PRIMARY KEY ([CrSubId]),
    CONSTRAINT [FK_CreditNoteSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CreditNoteSub_CreditNote_CrId] FOREIGN KEY ([CrId]) REFERENCES [CreditNote] ([CrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_CreditNoteSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_CreditNoteSub_MfgInvSub_RefInvSubId] FOREIGN KEY ([RefInvSubId]) REFERENCES [MfgInvSub] ([InvSubId]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (10, N'When enabled, the E-Way Bill will be generated automatically after successful generation of the E-Invoice, eliminating the need for manual E-Way Bill creation.', N'E-Way Bill', CAST(0 AS bit), N'Manufacturing Invoice', N'E-Way Bill Auto-Generation After E-Invoice'),
(11, N'When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the invoice without a valid prefix.', N'Prefix', CAST(0 AS bit), N'Manufacturing Invoice', N'Document Number Prefix Requirement'),
(12, N'When enabled, the E-Way Bill will be generated automatically after successful generation of the E-Invoice, eliminating the need for manual E-Way Bill creation.', N'E-Way Bill', CAST(0 AS bit), N'Export Invoice', N'E-Way Bill Auto-Generation After E-Invoice'),
(13, N'When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the invoice without a valid prefix.', N'Prefix', CAST(0 AS bit), N'Export Invoice', N'Document Number Prefix Requirement'),
(14, N'When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the invoice without a valid prefix.', N'Prefix', CAST(0 AS bit), N'Labour Invoice', N'Document Number Prefix Requirement');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (98, CAST(0 AS bit), 96, N'Credit Note');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] ON;
INSERT INTO [UserRights] ([Id], [CanCreate], [CanDelete], [CanEdit], [CanView], [CreatedBy], [CreatedDate], [IsHide], [Remarks], [ScreenCode], [UpdatedBy], [UpdatedDate], [UserId])
VALUES (98, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 97, NULL, NULL, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] OFF;

CREATE INDEX [IX_CreditNote_CurrId] ON [CreditNote] ([CurrId]);

CREATE INDEX [IX_CreditNote_CustId] ON [CreditNote] ([CustId]);

CREATE INDEX [IX_CreditNote_ShipAddrsId] ON [CreditNote] ([ShipAddrsId]);

CREATE INDEX [IX_CreditNoteSub_CostId] ON [CreditNoteSub] ([CostId]);

CREATE INDEX [IX_CreditNoteSub_CrId] ON [CreditNoteSub] ([CrId]);

CREATE INDEX [IX_CreditNoteSub_ItemId] ON [CreditNoteSub] ([ItemId]);

CREATE INDEX [IX_CreditNoteSub_RefInvSubId] ON [CreditNoteSub] ([RefInvSubId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315133404_addingcredit', N'9.0.5');

ALTER TABLE [CreditNoteSub] ADD [ExpInvSubId] int NULL;

ALTER TABLE [CreditNoteSub] ADD [LabInvSubId] int NULL;

CREATE INDEX [IX_CreditNoteSub_ExpInvSubId] ON [CreditNoteSub] ([ExpInvSubId]);

CREATE INDEX [IX_CreditNoteSub_LabInvSubId] ON [CreditNoteSub] ([LabInvSubId]);

ALTER TABLE [CreditNoteSub] ADD CONSTRAINT [FK_CreditNoteSub_ExpInvSub_ExpInvSubId] FOREIGN KEY ([ExpInvSubId]) REFERENCES [ExpInvSub] ([ExpInvSubId]) ON DELETE NO ACTION;

ALTER TABLE [CreditNoteSub] ADD CONSTRAINT [FK_CreditNoteSub_LabInvSub_LabInvSubId] FOREIGN KEY ([LabInvSubId]) REFERENCES [LabInvSub] ([LabInvSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260316113520_modifycreditcode', N'9.0.5');

UPDATE [UserRights] SET [ScreenCode] = 98
WHERE [Id] = 98;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260316121055_creditrights', N'9.0.5');

ALTER TABLE [CreditNoteSub] ADD [ExpInvSubId1] int NULL;

ALTER TABLE [CreditNoteSub] ADD [LabInvSubId1] int NULL;

ALTER TABLE [CreditNoteSub] ADD [MfgInvSubInvSubId] int NULL;

CREATE INDEX [IX_CreditNoteSub_ExpInvSubId1] ON [CreditNoteSub] ([ExpInvSubId1]);

CREATE INDEX [IX_CreditNoteSub_LabInvSubId1] ON [CreditNoteSub] ([LabInvSubId1]);

CREATE INDEX [IX_CreditNoteSub_MfgInvSubInvSubId] ON [CreditNoteSub] ([MfgInvSubInvSubId]);

ALTER TABLE [CreditNoteSub] ADD CONSTRAINT [FK_CreditNoteSub_ExpInvSub_ExpInvSubId1] FOREIGN KEY ([ExpInvSubId1]) REFERENCES [ExpInvSub] ([ExpInvSubId]) ON DELETE NO ACTION;

ALTER TABLE [CreditNoteSub] ADD CONSTRAINT [FK_CreditNoteSub_LabInvSub_LabInvSubId1] FOREIGN KEY ([LabInvSubId1]) REFERENCES [LabInvSub] ([LabInvSubId]) ON DELETE NO ACTION;

ALTER TABLE [CreditNoteSub] ADD CONSTRAINT [FK_CreditNoteSub_MfgInvSub_MfgInvSubInvSubId] FOREIGN KEY ([MfgInvSubInvSubId]) REFERENCES [MfgInvSub] ([InvSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260317110700_modifysubcr', N'9.0.5');

DROP INDEX [IX_Customer_GSTNo] ON [Customer];

DROP INDEX [IX_Customer_PANNo] ON [Customer];

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RouteCardRelease]') AND [c].[name] = N'ReleaseBalQty');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [RouteCardRelease] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [RouteCardRelease] DROP COLUMN [ReleaseBalQty];

ALTER TABLE [RouteCardRelease] ADD [CancelBy] nvarchar(max) NULL;

ALTER TABLE [RouteCardRelease] ADD [CancelDate] datetime2 NULL;

ALTER TABLE [RouteCardRelease] ADD [CancelReason] nvarchar(max) NULL;

ALTER TABLE [RouteCardRelease] ADD [IsCancel] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [RouteCardRelease] ADD [ShortClose] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [RouteCard] ADD [RefRcReleseId] int NULL;

ALTER TABLE [LabourGRNSub] ADD [isOpenPo] bit NOT NULL DEFAULT CAST(0 AS bit);

CREATE INDEX [IX_RouteCard_RefRcReleseId] ON [RouteCard] ([RefRcReleseId]);

CREATE INDEX [IX_Customer_GSTNo] ON [Customer] ([GSTNo]);

CREATE INDEX [IX_Customer_PANNo] ON [Customer] ([PANNo]);

ALTER TABLE [RouteCard] ADD CONSTRAINT [FK_RouteCard_RouteCardRelease_RefRcReleseId] FOREIGN KEY ([RefRcReleseId]) REFERENCES [RouteCardRelease] ([RouteCardReleaseId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260318113403_AddLabourReleatedNewleyAddedFields', N'9.0.5');

CREATE TABLE [PrintingMap] (
    [Id] int NOT NULL IDENTITY,
    [SlNo] int NOT NULL,
    [TemplateName] nvarchar(max) NULL,
    [ReportName] nvarchar(max) NULL,
    [ScreenCode] int NULL,
    [ScreenName] nvarchar(max) NULL,
    [IsDefault] bit NULL,
    CONSTRAINT [PK_PrintingMap] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PrintingMap_Screens_ScreenCode] FOREIGN KEY ([ScreenCode]) REFERENCES [Screens] ([Id]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsDefault', N'ReportName', N'ScreenCode', N'ScreenName', N'SlNo', N'TemplateName') AND [object_id] = OBJECT_ID(N'[PrintingMap]'))
    SET IDENTITY_INSERT [PrintingMap] ON;
INSERT INTO [PrintingMap] ([Id], [IsDefault], [ReportName], [ScreenCode], [ScreenName], [SlNo], [TemplateName])
VALUES (1, CAST(1 AS bit), N'LabourGRN.frx', 92, N'Labour GRN', 1, N'Standard'),
(2, CAST(1 AS bit), N'LabourSCN.frx', 93, N'Labour SCN', 2, N'Standard'),
(3, CAST(1 AS bit), N'LabDC.frx', 94, N'Labour Delivery Challan', 3, N'Standard'),
(4, CAST(1 AS bit), N'LabInvoice.frx', 95, N'Labour Invoice', 4, N'Standard');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsDefault', N'ReportName', N'ScreenCode', N'ScreenName', N'SlNo', N'TemplateName') AND [object_id] = OBJECT_ID(N'[PrintingMap]'))
    SET IDENTITY_INSERT [PrintingMap] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (99, CAST(0 AS bit), 99, N'Printing Map');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] ON;
INSERT INTO [UserRights] ([Id], [CanCreate], [CanDelete], [CanEdit], [CanView], [CreatedBy], [CreatedDate], [IsHide], [Remarks], [ScreenCode], [UpdatedBy], [UpdatedDate], [UserId])
VALUES (99, CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), CAST(1 AS bit), NULL, NULL, CAST(0 AS bit), NULL, 99, NULL, NULL, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CanCreate', N'CanDelete', N'CanEdit', N'CanView', N'CreatedBy', N'CreatedDate', N'IsHide', N'Remarks', N'ScreenCode', N'UpdatedBy', N'UpdatedDate', N'UserId') AND [object_id] = OBJECT_ID(N'[UserRights]'))
    SET IDENTITY_INSERT [UserRights] OFF;

CREATE INDEX [IX_PrintingMap_ScreenCode] ON [PrintingMap] ([ScreenCode]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321053109_AddPrintingMapToDb', N'9.0.5');

ALTER TABLE [Correspondences] ADD [Image] varbinary(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321120432_AddCorrectPonDendImageByteFieldToDb', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsDefault', N'ReportName', N'ScreenCode', N'ScreenName', N'SlNo', N'TemplateName') AND [object_id] = OBJECT_ID(N'[PrintingMap]'))
    SET IDENTITY_INSERT [PrintingMap] ON;
INSERT INTO [PrintingMap] ([Id], [IsDefault], [ReportName], [ScreenCode], [ScreenName], [SlNo], [TemplateName])
VALUES (5, CAST(1 AS bit), N'LabGRNPrintingStickerLabel.frx', 92, N'Labour GRN', 5, N'Standard');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsDefault', N'ReportName', N'ScreenCode', N'ScreenName', N'SlNo', N'TemplateName') AND [object_id] = OBJECT_ID(N'[PrintingMap]'))
    SET IDENTITY_INSERT [PrintingMap] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321141653_AddPrintMapingNewField', N'9.0.5');

ALTER TABLE [UserRights] DROP CONSTRAINT [FK_UserRights_Screens_ScreenCode];

DELETE FROM [UserRights]
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 18;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 19;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 20;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 21;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 22;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 23;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 24;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 25;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 26;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 27;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 28;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 29;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 30;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 31;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 32;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 33;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 34;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 35;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 36;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 37;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 38;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 39;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 40;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 41;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 42;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 43;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 44;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 45;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 46;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 47;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 48;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 49;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 50;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 51;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 52;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 53;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 54;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 55;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 56;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 57;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 58;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 59;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 60;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 61;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 62;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 63;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 64;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 65;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 66;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 67;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 68;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 69;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 70;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 71;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 72;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 73;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 74;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 75;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 76;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 77;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 78;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 79;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 80;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 81;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 82;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 83;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 84;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 85;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 86;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 87;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 88;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 89;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 90;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 91;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 92;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 93;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 94;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 95;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 96;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 97;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 98;
SELECT @@ROWCOUNT;


DELETE FROM [UserRights]
WHERE [Id] = 99;
SELECT @@ROWCOUNT;


EXEC sp_rename N'[UserRights].[ScreenCode]', N'ScreenId', 'COLUMN';

EXEC sp_rename N'[UserRights].[IX_UserRights_ScreenCode]', N'IX_UserRights_ScreenId', 'INDEX';

UPDATE [Screens] SET [ScreenCode] = 98
WHERE [Id] = 98;
SELECT @@ROWCOUNT;


ALTER TABLE [UserRights] ADD CONSTRAINT [FK_UserRights_Screens_ScreenId] FOREIGN KEY ([ScreenId]) REFERENCES [Screens] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324044601_InUserRightsAddForeignKeyReferenceAsScreenId', N'9.0.5');

DROP TABLE [PrintingMap];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324102454_RemovePrintMap', N'9.0.5');

ALTER TABLE [Item] ADD [AssemblyPrice] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [Item] ADD [CycleTime] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [Item] ADD [HandlingCharges] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [Item] ADD [IsLabourItem] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Item] ADD [LabourPrice] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [Item] ADD [LabourPricePerHour] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [Item] ADD [LabourTimeMinutes] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [AssmblyDef] ADD [AssemblyCost] decimal(18,3) NULL;

ALTER TABLE [AssmblyDef] ADD [IsLabourMaterial] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [AssmblyDef] ADD [LaborCost] decimal(18,3) NULL;

ALTER TABLE [AssmblyDef] ADD [MaterialCost] decimal(18,3) NULL;

ALTER TABLE [AssmblyDef] ADD [TotalCost] decimal(18,3) NULL;

ALTER TABLE [AssmblyDef] ADD [UnitPrice] decimal(18,3) NULL;

CREATE TABLE [AssemblyCharge] (
    [AssemblyExtraChargeId] int NOT NULL IDENTITY,
    [AssmblyID] int NOT NULL,
    [Name] nvarchar(max) NULL,
    [IsAmount] bit NOT NULL,
    [Amount] decimal(18,3) NULL,
    [Percent] decimal(18,3) NULL,
    [IsLabour] bit NOT NULL,
    [IsDefault] bit NOT NULL,
    [CalculatedAmount] decimal(18,3) NULL,
    CONSTRAINT [PK_AssemblyCharge] PRIMARY KEY ([AssemblyExtraChargeId])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (15, N'Displays the Labour Cost section in all applicable screens when enabled.', N'Labour Cost', CAST(0 AS bit), N'BOMLabourCost', N'Enable Labour Cost Display in Each Screen'),
(16, N'When enabled, allows users to add and manage labour-related additional charges within the BOM costing screen.', N'Add Additional Charges', CAST(0 AS bit), N'BOMLabourCost', N'Enable Add Additional Charges Button in BOM Screen'),
(17, N'When enabled, the system validates during Receive Material entry that the item exists in the BOM and is marked as Customer Material. Only such items will be allowed for receipt.', N'Customer Material Validation', CAST(0 AS bit), N'BOM', N'BOM Customer Material Check in Receive Material');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (100, CAST(0 AS bit), 100, N'LabourCostManagement'),
(101, CAST(0 AS bit), 101, N'BOMLabourCost');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260325070907_newmigration', N'9.0.5');

ALTER TABLE [LabourDcOutgoing] ADD [IsManualDcNo] bit NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (18, N'When enabled, the Labour button in the Sales Order screen will be set to true by default for all new entries, ensuring the Labour option is readily available without manual activation.', N'Enable Labour Button by Default', CAST(0 AS bit), N'Sales-Order', N'Automatically enable Labour button in Sales PO');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260327054739_AddIsManualinDcOut', N'9.0.5');

ALTER TABLE [SubConDcOut] ADD [ShortClose] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260327100156_AddShortCloseFieldToSubContractDcOut', N'9.0.5');

ALTER TABLE [SubConDcOutSub] ADD [IsOpenPo] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [SubConDcOut] ADD [CancelBy] nvarchar(max) NULL;

ALTER TABLE [SubConDcOut] ADD [CancelDate] datetime2 NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260328053515_AddCancelDataAndCancelByAndOpenPoToDb', N'9.0.5');

ALTER TABLE [Staff] ADD [DepartmentCode] nvarchar(25) NULL;

ALTER TABLE [ProductionIssueAssy] ADD [DepartmentCode] nvarchar(10) NULL;

ALTER TABLE [ProductionIssueAssy] ADD [MonthCode] nvarchar(5) NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (19, N'When enabled, the Reorder Level (ROL) column will be displayed in the Purchase Order screen to help users view item reorder levels during purchase entry. And system will use MAX(ROL, Required Qty) during auto Material Requisition In AutoIndent Creation', N'ROL', CAST(0 AS bit), N'Purchase Order', N'Purchase Order - ROL Column Visibility'),
(20, N'When enabled, the system will generate Production Issue numbers based on Department, Month, and Financial Year. The running number will automatically reset every month for each department, ensuring unique and structured numbering (e.g., R-03-000001-2026-27).', N'Month-wise Number Generation', CAST(0 AS bit), N'Production Issue WO Assembly', N'Department-wise and Month-wise Issue Number Generation');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260330125110_snscustomized', N'9.0.5');

ALTER TABLE [SubConGRNSub] ADD [ItemCancel] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [SubConGRNSub] ADD [ItemCancelReason] nvarchar(250) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260330173149_AddItemCancelAndReasonToSubConGrn', N'9.0.5');

ALTER TABLE [SubConGRN] ADD [Cancel] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [SubConGRN] ADD [CancelBy] nvarchar(250) NULL;

ALTER TABLE [SubConGRN] ADD [CancelDate] datetime2 NULL;

ALTER TABLE [SubConGRN] ADD [CancelReason] nvarchar(500) NULL;

ALTER TABLE [SubConGRN] ADD [ShortClose] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260402092925_AddCancelAndShortCloseToSubconGRN', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (102, CAST(0 AS bit), 102, N'Labour Track Report');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260403113114_AddNewScreenLabourTrackReportToDb', N'9.0.5');

ALTER TABLE [ProductionIssueCompSub] ADD [QtyPerUnit] decimal(18,2) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260407024725_AddQtyPerUnitToProductionIssueComp', N'9.0.5');

ALTER TABLE [MfgPoSub] ADD [PoDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260409115307_modifyExcelUploadMaterialreqAnalysis', N'9.0.5');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260418062634_ChnagesTill18042026', N'9.0.5');

CREATE TABLE [DebitNote] (
    [DbId] int NOT NULL IDENTITY,
    [Prefix] nvarchar(12) NULL,
    [DebitNo] nvarchar(15) NOT NULL,
    [Suffix] nvarchar(12) NOT NULL,
    [DebitDate] datetime2 NOT NULL,
    [DebitDateNow] datetime2 NOT NULL,
    [VendorCode] int NOT NULL,
    [KindOfAttention] nvarchar(80) NULL,
    [IsSameAsShipping] bit NOT NULL,
    [ShipAddrsId] int NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(250) NULL,
    [CurrId] int NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [IsManualInvNo] bit NULL,
    [Rejection] bit NULL,
    [RateDifference] bit NULL,
    [Purchase] bit NULL,
    [SubContract] bit NULL,
    [ACKNO] nvarchar(53) NULL,
    [IRNNo] nvarchar(160) NULL,
    [SignedInvoiceQrCode] nvarchar(max) NULL,
    [ACKNODate] datetime2 NULL,
    [InvType] nvarchar(5) NULL,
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
    [GrandTotal] decimal(18,2) NOT NULL,
    [Balance] decimal(18,4) NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_DebitNote] PRIMARY KEY ([DbId]),
    CONSTRAINT [FK_DebitNote_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE CASCADE,
    CONSTRAINT [FK_DebitNote_CustomerIndirect_ShipAddrsId] FOREIGN KEY ([ShipAddrsId]) REFERENCES [CustomerIndirect] ([AltCustId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DebitNote_Vendor_VendorCode] FOREIGN KEY ([VendorCode]) REFERENCES [Vendor] ([VendorCode]) ON DELETE CASCADE
);

CREATE TABLE [DebitNoteSub] (
    [DbSubId] int NOT NULL IDENTITY,
    [DbId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [RejQty] decimal(18,3) NOT NULL,
    [RewQty] decimal(18,3) NOT NULL,
    [CrDrQty] decimal(18,3) NOT NULL,
    [CrDrUnitPrice] decimal(18,3) NOT NULL,
    [LineGross] decimal(18,4) NOT NULL,
    [LineDiscountPercent] decimal(18,3) NULL,
    [LineDiscountAmount] decimal(18,4) NULL,
    [LineBasicAmount] decimal(18,4) NOT NULL,
    [LineCGSTRate] decimal(18,4) NULL,
    [LineSGSTRate] decimal(18,4) NULL,
    [LineIGSTRate] decimal(18,4) NULL,
    [Remarks] nvarchar(200) NULL,
    [RefPurchInvSubId] int NULL,
    [RefSubConInvSubId] int NULL,
    [RefPoSubId] int NULL,
    [CostId] int NULL,
    CONSTRAINT [PK_DebitNoteSub] PRIMARY KEY ([DbSubId]),
    CONSTRAINT [FK_DebitNoteSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DebitNoteSub_DebitNote_DbId] FOREIGN KEY ([DbId]) REFERENCES [DebitNote] ([DbId]) ON DELETE CASCADE,
    CONSTRAINT [FK_DebitNoteSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_DebitNoteSub_PurchaseInvoiceSub_RefPurchInvSubId] FOREIGN KEY ([RefPurchInvSubId]) REFERENCES [PurchaseInvoiceSub] ([InvSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DebitNoteSub_SubConInvSub_RefSubConInvSubId] FOREIGN KEY ([RefSubConInvSubId]) REFERENCES [SubConInvSub] ([InvSubId]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (103, CAST(0 AS bit), 103, N'Debit Note');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_DebitNote_CurrId] ON [DebitNote] ([CurrId]);

CREATE INDEX [IX_DebitNote_ShipAddrsId] ON [DebitNote] ([ShipAddrsId]);

CREATE INDEX [IX_DebitNote_VendorCode] ON [DebitNote] ([VendorCode]);

CREATE INDEX [IX_DebitNoteSub_CostId] ON [DebitNoteSub] ([CostId]);

CREATE INDEX [IX_DebitNoteSub_DbId] ON [DebitNoteSub] ([DbId]);

CREATE INDEX [IX_DebitNoteSub_ItemId] ON [DebitNoteSub] ([ItemId]);

CREATE INDEX [IX_DebitNoteSub_RefPurchInvSubId] ON [DebitNoteSub] ([RefPurchInvSubId]);

CREATE INDEX [IX_DebitNoteSub_RefSubConInvSubId] ON [DebitNoteSub] ([RefSubConInvSubId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260420050658_addingdebitnote', N'9.0.5');

ALTER TABLE [SubConInvSub] ADD [DbBalQty] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [PurchaseInvoiceSub] ADD [DbBalQty] decimal(18,3) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260420055913_addingDbQty', N'9.0.5');

ALTER TABLE [JobOrder] ADD [StaffID] int NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (22, N'Enables automatic generation of Assembly and Sub-Assembly items during Job Order processing.', N'JobOrder Generate Assembly and SubAssembly', CAST(0 AS bit), N'Job Order', N'Assembly & Sub-Assembly Generation'),
(23, N'Allows assigning and managing Job Order operations across different departments based on process.', N'Assign Job Order Department-wise', CAST(0 AS bit), N'Job Order', N'Department-wise Job Order Assignment');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

CREATE INDEX [IX_JobOrder_StaffID] ON [JobOrder] ([StaffID]);

ALTER TABLE [JobOrder] ADD CONSTRAINT [FK_JobOrder_Staff_StaffID] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260422044056_addingStaffIdJobOrder', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (24, N'When enabled, the system will provide an option in Labour SCN to select rejection parameters for recording rejection quantity.', N'Rejection Parameters', CAST(0 AS bit), N'Labour SCN', N'Load Parameters for Sharadha Company');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260423054013_labourscnRej', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (104, CAST(0 AS bit), 104, N'Tags');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260427115119_addingtagscreen', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (105, CAST(0 AS bit), 105, N'Labour Track Report');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260427131847_labourtrackreport', N'9.0.5');

ALTER TABLE [Income] ADD [IsDefault] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Expense] ADD [IsDefault] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Bank] ADD [CurrentBalance] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [Bank] ADD [LogoUrl] nvarchar(max) NULL;

ALTER TABLE [Bank] ADD [UpiId] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Bank] ADD [UpiName] nvarchar(max) NOT NULL DEFAULT N'';

CREATE TABLE [Advaceadjustment] (
    [AdjumentId] int NOT NULL IDENTITY,
    [AdvaceadjustmentNo] nvarchar(max) NULL,
    [Suffix] nvarchar(max) NULL,
    [AdjumentDate] datetime2 NOT NULL,
    [AdjumentDateNow] datetime2 NOT NULL,
    [ExpenseCode] int NULL,
    [IncomeCode] int NULL,
    [Description] nvarchar(max) NULL,
    [PaymentMode] nvarchar(max) NULL,
    [PaymentTypeId] int NOT NULL,
    [PaymentTypeName] nvarchar(max) NULL,
    [PayToRefCode] int NULL,
    [PayToName] nvarchar(max) NULL,
    [IsIncome] bit NOT NULL,
    [TransactionType] nvarchar(50) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [BankId] int NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Advaceadjustment] PRIMARY KEY ([AdjumentId]),
    CONSTRAINT [FK_Advaceadjustment_Bank_BankId] FOREIGN KEY ([BankId]) REFERENCES [Bank] ([BankId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Advaceadjustment_Expense_ExpenseCode] FOREIGN KEY ([ExpenseCode]) REFERENCES [Expense] ([ExpenseCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Advaceadjustment_Income_IncomeCode] FOREIGN KEY ([IncomeCode]) REFERENCES [Income] ([IncomeCode]) ON DELETE NO ACTION
);

CREATE TABLE [Payments] (
    [PaymentId] int NOT NULL IDENTITY,
    [PaymentNo] nvarchar(max) NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [PaymentDate] datetime2 NOT NULL,
    [PaymentDateNow] datetime2 NOT NULL,
    [ExpenseCode] int NULL,
    [Description] nvarchar(max) NULL,
    [PaymentMode] nvarchar(max) NULL,
    [PaymentTypeId] int NOT NULL,
    [PaymentTypeName] nvarchar(max) NULL,
    [ChequeNo] nvarchar(max) NULL,
    [ChequeDate] datetime2 NULL,
    [BankId] int NULL,
    [PayToRefCode] int NULL,
    [PayToName] nvarchar(max) NULL,
    [TransactionType] nvarchar(50) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
    CONSTRAINT [FK_Payments_Bank_BankId] FOREIGN KEY ([BankId]) REFERENCES [Bank] ([BankId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Payments_Expense_ExpenseCode] FOREIGN KEY ([ExpenseCode]) REFERENCES [Expense] ([ExpenseCode]) ON DELETE NO ACTION
);

CREATE TABLE [Receipts] (
    [ReceiptId] int NOT NULL IDENTITY,
    [ReceiptNo] nvarchar(max) NULL,
    [Suffix] nvarchar(max) NULL,
    [ReceiptDate] datetime2 NOT NULL,
    [ReceiptDateNow] datetime2 NOT NULL,
    [IncomeCode] int NULL,
    [Description] nvarchar(max) NULL,
    [PaymentMode] nvarchar(max) NULL,
    [PaymentTypeId] int NOT NULL,
    [PaymentTypeName] nvarchar(max) NULL,
    [ChequeNo] nvarchar(max) NULL,
    [ChequeDate] datetime2 NULL,
    [BankId] int NULL,
    [PayFromRefCode] int NULL,
    [PayFromName] nvarchar(max) NULL,
    [TransactionType] nvarchar(50) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Receipts] PRIMARY KEY ([ReceiptId]),
    CONSTRAINT [FK_Receipts_Bank_BankId] FOREIGN KEY ([BankId]) REFERENCES [Bank] ([BankId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Receipts_Income_IncomeCode] FOREIGN KEY ([IncomeCode]) REFERENCES [Income] ([IncomeCode]) ON DELETE NO ACTION
);

CREATE TABLE [AdvaceadjustmentSub] (
    [AdjustSubId] int NOT NULL IDENTITY,
    [AdjumentId] int NOT NULL,
    [BillNo] nvarchar(max) NOT NULL,
    [RefId] int NOT NULL,
    [BalanceAmount] decimal(18,2) NOT NULL,
    [AdjustAmount] decimal(18,2) NOT NULL,
    [SavedAdjustAmount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_AdvaceadjustmentSub] PRIMARY KEY ([AdjustSubId]),
    CONSTRAINT [FK_AdvaceadjustmentSub_Advaceadjustment_AdjumentId] FOREIGN KEY ([AdjumentId]) REFERENCES [Advaceadjustment] ([AdjumentId]) ON DELETE CASCADE
);

CREATE TABLE [PaymentsSub] (
    [PaymentSubId] int NOT NULL IDENTITY,
    [PaymentId] int NOT NULL,
    [BillNo] nvarchar(max) NOT NULL,
    [RefId] int NOT NULL,
    [BalanceAmount] decimal(18,2) NOT NULL,
    [AdjustAmount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_PaymentsSub] PRIMARY KEY ([PaymentSubId]),
    CONSTRAINT [FK_PaymentsSub_Payments_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [Payments] ([PaymentId]) ON DELETE CASCADE
);

CREATE TABLE [FundTrans] (
    [FundTransId] int NOT NULL IDENTITY,
    [TransNo] nvarchar(150) NULL,
    [TransDate] datetime2 NOT NULL,
    [PaymentRefId] int NULL,
    [ReceiptRefId] int NULL,
    [AdvanceRefId] int NULL,
    [ExpenseCode] int NULL,
    [IncomeCode] int NULL,
    [TransType] nvarchar(150) NULL,
    [TransactionType] nvarchar(150) NULL,
    [TrasactionMode] nvarchar(25) NULL,
    [LedgerId] int NULL,
    [LedgerName] nvarchar(150) NULL,
    [LedgerType] nvarchar(100) NULL,
    [BankId] int NULL,
    [BankName] nvarchar(50) NULL,
    [ExpenseName] nvarchar(100) NULL,
    [ChequeNo] nvarchar(100) NULL,
    [ChequeDate] datetime2 NULL,
    [BillAmount] decimal(18,2) NOT NULL,
    [PaidOrReceived] decimal(18,2) NOT NULL,
    [BalanceAfter] decimal(18,2) NOT NULL,
    [RunningBalance] decimal(18,2) NOT NULL,
    [AdvanceBalance] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(250) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(250) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_FundTrans] PRIMARY KEY ([FundTransId]),
    CONSTRAINT [FK_FundTrans_Advaceadjustment_AdvanceRefId] FOREIGN KEY ([AdvanceRefId]) REFERENCES [Advaceadjustment] ([AdjumentId]),
    CONSTRAINT [FK_FundTrans_Bank_BankId] FOREIGN KEY ([BankId]) REFERENCES [Bank] ([BankId]) ON DELETE CASCADE,
    CONSTRAINT [FK_FundTrans_Expense_ExpenseCode] FOREIGN KEY ([ExpenseCode]) REFERENCES [Expense] ([ExpenseCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FundTrans_Income_IncomeCode] FOREIGN KEY ([IncomeCode]) REFERENCES [Income] ([IncomeCode]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FundTrans_Payments_PaymentRefId] FOREIGN KEY ([PaymentRefId]) REFERENCES [Payments] ([PaymentId]),
    CONSTRAINT [FK_FundTrans_Receipts_ReceiptRefId] FOREIGN KEY ([ReceiptRefId]) REFERENCES [Receipts] ([ReceiptId])
);

CREATE TABLE [ReceiptsSub] (
    [ReceiptSubId] int NOT NULL IDENTITY,
    [ReceiptId] int NOT NULL,
    [BillNo] nvarchar(max) NULL,
    [RefId] int NOT NULL,
    [BalanceAmount] decimal(18,2) NOT NULL,
    [AdjustAmount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_ReceiptsSub] PRIMARY KEY ([ReceiptSubId]),
    CONSTRAINT [FK_ReceiptsSub_Receipts_ReceiptId] FOREIGN KEY ([ReceiptId]) REFERENCES [Receipts] ([ReceiptId]) ON DELETE CASCADE
);

CREATE INDEX [IX_Advaceadjustment_BankId] ON [Advaceadjustment] ([BankId]);

CREATE INDEX [IX_Advaceadjustment_ExpenseCode] ON [Advaceadjustment] ([ExpenseCode]);

CREATE INDEX [IX_Advaceadjustment_IncomeCode] ON [Advaceadjustment] ([IncomeCode]);

CREATE INDEX [IX_AdvaceadjustmentSub_AdjumentId] ON [AdvaceadjustmentSub] ([AdjumentId]);

CREATE INDEX [IX_FundTrans_AdvanceRefId] ON [FundTrans] ([AdvanceRefId]);

CREATE INDEX [IX_FundTrans_BankId] ON [FundTrans] ([BankId]);

CREATE INDEX [IX_FundTrans_ExpenseCode] ON [FundTrans] ([ExpenseCode]);

CREATE INDEX [IX_FundTrans_IncomeCode] ON [FundTrans] ([IncomeCode]);

CREATE INDEX [IX_FundTrans_PaymentRefId] ON [FundTrans] ([PaymentRefId]);

CREATE INDEX [IX_FundTrans_ReceiptRefId] ON [FundTrans] ([ReceiptRefId]);

CREATE INDEX [IX_Payments_BankId] ON [Payments] ([BankId]);

CREATE INDEX [IX_Payments_ExpenseCode] ON [Payments] ([ExpenseCode]);

CREATE INDEX [IX_PaymentsSub_PaymentId] ON [PaymentsSub] ([PaymentId]);

CREATE INDEX [IX_Receipts_BankId] ON [Receipts] ([BankId]);

CREATE INDEX [IX_Receipts_IncomeCode] ON [Receipts] ([IncomeCode]);

CREATE INDEX [IX_ReceiptsSub_ReceiptId] ON [ReceiptsSub] ([ReceiptId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260429075018_Cashflow', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (106, CAST(0 AS bit), 106, N'Payments'),
(107, CAST(0 AS bit), 107, N'Advaceadjustment'),
(108, CAST(0 AS bit), 108, N'Receipts'),
(109, CAST(0 AS bit), 109, N'Fundtransactions');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260429080447_CashflowScreens', N'9.0.5');

ALTER TABLE [LabourGRN] ADD [BatchNo] nvarchar(max) NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (25, N'When enabled, the system will provide an option in Labour GRN to select batch number for recording batch information.', N'Batch Number', CAST(0 AS bit), N'Labour GRN', N'Need Batch Number Option');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260430132549_modifyLabGrn', N'9.0.5');

ALTER TABLE [Process] ADD [ProcessFormula] nvarchar(max) NULL;

ALTER TABLE [Process] ADD [ProcessType] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [LabInv] ADD [ProcessId] int NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (26, N'When enabled, the system will provide an option in Labour Invoice to cancel the invoice that has been submitted to the E-Invoice portal, after the E-Invoice is cancelled in the portal.', N'Invoice Cancel', CAST(0 AS bit), N'Labour Invoice', N'Need Invoice Cancel Option'),
(27, N'When enabled, the system will provide an option in Labour Invoice to select process for recording process information.', N'Process Selection', CAST(0 AS bit), N'Labour Invoice', N'Need Process Selection Option');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

CREATE INDEX [IX_LabInv_ProcessId] ON [LabInv] ([ProcessId]);

ALTER TABLE [LabInv] ADD CONSTRAINT [FK_LabInv_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260505123157_addingprocessinflabinvwithpayDetails', N'9.0.5');

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Process]') AND [c].[name] = N'ProcessType');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Process] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [Process] ALTER COLUMN [ProcessType] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260505132444_addinghrlyrate', N'9.0.5');

ALTER TABLE [Item] ADD [DeliveryDays] int NULL;

ALTER TABLE [Item] ADD [LotSize] decimal(18,3) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260508093306_lotsize', N'9.0.5');

ALTER TABLE [Process] ADD [Standard] nvarchar(max) NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (110, CAST(0 AS bit), 110, N'Dashbord');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260510054737_AddDashbordScreenTob', N'9.0.5');

CREATE TABLE [UserThemePreferences] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [IsDarkMode] bit NOT NULL,
    CONSTRAINT [PK_UserThemePreferences] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserThemePreferences_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);

CREATE INDEX [IX_UserThemePreferences_UserId] ON [UserThemePreferences] ([UserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260510123129_AddUserThemePreferenceToDb', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (111, CAST(0 AS bit), 111, N'Stock Ledger'),
(112, CAST(0 AS bit), 112, N'Stock Analysis');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260511051452_AddingstockAnalysis', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (113, CAST(0 AS bit), 113, N'ViewTallyDc-In-Out');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260511115001_viewdctallyinout', N'9.0.5');

CREATE TABLE [ComboModelVM] (
    [Id] int NOT NULL,
    [Name] nvarchar(max) NOT NULL
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (28, N'When enabled, a process selection textbox (Single, Multiple, Special, Standard) will be shown in the Process Screen for recording process details.', N'process Type Selection', CAST(0 AS bit), N'Process', N'Need Process Type Selection Option');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260514130808_processOptions', N'9.0.5');

UPDATE [Screens] SET [ScreenName] = N'Bill Pending List'
WHERE [Id] = 114;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [ScreenName] = N'Bill Paid List'
WHERE [Id] = 115;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260521134344_addingbillpending', N'9.0.5');

ALTER TABLE [PurchPo] ADD [IsServiceBill] bit NULL;

ALTER TABLE [MfgPo] ADD [IsServiceBill] bit NULL;

CREATE TABLE [ServiceBills] (
    [ServiceId] int NOT NULL IDENTITY,
    [IncomingServics] bit NOT NULL,
    [InvNo] nvarchar(450) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [InvDate] datetime2 NOT NULL,
    [InvDateNow] datetime2 NOT NULL,
    [CustVendorId] int NOT NULL,
    [NoOfItems] int NULL,
    [MainRemark] nvarchar(max) NULL,
    [DcNo] nvarchar(max) NULL,
    [DcDate] datetime2 NULL,
    [ModeofTrasnport] nvarchar(max) NULL,
    [VehicleNo] nvarchar(max) NULL,
    [CurrId] int NOT NULL,
    [TodayVal] decimal(18,2) NOT NULL,
    [IsCancel] bit NOT NULL,
    [ShortClose] bit NOT NULL,
    [CancelReason] nvarchar(max) NULL,
    [PayTerms] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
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
    [DebitAmount] decimal(18,4) NOT NULL,
    [DebitRem] decimal(18,4) NOT NULL,
    [Debit] decimal(18,4) NOT NULL,
    [IsRoundOffEnabled] bit NOT NULL,
    [RoundOff] decimal(18,4) NOT NULL,
    [GrandTotal] decimal(18,2) NOT NULL,
    [ServiceTally] bit NOT NULL,
    [Balance] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ServiceBills] PRIMARY KEY ([ServiceId]),
    CONSTRAINT [FK_ServiceBills_Currency_CurrId] FOREIGN KEY ([CurrId]) REFERENCES [Currency] ([CurrId]) ON DELETE NO ACTION
);

CREATE TABLE [ServiceBillsSub] (
    [ServiceBillSubId] int NOT NULL IDENTITY,
    [ServiceId] int NOT NULL,
    [SlNo] int NOT NULL,
    [LineId] nvarchar(max) NULL,
    [ItemId] int NOT NULL,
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
    [RefMfgPoSubId] int NULL,
    [RefPurchPoSubId] int NULL,
    [RefPoNo] nvarchar(max) NULL,
    [RefPoDate] datetime2 NULL,
    [PoDueDate] datetime2 NULL,
    [TypeOfPo] nvarchar(max) NOT NULL,
    [CostId] int NULL,
    [ItemCancel] bit NOT NULL,
    [ItemCancelReason] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    CONSTRAINT [PK_ServiceBillsSub] PRIMARY KEY ([ServiceBillSubId]),
    CONSTRAINT [FK_ServiceBillsSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ServiceBillsSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ServiceBillsSub_MfgPoSub_RefMfgPoSubId] FOREIGN KEY ([RefMfgPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ServiceBillsSub_PurchPoSub_RefPurchPoSubId] FOREIGN KEY ([RefPurchPoSubId]) REFERENCES [PurchPoSub] ([PoSubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ServiceBillsSub_ServiceBills_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [ServiceBills] ([ServiceId]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (116, CAST(0 AS bit), 116, N'Service Bills');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_ServiceBills_CurrId] ON [ServiceBills] ([CurrId]);

CREATE INDEX [IX_ServiceBillsSub_CostId] ON [ServiceBillsSub] ([CostId]);

CREATE INDEX [IX_ServiceBillsSub_ItemId] ON [ServiceBillsSub] ([ItemId]);

CREATE INDEX [IX_ServiceBillsSub_RefMfgPoSubId] ON [ServiceBillsSub] ([RefMfgPoSubId]);

CREATE INDEX [IX_ServiceBillsSub_RefPurchPoSubId] ON [ServiceBillsSub] ([RefPurchPoSubId]);

CREATE INDEX [IX_ServiceBillsSub_ServiceId] ON [ServiceBillsSub] ([ServiceId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260523124949_Bfr23052026', N'9.0.5');

UPDATE [Screens] SET [ScreenName] = N'Dashboard'
WHERE [Id] = 110;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260523131827_DashboardNameChage', N'9.0.5');

ALTER TABLE [CreditNoteSub] DROP CONSTRAINT [FK_CreditNoteSub_ExpInvSub_ExpInvSubId1];

ALTER TABLE [CreditNoteSub] DROP CONSTRAINT [FK_CreditNoteSub_LabInvSub_LabInvSubId1];

ALTER TABLE [CreditNoteSub] DROP CONSTRAINT [FK_CreditNoteSub_MfgInvSub_MfgInvSubInvSubId];

ALTER TABLE [LabInvSub] DROP CONSTRAINT [FK_LabInvSub_LabourDcOutgoingSub_LabourDcOutgoingSubDcSubId];

DROP INDEX [IX_LabInvSub_LabourDcOutgoingSubDcSubId] ON [LabInvSub];

DROP INDEX [IX_CreditNoteSub_ExpInvSubId1] ON [CreditNoteSub];

DROP INDEX [IX_CreditNoteSub_LabInvSubId1] ON [CreditNoteSub];

DROP INDEX [IX_CreditNoteSub_MfgInvSubInvSubId] ON [CreditNoteSub];

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LabInvSub]') AND [c].[name] = N'LabourDcOutgoingSubDcSubId');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [LabInvSub] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [LabInvSub] DROP COLUMN [LabourDcOutgoingSubDcSubId];

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditNoteSub]') AND [c].[name] = N'ExpInvSubId1');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [CreditNoteSub] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [CreditNoteSub] DROP COLUMN [ExpInvSubId1];

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditNoteSub]') AND [c].[name] = N'LabInvSubId1');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [CreditNoteSub] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [CreditNoteSub] DROP COLUMN [LabInvSubId1];

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditNoteSub]') AND [c].[name] = N'MfgInvSubInvSubId');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [CreditNoteSub] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [CreditNoteSub] DROP COLUMN [MfgInvSubInvSubId];

ALTER TABLE [SubConSCN] ADD [CancelDate] datetime2 NULL;

ALTER TABLE [SubConSCN] ADD [CanceledBy] nvarchar(max) NULL;

ALTER TABLE [SubConSCN] ADD [ShortClose] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [PurchPoSub] ADD [RCId] int NULL;

ALTER TABLE [PurchPoSub] ADD [RefRcSubId] int NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (29, N'When this setting is enabled, Sub-Contract DC Outgoing will be processed PO-wise. After completing the DC Outgoing against a PO, the system will automatically close the respective PO and prevent further transactions.', N'PO Wise Sub-Contract DC Outgoing', CAST(0 AS bit), N'Sub-Contract DC-Out', N'PO WiseSub-Contract DC Outgoing & Auto Close');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

UPDATE [Screens] SET [ScreenName] = N'Sales Track Report'
WHERE [Id] = 102;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (117, CAST(0 AS bit), 117, N'Po Pendings'),
(118, CAST(0 AS bit), 118, N'Pending Statements'),
(119, CAST(0 AS bit), 119, N'ToolCrib Issue Summary'),
(120, CAST(0 AS bit), 120, N'Item History');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_PurchPoSub_RCId] ON [PurchPoSub] ([RCId]);

CREATE INDEX [IX_PurchPoSub_RefRcSubId] ON [PurchPoSub] ([RefRcSubId]);

CREATE INDEX [IX_LabInvSub_RefDcSubId] ON [LabInvSub] ([RefDcSubId]);

ALTER TABLE [LabInvSub] ADD CONSTRAINT [FK_LabInvSub_LabourDcOutgoingSub_RefDcSubId] FOREIGN KEY ([RefDcSubId]) REFERENCES [LabourDcOutgoingSub] ([DcSubId]) ON DELETE NO ACTION;

ALTER TABLE [PurchPoSub] ADD CONSTRAINT [FK_PurchPoSub_RouteCardSub_RefRcSubId] FOREIGN KEY ([RefRcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION;

ALTER TABLE [PurchPoSub] ADD CONSTRAINT [FK_PurchPoSub_RouteCard_RCId] FOREIGN KEY ([RCId]) REFERENCES [RouteCard] ([RCId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260527082829_subcontrans', N'9.0.5');

UPDATE [Screens] SET [ScreenName] = N'ToolCribIssue Summary'
WHERE [Id] = 119;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [ScreenName] = N'ItemHistory'
WHERE [Id] = 120;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (121, CAST(0 AS bit), 121, N'Confirmation Of Accounts'),
(122, CAST(0 AS bit), 122, N'Stock Position(Internal & External)');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260529072451_confirmAcc', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (123, CAST(0 AS bit), 123, N'TaxDetails Report');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260601041605_addingtaxDetailsrpt', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (124, CAST(0 AS bit), 124, N'Profit & Loss Accounts'),
(125, CAST(0 AS bit), 125, N'Item Modification');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260601175956_profitloss', N'9.0.5');

ALTER TABLE [SubConSCNSub] ADD [RejectionId] int NULL;

ALTER TABLE [PurchaseSCNSub] ADD [RejectionId] int NULL;

ALTER TABLE [ProductionSCNCompSub] ADD [RejectionId] int NULL;

ALTER TABLE [ProductionSCNAssySub] ADD [RejectionId] int NULL;

ALTER TABLE [LabourSCNSub] ADD [RejectionId] int NULL;

CREATE TABLE [RejectionMaster] (
    [RejectionId] int NOT NULL IDENTITY,
    [RejectionCode] nvarchar(250) NOT NULL,
    [RejectionDescription] nvarchar(250) NULL,
    [IsActive] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_RejectionMaster] PRIMARY KEY ([RejectionId])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (30, N'When enabled, users are required to select a Rejection Reason from the Rejection Master while entering rejection details.', N'Enable Rejection Reason', CAST(0 AS bit), N'RejectionMaster', N'Rejection Reason Selection');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (126, CAST(0 AS bit), 126, N'RejectionMaster');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_SubConSCNSub_RejectionId] ON [SubConSCNSub] ([RejectionId]);

CREATE INDEX [IX_PurchaseSCNSub_RejectionId] ON [PurchaseSCNSub] ([RejectionId]);

CREATE INDEX [IX_ProductionSCNCompSub_RejectionId] ON [ProductionSCNCompSub] ([RejectionId]);

CREATE INDEX [IX_ProductionSCNAssySub_RejectionId] ON [ProductionSCNAssySub] ([RejectionId]);

CREATE INDEX [IX_LabourSCNSub_RejectionId] ON [LabourSCNSub] ([RejectionId]);

ALTER TABLE [LabourSCNSub] ADD CONSTRAINT [FK_LabourSCNSub_RejectionMaster_RejectionId] FOREIGN KEY ([RejectionId]) REFERENCES [RejectionMaster] ([RejectionId]) ON DELETE NO ACTION;

ALTER TABLE [ProductionSCNAssySub] ADD CONSTRAINT [FK_ProductionSCNAssySub_RejectionMaster_RejectionId] FOREIGN KEY ([RejectionId]) REFERENCES [RejectionMaster] ([RejectionId]) ON DELETE NO ACTION;

ALTER TABLE [ProductionSCNCompSub] ADD CONSTRAINT [FK_ProductionSCNCompSub_RejectionMaster_RejectionId] FOREIGN KEY ([RejectionId]) REFERENCES [RejectionMaster] ([RejectionId]) ON DELETE NO ACTION;

ALTER TABLE [PurchaseSCNSub] ADD CONSTRAINT [FK_PurchaseSCNSub_RejectionMaster_RejectionId] FOREIGN KEY ([RejectionId]) REFERENCES [RejectionMaster] ([RejectionId]) ON DELETE NO ACTION;

ALTER TABLE [SubConSCNSub] ADD CONSTRAINT [FK_SubConSCNSub_RejectionMaster_RejectionId] FOREIGN KEY ([RejectionId]) REFERENCES [RejectionMaster] ([RejectionId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260602010606_rejectionMaster', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (127, CAST(0 AS bit), 127, N'Day Book');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260608093216_addingdaybook', N'9.0.5');

ALTER TABLE [Users] ADD [HideManualJobOrderButton] bit NOT NULL DEFAULT CAST(0 AS bit);

UPDATE [Users] SET [HideManualJobOrderButton] = CAST(0 AS bit)
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260608123122_userwithjob', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (128, CAST(0 AS bit), 128, N'Labour Pending'),
(129, CAST(0 AS bit), 129, N'View Po Track');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260612094310_labourpending', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (130, CAST(0 AS bit), 130, N'Production Pending Summary');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260612115405_productionpending', N'9.0.5');

ALTER TABLE [Users] ADD [IsQrEnabled] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Users] ADD [LastQrLogin] datetime2 NULL;

ALTER TABLE [Users] ADD [QrCreatedDate] datetime2 NULL;

ALTER TABLE [Users] ADD [QrExpiryDate] datetime2 NULL;

ALTER TABLE [Users] ADD [QrToken] uniqueidentifier NULL;

UPDATE [Users] SET [IsQrEnabled] = CAST(0 AS bit), [LastQrLogin] = NULL, [QrCreatedDate] = NULL, [QrExpiryDate] = NULL, [QrToken] = NULL
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260614054025_AddedNewQrFieldsintheUserTabel', N'9.0.5');

ALTER TABLE [Users] ADD [IsProductionBased] bit NOT NULL DEFAULT CAST(0 AS bit);

UPDATE [Users] SET [IsProductionBased] = CAST(0 AS bit)
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260614120429_AddIsProductionBasedFieldToDb', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (131, CAST(0 AS bit), 131, N'Rejection Analysis');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260615064708_addingRejection', N'9.0.5');

CREATE TABLE [UserColumnPreference] (
    [Id] int NOT NULL IDENTITY,
    [UserName] nvarchar(max) NOT NULL,
    [ScreenName] nvarchar(max) NOT NULL,
    [ColumnJson] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_UserColumnPreference] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260617114446_addcolumnsPref', N'9.0.5');

ALTER TABLE [SubConDcOutSub] ADD [GroupId] int NULL;

ALTER TABLE [SubConDcOut] ADD [IsOutItemSameAsInItem] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionIssueAssySub] ADD [RcSubId] int NULL;

CREATE INDEX [IX_ProductionIssueAssySub_RcSubId] ON [ProductionIssueAssySub] ([RcSubId]);

ALTER TABLE [ProductionIssueAssySub] ADD CONSTRAINT [FK_ProductionIssueAssySub_RouteCardSub_RcSubId] FOREIGN KEY ([RcSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260623132655_sameinoutopt', N'9.0.5');

CREATE TABLE [ItemHistory] (
    [HistoryId] bigint NOT NULL IDENTITY,
    [ItemId] int NULL,
    [ItemCode] nvarchar(max) NULL,
    [ItemName] nvarchar(max) NULL,
    [Specification] nvarchar(max) NULL,
    [DrawingNo] nvarchar(max) NULL,
    [Barcode] nvarchar(max) NULL,
    [QRCode] nvarchar(max) NULL,
    [BtOtorMfg] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    [CategoryCode] int NULL,
    [MeasureUnit] nvarchar(max) NULL,
    [PurchaseUnit] nvarchar(max) NULL,
    [UnitConvert] decimal(18,4) NULL,
    [RackNo] nvarchar(max) NULL,
    [ROL] decimal(18,3) NULL,
    [MOL] decimal(18,3) NULL,
    [LeadTime] int NULL,
    [PartWeight] decimal(18,3) NULL,
    [TotalArea] decimal(18,3) NULL,
    [BinLocation] nvarchar(max) NULL,
    [ConsiderAsRm] bit NULL,
    [Make] nvarchar(max) NULL,
    [RmId] int NULL,
    [Shape] nvarchar(max) NULL,
    [Density] decimal(18,3) NULL,
    [Length] decimal(18,3) NULL,
    [Width] decimal(18,3) NULL,
    [Height] decimal(18,3) NULL,
    [Thickness] decimal(18,3) NULL,
    [WallThickness] decimal(18,3) NULL,
    [OuterDia] decimal(18,3) NULL,
    [InnerDia] decimal(18,3) NULL,
    [Weight] decimal(18,3) NULL,
    [BatchNo] nvarchar(max) NULL,
    [Rate] decimal(18,3) NULL,
    [AltRate] decimal(18,3) NULL,
    [HSNCode] nvarchar(max) NULL,
    [SACCode] nvarchar(max) NULL,
    [IsServcS] nvarchar(max) NULL,
    [IsServcL] nvarchar(max) NULL,
    [CGST] decimal(5,3) NULL,
    [SGST] decimal(5,3) NULL,
    [IGST] decimal(5,3) NULL,
    [Rev] nvarchar(max) NULL,
    [RevItemId] int NULL,
    [LabourPricePerHour] decimal(18,3) NULL,
    [CycleTime] decimal(18,3) NULL,
    [LabourTimeMinutes] decimal(18,3) NULL,
    [LabourPrice] decimal(18,3) NULL,
    [AssemblyPrice] decimal(18,3) NULL,
    [IsLabourItem] bit NULL,
    [HandlingCharges] decimal(18,3) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedDate] datetime2 NULL,
    [CreatedBy] nvarchar(max) NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ActionType] nvarchar(max) NULL,
    [ActionDate] datetime2 NULL,
    [DeletedBy] nvarchar(max) NULL,
    [Hide] bit NULL,
    CONSTRAINT [PK_ItemHistory] PRIMARY KEY ([HistoryId])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (132, CAST(0 AS bit), 132, N'GSTITC04');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260625124559_adinggstitc4', N'9.0.5');

CREATE TABLE [Attendance] (
    [Id] int NOT NULL IDENTITY,
    [Year] int NOT NULL,
    [StaffId] int NOT NULL,
    [MonthId] int NOT NULL,
    [Ldetail] nvarchar(max) NULL,
    [OtDetail] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    [InTime] nvarchar(max) NULL,
    [OutTime] nvarchar(max) NULL,
    [BioMetricId] nvarchar(max) NULL,
    [AttendanceSource] nvarchar(max) NULL,
    [Reporting] nvarchar(max) NULL,
    CONSTRAINT [PK_Attendance] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Attendance_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES [Staff] ([StaffID]) ON DELETE CASCADE
);

CREATE TABLE [BiometricExcelSetting] (
    [Id] int NOT NULL IDENTITY,
    [StatusName] nvarchar(max) NULL,
    [InTimeName] nvarchar(max) NULL,
    [OutTimeName] nvarchar(max) NULL,
    [TotalWorkedHrs] nvarchar(max) NULL,
    [InTimeNameStartRow] int NOT NULL,
    [InTimeDataStartCol] int NOT NULL,
    [EmpCodeIndexFromInTime] int NOT NULL,
    [StatusNameIndexFromInTime] int NOT NULL,
    [OutTimeIndexFromInTime] int NOT NULL,
    [TotalWorkHrsIndexFromInTime] int NOT NULL,
    [EmpIdColIndex] int NOT NULL,
    [HeaderInTimeStartCol] int NOT NULL,
    [P1] nvarchar(max) NULL,
    [P2] nvarchar(max) NULL,
    [H] nvarchar(max) NULL,
    [W1] nvarchar(max) NULL,
    [M1] nvarchar(max) NULL,
    [M2] nvarchar(max) NULL,
    [N] nvarchar(max) NULL,
    [A] nvarchar(max) NULL,
    [L] nvarchar(max) NULL,
    [PrefixBfrID] nvarchar(max) NULL,
    [SplCharAfterID] nvarchar(max) NULL,
    [OTName] nvarchar(max) NULL,
    [OTNameIndexFromInTime] int NOT NULL,
    CONSTRAINT [PK_BiometricExcelSetting] PRIMARY KEY ([Id])
);

CREATE TABLE [HRMasterSetting] (
    [Id] int NOT NULL IDENTITY,
    [EmplrESICode] decimal(18,2) NOT NULL,
    [ESISealing] decimal(18,2) NOT NULL,
    [EmpESI] decimal(18,2) NOT NULL,
    [EmplrESI] decimal(18,2) NOT NULL,
    [EmplrCodeNo] decimal(18,2) NOT NULL,
    [EmprAcGroupNo] decimal(18,2) NOT NULL,
    [EmpPF] decimal(18,2) NOT NULL,
    [PFSealing] decimal(18,2) NOT NULL,
    [EmplrPFAcNo] decimal(18,2) NOT NULL,
    [EmplrPFAcNo21] decimal(18,2) NOT NULL,
    [AdminChrAcNo2] decimal(18,2) NOT NULL,
    [AdminChrAcNo22] decimal(18,2) NOT NULL,
    [PFBasic] bit NOT NULL,
    [PFDA] bit NOT NULL,
    [PFHRA] bit NOT NULL,
    [PFConveyance] bit NOT NULL,
    [PFOTAmount] bit NOT NULL,
    [PFSplAllow] bit NOT NULL,
    [PFMedicalAllow] bit NOT NULL,
    [PFLTA] bit NOT NULL,
    [PFEA] bit NOT NULL,
    [PFMiscEarning] bit NOT NULL,
    [PFOtherAllow] bit NOT NULL,
    [PFAttendBonus] bit NOT NULL,
    [ESIBasic] bit NOT NULL,
    [ESIDA] bit NOT NULL,
    [ESIHRA] bit NOT NULL,
    [ESIConveyance] bit NOT NULL,
    [ESIOTAmt] bit NOT NULL,
    [ESISplAllow] bit NOT NULL,
    [ESIMedicalAllow] bit NOT NULL,
    [ESILTA] bit NOT NULL,
    [ESIEA] bit NOT NULL,
    [ESIMiscEarning] bit NOT NULL,
    [ESIOtherAllow] bit NOT NULL,
    [ESIAttBonus] bit NOT NULL,
    [OTBasic] bit NOT NULL,
    [OTDA] bit NOT NULL,
    [OTHRA] bit NOT NULL,
    [OTEA] bit NOT NULL,
    [OTLTA] bit NOT NULL,
    [OTSplAllow] bit NOT NULL,
    [OTConveyance] bit NOT NULL,
    [OTMedicalAllow] bit NOT NULL,
    [OTMiscEarning] bit NOT NULL,
    [OTOtherAllow] bit NOT NULL,
    [OTAttendBonus] bit NOT NULL,
    CONSTRAINT [PK_HRMasterSetting] PRIMARY KEY ([Id])
);

CREATE TABLE [Salary] (
    [RowId] int NOT NULL IDENTITY,
    [SalYear] int NOT NULL,
    [SalMonth] int NOT NULL,
    [SalDate] datetime2 NOT NULL,
    [StaffId] int NOT NULL,
    [Dept] nvarchar(max) NOT NULL,
    [WorkingDays] decimal(18,2) NOT NULL,
    [PayableDays] decimal(18,2) NOT NULL,
    [LeaveDays] decimal(18,2) NOT NULL,
    [PresentDays] decimal(18,2) NOT NULL,
    [AbsentDays] decimal(18,2) NOT NULL,
    [Holidays] decimal(18,2) NOT NULL,
    [TotalEarnings] decimal(18,2) NOT NULL,
    [Basic] decimal(18,2) NOT NULL,
    [EarnedBasic] decimal(18,2) NOT NULL,
    [DA] decimal(18,2) NOT NULL,
    [EarnedDA] decimal(18,2) NOT NULL,
    [IsOTunderBasic] bit NOT NULL,
    [IsOTPerHour] bit NOT NULL,
    [OT_times_now] decimal(18,2) NOT NULL,
    [OT] decimal(18,2) NOT NULL,
    [EarnedOT] decimal(18,2) NOT NULL,
    [IsAttBonus] bit NOT NULL,
    [EarnedAttBonus] decimal(18,2) NOT NULL,
    [IsHRAPerDay] bit NOT NULL,
    [IsHRAPerMonth] bit NOT NULL,
    [HRA] decimal(18,2) NOT NULL,
    [EarnedHRA] decimal(18,2) NOT NULL,
    [IsTAPerDay] bit NOT NULL,
    [IsTAPerMonth] bit NOT NULL,
    [TA] decimal(18,2) NOT NULL,
    [EarnedTA] decimal(18,2) NOT NULL,
    [IsSplAllowPerDay] bit NOT NULL,
    [IsSplAllowPerMonth] bit NOT NULL,
    [SplAllow] decimal(18,2) NOT NULL,
    [EarnedSplAllow] decimal(18,2) NOT NULL,
    [Miscellaneous] decimal(18,2) NOT NULL,
    [Others] decimal(18,2) NOT NULL,
    [IsLTAPerDay] bit NOT NULL,
    [IsLTAPerMonth] bit NOT NULL,
    [LTA] decimal(18,2) NOT NULL,
    [EarnedLTA] decimal(18,2) NOT NULL,
    [IsMRPerDay] bit NOT NULL,
    [IsMRPerMonth] bit NOT NULL,
    [MR] decimal(18,2) NOT NULL,
    [EarnedMR] decimal(18,2) NOT NULL,
    [IsEAPerDay] bit NOT NULL,
    [IsEAPerMonth] bit NOT NULL,
    [EA] decimal(18,2) NOT NULL,
    [EarnedEA] decimal(18,2) NOT NULL,
    [Society] decimal(18,2) NOT NULL,
    [Insurance] decimal(18,2) NOT NULL,
    [SalAdvance] decimal(18,2) NOT NULL,
    [Fines] decimal(18,2) NOT NULL,
    [DamageLoss] decimal(18,2) NOT NULL,
    [OtherDed] decimal(18,2) NOT NULL,
    [IsPF] bit NOT NULL,
    [EarnedPF] decimal(18,2) NOT NULL,
    [IsESI] bit NOT NULL,
    [EarnedESI] decimal(18,2) NOT NULL,
    [IsPT] bit NOT NULL,
    [PT] decimal(18,2) NOT NULL,
    [TDS] decimal(18,2) NOT NULL,
    [chckOT] bit NOT NULL,
    [LoanId] int NULL,
    [LoanAmtDed] decimal(18,2) NOT NULL,
    [LoanBalB4] decimal(18,2) NOT NULL,
    [TotalDed] decimal(18,2) NOT NULL,
    [NetPay] decimal(18,2) NOT NULL,
    [OldBal] decimal(18,2) NULL,
    [paidAmt] decimal(18,2) NOT NULL,
    [AttBonus] decimal(18,2) NOT NULL,
    [LoanDedId] int NULL,
    [IsDAtoPF] bit NOT NULL,
    [ESIBankCode] nvarchar(max) NULL,
    [ESIBankName] nvarchar(max) NULL,
    [ESICQDate] datetime2 NULL,
    [ESICQNo] nvarchar(max) NULL,
    [ESIDate] datetime2 NULL,
    [ESIPytMode] nvarchar(max) NULL,
    [PFBankName] nvarchar(max) NULL,
    [PFCQDate] datetime2 NULL,
    [PFCQNo] nvarchar(max) NULL,
    [PFDate] datetime2 NULL,
    [PFDepositor] nvarchar(max) NULL,
    [PFPytMode] nvarchar(max) NULL,
    [Createdby] nvarchar(max) NULL,
    [Createddate] datetime2 NULL,
    [Modifiedby] nvarchar(max) NULL,
    [Modifieddate] datetime2 NULL,
    [PH] decimal(18,2) NOT NULL,
    [W] decimal(18,2) NOT NULL,
    [LOP] decimal(18,2) NOT NULL,
    [P] decimal(18,2) NOT NULL,
    [O] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Salary] PRIMARY KEY ([RowId])
);

CREATE TABLE [SalaryHeadPrintsSetting] (
    [Id] int NOT NULL IDENTITY,
    [FieldName] nvarchar(max) NOT NULL,
    [PrintName] nvarchar(max) NOT NULL,
    [IsPrint] bit NOT NULL,
    [Type] int NOT NULL,
    [StrRow] int NULL,
    [StrCol] int NULL,
    [VertCol] int NULL,
    [VertRow] int NULL,
    CONSTRAINT [PK_SalaryHeadPrintsSetting] PRIMARY KEY ([Id])
);

CREATE TABLE [StaffLoan] (
    [LoanId] int NOT NULL IDENTITY,
    [LoanNo] nvarchar(50) NOT NULL,
    [StaffId] int NOT NULL,
    [DateOfIssue] datetime2 NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [NumberOfMonthsRecoveries] int NOT NULL,
    [LoanType] nvarchar(250) NULL,
    [IsFinished] bit NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [BalanceAmount] decimal(18,2) NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_StaffLoan] PRIMARY KEY ([LoanId])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (133, CAST(0 AS bit), 133, N'HRMaster'),
(134, CAST(0 AS bit), 134, N'Biometric Excel Set'),
(135, CAST(0 AS bit), 135, N'Salary Head Print Setting'),
(136, CAST(1 AS bit), 136, N'Salary'),
(137, CAST(0 AS bit), 137, N'Attendance'),
(138, CAST(0 AS bit), 138, N'StaffLoan');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_Attendance_StaffId] ON [Attendance] ([StaffId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260627165114_Hrscreens', N'9.0.5');

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PurchaseInvoice]') AND [c].[name] = N'InvNo');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [PurchaseInvoice] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [PurchaseInvoice] ALTER COLUMN [InvNo] nvarchar(50) NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260629124552_purchinvfield', N'9.0.5');

ALTER TABLE [MfgQuote] ADD [IsRevisionNo] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgQuote] ADD [RefRevisionQuoteId] int NULL;

ALTER TABLE [MfgQuote] ADD [RevisionQuoteNo] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260630090846_quoterevision', N'9.0.5');

ALTER TABLE [SubConSCNSub] ADD [SCNBalQty] decimal(18,2) NULL;

ALTER TABLE [ProductionSCNCompSub] ADD [SCNBalQty] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [ProductionReturnCompTrack] ADD [RefPoSubId] int NULL;

ALTER TABLE [ProductionReturnComp] ADD [Cancel] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionReturnComp] ADD [CancelBy] nvarchar(250) NULL;

ALTER TABLE [ProductionReturnComp] ADD [CancelDate] datetime2 NULL;

ALTER TABLE [ProductionReturnComp] ADD [CancelReason] nvarchar(500) NULL;

ALTER TABLE [ProductionReturnComp] ADD [IsManual] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionReturnComp] ADD [IsWithoutPoDc] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionReturnComp] ADD [ShortClose] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionIssueComp] ADD [Cancel] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionIssueComp] ADD [CancelBy] nvarchar(max) NULL;

ALTER TABLE [ProductionIssueComp] ADD [CancelDate] datetime2 NULL;

ALTER TABLE [ProductionIssueComp] ADD [CancelReason] nvarchar(250) NULL;

ALTER TABLE [ProductionIssueComp] ADD [IsOutItemSameAsInItem] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionIssueComp] ADD [IsWithoutPoDc] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [ProductionIssueComp] ADD [ShortClose] bit NOT NULL DEFAULT CAST(0 AS bit);

CREATE INDEX [IX_ProductionReturnCompTrack_RefPoSubId] ON [ProductionReturnCompTrack] ([RefPoSubId]);

ALTER TABLE [ProductionReturnCompTrack] ADD CONSTRAINT [FK_ProductionReturnCompTrack_MfgPoSub_RefPoSubId] FOREIGN KEY ([RefPoSubId]) REFERENCES [MfgPoSub] ([PoSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260630123427_prodComp', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (31, N'When this setting is enabled, Production Issue WO Component will be processed PO-wise. After completing the Production Issue WO Component against a PO, the system will automatically close the respective PO and prevent further transactions.', N'PO Wise Production Issue WO Component', CAST(0 AS bit), N'Production Issue WO Component', N'PO Wise Production Issue WO Component & Auto Close'),
(32, N'When this setting is enabled, the Output Item in the Production Issue WO Component must be the same as the Input Item selected in the transaction. The system will restrict users from selecting a different Output Item. If disabled, users can select any item as the Output Item in the Production Issue GRN Component  process.', N'Restrict Out Item Same As In Item', CAST(0 AS bit), N'Production Issue WO Component', N'Ensure Output Item Matches Input Item in Production Issue WO Component'),
(33, N'When this setting is enabled, the Output Item in the Sub-Contract DC-GRN must be the same as the Input Item selected in the transaction. The system will restrict users from selecting a different Output Item. If disabled, users can select any item as the Output Item in the Sub-Contract DC GRN process.', N'Restrict Out Item Same As In Item', CAST(0 AS bit), N'Sub-Contract DC-Out', N'Ensure Output Item Matches Input Item in Sub-Contract DC-Out');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260630131002_prodandSubcon', N'9.0.5');

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BiometricExcelSetting]') AND [c].[name] = N'M1');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [BiometricExcelSetting] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [BiometricExcelSetting] DROP COLUMN [M1];

EXEC sp_rename N'[BiometricExcelSetting].[W1]', N'W', 'COLUMN';

EXEC sp_rename N'[BiometricExcelSetting].[P2]', N'P', 'COLUMN';

EXEC sp_rename N'[BiometricExcelSetting].[P1]', N'O', 'COLUMN';

EXEC sp_rename N'[BiometricExcelSetting].[M2]', N'M', 'COLUMN';

ALTER TABLE [LeaveType] ADD [AttendanceCode] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [LeaveType] ADD [DeductSalary] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [LeaveType] ADD [PaidLeave] bit NOT NULL DEFAULT CAST(0 AS bit);

CREATE TABLE [AssmblyDefLabour] (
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
    [UnitPrice] decimal(18,3) NULL,
    [MaterialCost] decimal(18,3) NULL,
    [LaborCost] decimal(18,3) NULL,
    [TotalCost] decimal(18,3) NULL,
    [AssemblyCost] decimal(18,3) NULL,
    [IsLabourMaterial] bit NOT NULL,
    CONSTRAINT [PK_AssmblyDefLabour] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AssmblyDefLabour_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssmblyDefLabour_Item_AssmblyID] FOREIGN KEY ([AssmblyID]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssmblyDefLabour_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssmblyDefLabour_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (139, CAST(0 AS bit), 139, N'BOM Labour');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE UNIQUE INDEX [IX_AssmblyDefLabour_AssmblyID_ItemId] ON [AssmblyDefLabour] ([AssmblyID], [ItemId]);

CREATE INDEX [IX_AssmblyDefLabour_CostId] ON [AssmblyDefLabour] ([CostId]);

CREATE INDEX [IX_AssmblyDefLabour_ItemId] ON [AssmblyDefLabour] ([ItemId]);

CREATE INDEX [IX_AssmblyDefLabour_ProcessId] ON [AssmblyDefLabour] ([ProcessId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260701080033_bomlabcost', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (140, CAST(0 AS bit), 140, N'Ratings');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260702064026_ratingRpt', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (141, CAST(0 AS bit), 141, N'Purchase Sales Track');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260703124059_purchsalestrack', N'9.0.5');

EXEC sp_rename N'[BiometricExcelSetting].[SplCharAfterID]', N'IsMonthRow', 'COLUMN';

EXEC sp_rename N'[BiometricExcelSetting].[PrefixBfrID]', N'IsColumnsRow', 'COLUMN';

ALTER TABLE [ProductionIssueCompSub] ADD [RefGRNSubId] int NULL;

ALTER TABLE [LabourGRNSub] ADD [ProdCompBalQty] decimal(18,2) NOT NULL DEFAULT 0.0;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (34, N'When this setting is enabled, the system will link Labour GRN transactions with the corresponding Production Issue WO Component records. Users will only be allowed to receive Labour GRN quantities against the linked Production Issue Component, ensuring proper quantity tracking and preventing unrelated Labour GRN entries. If disabled, Labour GRN can be created without enforcing a link to the Production Issue WO Component.', N'Labour GRN Link With Production Component', CAST(0 AS bit), N'Production Issue WO Component', N'Link Labour GRN With Production Issue WO Component');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

CREATE INDEX [IX_ProductionIssueCompSub_RefGRNSubId] ON [ProductionIssueCompSub] ([RefGRNSubId]);

ALTER TABLE [ProductionIssueCompSub] ADD CONSTRAINT [FK_ProductionIssueCompSub_LabourGRNSub_RefGRNSubId] FOREIGN KEY ([RefGRNSubId]) REFERENCES [LabourGRNSub] ([GRNSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260704102344_prodlabgrn', N'9.0.5');

ALTER TABLE [CompMaster] ADD [RMCuttingSize] decimal(18,2) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260706111240_rmcutting', N'9.0.5');

ALTER TABLE [ProductionLog] ADD [RCPSubId] int NULL;

CREATE INDEX [IX_ProductionLog_RCPSubId] ON [ProductionLog] ([RCPSubId]);

ALTER TABLE [ProductionLog] ADD CONSTRAINT [FK_ProductionLog_RouteCardSub_RCPSubId] FOREIGN KEY ([RCPSubId]) REFERENCES [RouteCardSub] ([RCSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260707121204_prodaddRcsubId', N'9.0.5');

ALTER TABLE [RouteCardSub] ADD [IsReworkProcess] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260708054547_isReworkPr', N'9.0.5');

CREATE TABLE [Estimate] (
    [EstiamateId] int NOT NULL IDENTITY,
    [CustId] int NOT NULL,
    [ContactPerson] nvarchar(max) NULL,
    [CostCenterId] int NULL,
    [ItemId] int NOT NULL,
    [EstiamateNo] nvarchar(30) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [EstimateDate] datetime2 NOT NULL,
    [Qty] decimal(18,3) NOT NULL,
    [TypeofWork] nvarchar(max) NOT NULL,
    [EnquiryNo] nvarchar(max) NULL,
    [Overp] decimal(18,2) NULL,
    [Marp] decimal(18,2) NULL,
    [Riskp] decimal(18,2) NULL,
    [Packingper] decimal(18,2) NULL,
    [Logesticper] decimal(18,2) NULL,
    [Over] decimal(18,2) NULL,
    [Mar] decimal(18,2) NULL,
    [Risk] decimal(18,2) NULL,
    [Packing] decimal(18,2) NULL,
    [Logestic] decimal(18,2) NULL,
    [MtlSQR] nvarchar(max) NULL,
    [FnsizeSQR] nvarchar(max) NULL,
    [finsqrlen] nvarchar(max) NULL,
    [RmthSQR] decimal(18,2) NULL,
    [RmwdSQR] decimal(18,2) NULL,
    [RmlenSQR] decimal(18,2) NULL,
    [DenSQR] decimal(18,2) NULL,
    [RmkgSQR] decimal(18,2) NULL,
    [RmrateSQR] decimal(18,2) NULL,
    [RmcostSQR] decimal(18,2) NULL,
    [MtlRND] nvarchar(max) NULL,
    [FnsizeRND] nvarchar(max) NULL,
    [RmdiaRND] decimal(18,2) NULL,
    [RmlenRND] decimal(18,2) NULL,
    [DensityRND] decimal(18,2) NULL,
    [RmkgRND] decimal(18,2) NULL,
    [RmrateRND] decimal(18,2) NULL,
    [RmcostRND] decimal(18,2) NULL,
    [Castwt] decimal(18,2) NULL,
    [CastAmt] decimal(18,2) NULL,
    [CutSize] nvarchar(max) NULL,
    [Conv] decimal(18,2) NULL,
    [totalRmcost] decimal(18,2) NULL,
    [Totalcost] decimal(18,2) NULL,
    [Grand] decimal(18,2) NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    [IsManualEstimate] bit NOT NULL,
    [RefEnqSubId] int NULL,
    CONSTRAINT [PK_Estimate] PRIMARY KEY ([EstiamateId]),
    CONSTRAINT [FK_Estimate_CostCenter_CostCenterId] FOREIGN KEY ([CostCenterId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Estimate_Customer_CustId] FOREIGN KEY ([CustId]) REFERENCES [Customer] ([CustId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Estimate_EnquirySalesSub_RefEnqSubId] FOREIGN KEY ([RefEnqSubId]) REFERENCES [EnquirySalesSub] ([EnquirySubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Estimate_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE
);

CREATE TABLE [EstimateSub] (
    [EstiamateSubId] int NOT NULL IDENTITY,
    [EstiamateId] int NOT NULL,
    [ProcessId] int NOT NULL,
    [HrlyRate] decimal(18,2) NULL,
    [Hrs] decimal(18,2) NULL,
    [RefEnqSubId] int NULL,
    CONSTRAINT [PK_EstimateSub] PRIMARY KEY ([EstiamateSubId]),
    CONSTRAINT [FK_EstimateSub_EnquirySalesSub_RefEnqSubId] FOREIGN KEY ([RefEnqSubId]) REFERENCES [EnquirySalesSub] ([EnquirySubId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_EstimateSub_Estimate_EstiamateId] FOREIGN KEY ([EstiamateId]) REFERENCES [Estimate] ([EstiamateId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EstimateSub_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (142, CAST(0 AS bit), 142, N'Estimation');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_Estimate_CostCenterId] ON [Estimate] ([CostCenterId]);

CREATE INDEX [IX_Estimate_CustId] ON [Estimate] ([CustId]);

CREATE INDEX [IX_Estimate_ItemId] ON [Estimate] ([ItemId]);

CREATE INDEX [IX_Estimate_RefEnqSubId] ON [Estimate] ([RefEnqSubId]);

CREATE INDEX [IX_EstimateSub_EstiamateId] ON [EstimateSub] ([EstiamateId]);

CREATE INDEX [IX_EstimateSub_ProcessId] ON [EstimateSub] ([ProcessId]);

CREATE INDEX [IX_EstimateSub_RefEnqSubId] ON [EstimateSub] ([RefEnqSubId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260710090028_Estimation', N'9.0.5');

ALTER TABLE [UserAuthority] ADD [IsStockReq] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [UserAuthority] ADD [IsStockReqLevel] nvarchar(max) NULL;

ALTER TABLE [MaterialIssNoteSub] ADD [RefRequestSubId] int NULL;

CREATE TABLE [StockIssueRequest] (
    [RequestId] int NOT NULL IDENTITY,
    [RequestNo] nvarchar(20) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [RequestDate] datetime2 NOT NULL,
    [RequestDateNow] datetime2 NOT NULL,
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
    [ReqTally] bit NOT NULL,
    [IsLevel1] bit NOT NULL,
    [IsLevel2] bit NOT NULL,
    [IsLevel3] bit NOT NULL,
    [IsAuthorized] bit NOT NULL,
    [Level1Sign] nvarchar(100) NULL,
    [Level2Sign] nvarchar(100) NULL,
    [Level3Sign] nvarchar(100) NULL,
    [IsRejected] bit NOT NULL,
    [RejectReason] nvarchar(250) NULL,
    [LastApproved] nvarchar(100) NULL,
    [ApprovedDate] datetime2 NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [ApprovalDate] datetime2 NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_StockIssueRequest] PRIMARY KEY ([RequestId]),
    CONSTRAINT [FK_StockIssueRequest_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueRequest_Item_AssyId] FOREIGN KEY ([AssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueRequest_Item_SubAssyId] FOREIGN KEY ([SubAssyId]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueRequest_Item_SubAssyId2] FOREIGN KEY ([SubAssyId2]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueRequest_Item_SubAssyId3] FOREIGN KEY ([SubAssyId3]) REFERENCES [Item] ([ItemId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueRequest_Stores_StoreIssId] FOREIGN KEY ([StoreIssId]) REFERENCES [Stores] ([StoreId]) ON DELETE CASCADE
);

CREATE TABLE [StockIssueRequestSub] (
    [RequestSubId] int NOT NULL IDENTITY,
    [RequestId] int NOT NULL,
    [SlNo] int NOT NULL,
    [ItemId] int NOT NULL,
    [UtlQty] decimal(18,3) NOT NULL,
    [ReqQty] decimal(18,3) NOT NULL,
    [ReqBalQty] decimal(18,3) NOT NULL,
    [UnitPrice] decimal(18,4) NOT NULL,
    [Remark] nvarchar(500) NULL,
    [BatchNo] nvarchar(50) NULL,
    [Make] nvarchar(50) NULL,
    [RackNo] nvarchar(50) NULL,
    [CostId] int NULL,
    CONSTRAINT [PK_StockIssueRequestSub] PRIMARY KEY ([RequestSubId]),
    CONSTRAINT [FK_StockIssueRequestSub_CostCenter_CostId] FOREIGN KEY ([CostId]) REFERENCES [CostCenter] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockIssueRequestSub_Item_ItemId] FOREIGN KEY ([ItemId]) REFERENCES [Item] ([ItemId]) ON DELETE CASCADE,
    CONSTRAINT [FK_StockIssueRequestSub_StockIssueRequest_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [StockIssueRequest] ([RequestId]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (143, CAST(0 AS bit), 143, N'Route Card Analysis'),
(144, CAST(0 AS bit), 144, N'Stock Issue-Request'),
(145, CAST(0 AS bit), 145, N'CreditDebit Summary Report'),
(146, CAST(0 AS bit), 146, N'TDSummary Report'),
(147, CAST(0 AS bit), 147, N'HSNSummary Report');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_MaterialIssNoteSub_RefRequestSubId] ON [MaterialIssNoteSub] ([RefRequestSubId]);

CREATE INDEX [IX_StockIssueRequest_AssyId] ON [StockIssueRequest] ([AssyId]);

CREATE INDEX [IX_StockIssueRequest_CostId] ON [StockIssueRequest] ([CostId]);

CREATE INDEX [IX_StockIssueRequest_StoreIssId] ON [StockIssueRequest] ([StoreIssId]);

CREATE INDEX [IX_StockIssueRequest_SubAssyId] ON [StockIssueRequest] ([SubAssyId]);

CREATE INDEX [IX_StockIssueRequest_SubAssyId2] ON [StockIssueRequest] ([SubAssyId2]);

CREATE INDEX [IX_StockIssueRequest_SubAssyId3] ON [StockIssueRequest] ([SubAssyId3]);

CREATE INDEX [IX_StockIssueRequestSub_CostId] ON [StockIssueRequestSub] ([CostId]);

CREATE INDEX [IX_StockIssueRequestSub_ItemId] ON [StockIssueRequestSub] ([ItemId]);

CREATE INDEX [IX_StockIssueRequestSub_RequestId] ON [StockIssueRequestSub] ([RequestId]);

ALTER TABLE [MaterialIssNoteSub] ADD CONSTRAINT [FK_MaterialIssNoteSub_StockIssueRequestSub_RefRequestSubId] FOREIGN KEY ([RefRequestSubId]) REFERENCES [StockIssueRequestSub] ([RequestSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260710125346_StockRequestRpt', N'9.0.5');

CREATE TABLE [AppVersions] (
    [Version] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_AppVersions] PRIMARY KEY ([Version])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260711082613_appversion', N'9.0.5');

ALTER TABLE [Users] ADD [ExpiryDate] datetime2 NULL;

ALTER TABLE [Users] ADD [TrialDays] int NOT NULL DEFAULT 0;

UPDATE [Users] SET [ExpiryDate] = NULL, [TrialDays] = 0
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260714044757_trialdays', N'9.0.5');

ALTER TABLE [DebitNote] ADD [Cancel] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [DebitNote] ADD [CancelReason] nvarchar(120) NULL;

ALTER TABLE [CreditNote] ADD [Cancel] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [CreditNote] ADD [CancelReason] nvarchar(120) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260714060636_creditcancel', N'9.0.5');

ALTER TABLE [ProductionSCNComp] ADD [InspectBy] nvarchar(max) NULL;

ALTER TABLE [ProductionReturnCompSub] ADD [EndTime] time NULL;

ALTER TABLE [ProductionReturnCompSub] ADD [PlatedTime] time NULL;

ALTER TABLE [ProductionReturnCompSub] ADD [StartTime] time NULL;

ALTER TABLE [ProductionReturnComp] ADD [ProcessId] int NULL;

ALTER TABLE [ProductionReturnComp] ADD [ShiftId] int NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (35, N'Enables Sharadha-specific Production Log functionality, including customized screen layout, shift selection, vat selection, and other production-related fields as per business requirements.', N'Production Log Configuration', CAST(0 AS bit), N'Production Return Component', N'Sharadha Production Log Customization');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

CREATE INDEX [IX_ProductionReturnComp_ProcessId] ON [ProductionReturnComp] ([ProcessId]);

CREATE INDEX [IX_ProductionReturnComp_ShiftId] ON [ProductionReturnComp] ([ShiftId]);

ALTER TABLE [ProductionReturnComp] ADD CONSTRAINT [FK_ProductionReturnComp_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION;

ALTER TABLE [ProductionReturnComp] ADD CONSTRAINT [FK_ProductionReturnComp_ShiftAllocation_ShiftId] FOREIGN KEY ([ShiftId]) REFERENCES [ShiftAllocation] ([ShiftId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260717040622_prodcompsat', N'9.0.5');

ALTER TABLE [ExpInv] ADD [DeliveryTems] nvarchar(max) NULL;

ALTER TABLE [ExpInv] ADD [PayTerms] nvarchar(max) NULL;

ALTER TABLE [EstimateSub] ADD [Amount] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [Density] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [Height] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [InnerDia] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [Length] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [OuterDia] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [RmPrice] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [RmTotAmount] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [Shape] nvarchar(max) NULL;

ALTER TABLE [Estimate] ADD [Thickness] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [WallThickness] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [Weight] decimal(18,2) NULL;

ALTER TABLE [Estimate] ADD [Width] decimal(18,2) NULL;

ALTER TABLE [EnquirySalesSub] ADD [IsEstiItemTally] bit NOT NULL DEFAULT CAST(0 AS bit);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (148, CAST(0 AS bit), 148, N'PR PO Rating Report');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260718095450_expters', N'9.0.5');

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BiometricExcelSetting]') AND [c].[name] = N'IsColumnsRow');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [BiometricExcelSetting] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [BiometricExcelSetting] DROP COLUMN [IsColumnsRow];

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BiometricExcelSetting]') AND [c].[name] = N'IsMonthRow');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [BiometricExcelSetting] DROP CONSTRAINT [' + @var17 + '];');
ALTER TABLE [BiometricExcelSetting] DROP COLUMN [IsMonthRow];

ALTER TABLE [Users] ADD [DesktopDeviceId] nvarchar(100) NULL;

ALTER TABLE [Users] ADD [DesktopName] nvarchar(100) NULL;

ALTER TABLE [Users] ADD [IpAddress] nvarchar(45) NULL;

ALTER TABLE [Users] ADD [IsDesktop] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Users] ADD [IsMobile] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Users] ADD [MobileDeviceId] nvarchar(100) NULL;

ALTER TABLE [Users] ADD [MobileIpAddress] nvarchar(45) NULL;

ALTER TABLE [Users] ADD [MobileName] nvarchar(100) NULL;

ALTER TABLE [BiometricExcelSetting] ADD [MonthDateColumn] int NOT NULL DEFAULT 0;

ALTER TABLE [BiometricExcelSetting] ADD [MonthDateRow] int NOT NULL DEFAULT 0;

UPDATE [Users] SET [DesktopDeviceId] = NULL, [DesktopName] = NULL, [IpAddress] = NULL, [IsDesktop] = CAST(0 AS bit), [IsMobile] = CAST(0 AS bit), [MobileDeviceId] = NULL, [MobileIpAddress] = NULL, [MobileName] = NULL
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260722100843_usercontrol', N'9.0.5');

CREATE TABLE [Candidate] (
    [CandidateID] int NOT NULL IDENTITY,
    [CandidateName] nvarchar(150) NOT NULL,
    [DOB] datetime2 NOT NULL,
    [Gender] nvarchar(25) NOT NULL,
    [PhoneNo] nvarchar(13) NOT NULL,
    [Gmail] nvarchar(50) NULL,
    [Address] nvarchar(250) NOT NULL,
    [Qualification] nvarchar(50) NULL,
    [Experience] real NOT NULL,
    [Skills] nvarchar(500) NULL,
    [Source] nvarchar(20) NOT NULL,
    [Notice_Period] nvarchar(500) NULL,
    [Current_Salary] decimal(18,4) NOT NULL,
    [Expected_Salary] decimal(18,4) NOT NULL,
    [Position] nvarchar(150) NOT NULL,
    [Department] nvarchar(150) NOT NULL,
    [Status] nvarchar(20) NULL,
    [CreatedBy] nvarchar(40) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(40) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Candidate] PRIMARY KEY ([CandidateID])
);

CREATE TABLE [AppointmentLetter] (
    [AppointmentId] int NOT NULL IDENTITY,
    [AppointmentNo] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [AppointmentDate] datetime2 NOT NULL,
    [CandidateID] int NOT NULL,
    [Position] nvarchar(50) NULL,
    [Introduction] nvarchar(max) NULL,
    [ClosingNotes] nvarchar(max) NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_AppointmentLetter] PRIMARY KEY ([AppointmentId]),
    CONSTRAINT [FK_AppointmentLetter_Candidate_CandidateID] FOREIGN KEY ([CandidateID]) REFERENCES [Candidate] ([CandidateID]) ON DELETE CASCADE
);

CREATE TABLE [OfferLetter] (
    [OfferId] int NOT NULL IDENTITY,
    [OfferNo] nvarchar(max) NOT NULL,
    [Suffix] nvarchar(max) NOT NULL,
    [OfferDate] datetime2 NOT NULL,
    [CandidateID] int NOT NULL,
    [Position] nvarchar(50) NULL,
    [Introduction] nvarchar(max) NULL,
    [ClosingNotes] nvarchar(max) NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_OfferLetter] PRIMARY KEY ([OfferId]),
    CONSTRAINT [FK_OfferLetter_Candidate_CandidateID] FOREIGN KEY ([CandidateID]) REFERENCES [Candidate] ([CandidateID]) ON DELETE CASCADE
);

CREATE TABLE [AppointmetLetterSub] (
    [AppointmentSubId] int NOT NULL IDENTITY,
    [AppointmentId] int NOT NULL,
    [SlNo] int NOT NULL,
    [Title] nvarchar(100) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_AppointmetLetterSub] PRIMARY KEY ([AppointmentSubId]),
    CONSTRAINT [FK_AppointmetLetterSub_AppointmentLetter_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [AppointmentLetter] ([AppointmentId]) ON DELETE CASCADE
);

CREATE TABLE [OfferLetterSub] (
    [OfferSubId] int NOT NULL IDENTITY,
    [OfferId] int NOT NULL,
    [SlNo] int NOT NULL,
    [Title] nvarchar(100) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_OfferLetterSub] PRIMARY KEY ([OfferSubId]),
    CONSTRAINT [FK_OfferLetterSub_OfferLetter_OfferId] FOREIGN KEY ([OfferId]) REFERENCES [OfferLetter] ([OfferId]) ON DELETE CASCADE
);

CREATE INDEX [IX_AppointmentLetter_CandidateID] ON [AppointmentLetter] ([CandidateID]);

CREATE INDEX [IX_AppointmetLetterSub_AppointmentId] ON [AppointmetLetterSub] ([AppointmentId]);

CREATE INDEX [IX_OfferLetter_CandidateID] ON [OfferLetter] ([CandidateID]);

CREATE INDEX [IX_OfferLetterSub_OfferId] ON [OfferLetterSub] ([OfferId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260723051534_hrrecrument', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (36, N'When enabled, multiple processes can be assigned to the same sequence in a Route Card. The quantity is tracked across all processes within the same sequence, and the next process sequence becomes available based on the quantity completed by the required same-sequence processes.', N'Route Card Sub Process Enable', CAST(0 AS bit), N'Route Card', N'Same Sequence Process Flow');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (149, CAST(0 AS bit), 149, N'Candidate'),
(150, CAST(0 AS bit), 150, N'Offer Letter'),
(151, CAST(0 AS bit), 151, N'Appointment Letter');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260723052925_hrscreen', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (152, CAST(0 AS bit), 152, N'Joborder Track');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260723064009_jobtrack', N'9.0.5');

ALTER TABLE [RouteCard] ADD [POQty] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [RouteCard] ADD [RcExtraQty] decimal(18,2) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260724053047_rcqtyrework', N'9.0.5');

DECLARE @var18 sysname;
SELECT @var18 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SubConGRNSub]') AND [c].[name] = N'UnitPrice');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [SubConGRNSub] DROP CONSTRAINT [' + @var18 + '];');
ALTER TABLE [SubConGRNSub] ALTER COLUMN [UnitPrice] decimal(18,4) NOT NULL;

DECLARE @var19 sysname;
SELECT @var19 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PurchaseGRNSub]') AND [c].[name] = N'Qty');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [PurchaseGRNSub] DROP CONSTRAINT [' + @var19 + '];');
ALTER TABLE [PurchaseGRNSub] ALTER COLUMN [Qty] decimal(18,4) NOT NULL;

DECLARE @var20 sysname;
SELECT @var20 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LabourGRNSub]') AND [c].[name] = N'UnitPrice');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [LabourGRNSub] DROP CONSTRAINT [' + @var20 + '];');
ALTER TABLE [LabourGRNSub] ALTER COLUMN [UnitPrice] decimal(18,4) NULL;

DECLARE @var21 sysname;
SELECT @var21 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LabourDcOutgoingSub]') AND [c].[name] = N'UnitPrice');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [LabourDcOutgoingSub] DROP CONSTRAINT [' + @var21 + '];');
ALTER TABLE [LabourDcOutgoingSub] ALTER COLUMN [UnitPrice] decimal(18,4) NOT NULL;

DECLARE @var22 sysname;
SELECT @var22 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EnquirySalesSub]') AND [c].[name] = N'UnitPrice');
IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [EnquirySalesSub] DROP CONSTRAINT [' + @var22 + '];');
ALTER TABLE [EnquirySalesSub] ALTER COLUMN [UnitPrice] decimal(18,4) NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260724072508_colvalueschange', N'9.0.5');

ALTER TABLE [StoreInterTransSub] ADD [RcSubIds] nvarchar(200) NULL;

ALTER TABLE [Estimate] ADD [TotalHeadCost] decimal(18,2) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260725082334_addrcsubidininterstore', N'9.0.5');

ALTER TABLE [MfgQuoteSub] ADD [EstiamateSubId] int NULL;

CREATE INDEX [IX_MfgQuoteSub_EstiamateSubId] ON [MfgQuoteSub] ([EstiamateSubId]);

ALTER TABLE [MfgQuoteSub] ADD CONSTRAINT [FK_MfgQuoteSub_EstimateSub_EstiamateSubId] FOREIGN KEY ([EstiamateSubId]) REFERENCES [EstimateSub] ([EstiamateSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260730055029_estimateinquote', N'9.0.5');

ALTER TABLE [MfgQuoteSub] DROP CONSTRAINT [FK_MfgQuoteSub_EstimateSub_EstiamateSubId];

EXEC sp_rename N'[MfgQuoteSub].[EstiamateSubId]', N'EstiamateId', 'COLUMN';

EXEC sp_rename N'[MfgQuoteSub].[IX_MfgQuoteSub_EstiamateSubId]', N'IX_MfgQuoteSub_EstiamateId', 'INDEX';

ALTER TABLE [MfgQuoteSub] ADD CONSTRAINT [FK_MfgQuoteSub_Estimate_EstiamateId] FOREIGN KEY ([EstiamateId]) REFERENCES [Estimate] ([EstiamateId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260730070319_estimateinquoterefid', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (153, CAST(0 AS bit), 153, N'Material_stockLeft');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260730121321_Matleftstock', N'9.0.5');

CREATE TABLE [QmsDocumentHeader] (
    [HeaderId] int NOT NULL IDENTITY,
    [HeaderName] nvarchar(250) NOT NULL,
    [ParentHeaderId] int NULL,
    [CreatedBy] nvarchar(100) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(100) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_QmsDocumentHeader] PRIMARY KEY ([HeaderId])
);

CREATE TABLE [QmsDocument] (
    [DocumentId] int NOT NULL IDENTITY,
    [HeaderId] int NOT NULL,
    [DocumentNo] nvarchar(max) NOT NULL,
    [DocumentName] nvarchar(max) NOT NULL,
    [RevisionNo] nvarchar(max) NOT NULL,
    [EffectiveDate] datetime2 NULL,
    [ReviewDueDate] datetime2 NULL,
    [ExpiryDate] datetime2 NULL,
    [FileName] nvarchar(max) NOT NULL,
    [FileType] nvarchar(max) NULL,
    [FileContent] varbinary(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [Status] nvarchar(max) NULL,
    CONSTRAINT [PK_QmsDocument] PRIMARY KEY ([DocumentId]),
    CONSTRAINT [FK_QmsDocument_QmsDocumentHeader_HeaderId] FOREIGN KEY ([HeaderId]) REFERENCES [QmsDocumentHeader] ([HeaderId]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (154, CAST(0 AS bit), 154, N'Qmsdocuments');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_QmsDocument_HeaderId] ON [QmsDocument] ([HeaderId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260731084257_qms', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (155, CAST(0 AS bit), 155, N'VendorPerformance');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260804132247_VendorPer', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (37, N'When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the Credit Note without a valid prefix.', N'Prefix', CAST(0 AS bit), N'Credit Note', N'Document Number Prefix Requirement'),
(38, N'When enabled, a prefix must be defined for the document number. The system will not allow saving or generating the Debit Note without a valid prefix.', N'Prefix', CAST(0 AS bit), N'Debit Note', N'Document Number Prefix Requirement');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260805045714_screenmana', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [ScreenCode], [ScreenName])
VALUES (156, CAST(0 AS bit), 156, N'OperatorSummary');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260806085022_ProdOpt', N'9.0.5');

ALTER TABLE [Screens] ADD [Navigation] nvarchar(max) NOT NULL DEFAULT N'';

CREATE TABLE [CustomScreenSetting] (
    [CustomId] int NOT NULL IDENTITY,
    [Header] nvarchar(max) NOT NULL,
    [CustomChildId] int NOT NULL,
    [ScreenId] int NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    [Icon] nvarchar(max) NOT NULL,
    [Color] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    CONSTRAINT [PK_CustomScreenSetting] PRIMARY KEY ([CustomId])
);

UPDATE [Screens] SET [Navigation] = N'user'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'category'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'uom'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'state'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'currency'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'userRights'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'stores'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'rawMaterialList'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'factorlist'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'processList'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'machineList'
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'groupingList'
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'itemList'
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'hsnMaster'
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'customer'
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'expense'
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'screenManagement'
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'vendor'
WHERE [Id] = 18;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'bomList'
WHERE [Id] = 19;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'income'
WHERE [Id] = 20;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'currency_today'
WHERE [Id] = 21;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'bank'
WHERE [Id] = 22;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'myCompany'
WHERE [Id] = 23;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'correspondenceList'
WHERE [Id] = 24;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'master-upload'
WHERE [Id] = 25;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'hrMaster/holidayList'
WHERE [Id] = 26;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Staff'
WHERE [Id] = 27;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'leaveType'
WHERE [Id] = 28;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'employeeLeaveBalance'
WHERE [Id] = 29;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'leaveApplication'
WHERE [Id] = 30;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'project-type-master'
WHERE [Id] = 31;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'costCenter'
WHERE [Id] = 32;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'userLevelAuthorization'
WHERE [Id] = 33;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'shiftAllocation'
WHERE [Id] = 34;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N''
WHERE [Id] = 35;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'mfgQuoteList'
WHERE [Id] = 36;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'terms-and-conditions'
WHERE [Id] = 37;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Leads'
WHERE [Id] = 38;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'enquirySales'
WHERE [Id] = 39;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'approval'
WHERE [Id] = 40;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'mfgPOList'
WHERE [Id] = 41;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'mfgDcList'
WHERE [Id] = 42;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'generalSettings'
WHERE [Id] = 43;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'store-map'
WHERE [Id] = 44;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'PerformaInvList'
WHERE [Id] = 45;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'scnGenList'
WHERE [Id] = 46;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'materialRequisitionList'
WHERE [Id] = 47;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'minIssList'
WHERE [Id] = 48;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'EnquiryPurchase'
WHERE [Id] = 49;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'materialReqAnalysis'
WHERE [Id] = 50;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'print-management'
WHERE [Id] = 51;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'enquiryFeasibility'
WHERE [Id] = 52;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'jobOrderList'
WHERE [Id] = 53;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'productionIssueList'
WHERE [Id] = 54;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'productionReturnAssyList'
WHERE [Id] = 55;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'productionAssySCNList'
WHERE [Id] = 56;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'tcIssueList'
WHERE [Id] = 57;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'tcReturnList'
WHERE [Id] = 58;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'instantSearch'
WHERE [Id] = 59;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'routeCardList'
WHERE [Id] = 60;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'production-log-settings'
WHERE [Id] = 61;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'productionLogList'
WHERE [Id] = 62;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Process Flow-RC'
WHERE [Id] = 63;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'MaintenanceSchedule'
WHERE [Id] = 64;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'MaintenanceProcess'
WHERE [Id] = 65;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'BreakdownMaintenance'
WHERE [Id] = 66;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'CalibrationMaintenance'
WHERE [Id] = 67;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'productionCompIssueList'
WHERE [Id] = 68;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'storeIntertransList'
WHERE [Id] = 69;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'productionCompReturnList'
WHERE [Id] = 70;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'productionCompSCNList'
WHERE [Id] = 71;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'contractReviewMasterList'
WHERE [Id] = 72;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'contractReviewCheckList'
WHERE [Id] = 73;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'stockPosition'
WHERE [Id] = 74;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'purchaseQuoteList'
WHERE [Id] = 75;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'PurchPOList'
WHERE [Id] = 76;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'purchaseGRNList'
WHERE [Id] = 77;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'purchaseSCNList'
WHERE [Id] = 78;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'purchaseInvoiceList'
WHERE [Id] = 79;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'mfgInvList'
WHERE [Id] = 80;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'subConDcOutList'
WHERE [Id] = 81;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'subConGrnList'
WHERE [Id] = 82;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'subConScnList'
WHERE [Id] = 83;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'subConInvList'
WHERE [Id] = 84;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'expInvList'
WHERE [Id] = 85;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'MasterInspection'
WHERE [Id] = 86;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'FinalInspection'
WHERE [Id] = 87;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'IncomingInspection'
WHERE [Id] = 88;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'InspectionSettings'
WHERE [Id] = 89;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'DefectInfo'
WHERE [Id] = 90;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'assemblyReqAnalysis'
WHERE [Id] = 91;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'labourGRNList'
WHERE [Id] = 92;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'labourSCNList'
WHERE [Id] = 93;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'labourDcoutgoingList'
WHERE [Id] = 94;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'LabourInvoiceList'
WHERE [Id] = 95;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'rcReleaseList'
WHERE [Id] = 96;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Excel Upload'
WHERE [Id] = 97;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'creditNoteList'
WHERE [Id] = 98;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'print-management'
WHERE [Id] = 99;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'LabourCostManagement'
WHERE [Id] = 100;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'costcalculator'
WHERE [Id] = 101;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'SalesTrack'
WHERE [Id] = 102;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'debitNoteList'
WHERE [Id] = 103;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Tags'
WHERE [Id] = 104;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'labourTrack'
WHERE [Id] = 105;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'PaymentList'
WHERE [Id] = 106;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'AdvanceAdjustmentList'
WHERE [Id] = 107;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'ReceiptList'
WHERE [Id] = 108;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Fundtransactions'
WHERE [Id] = 109;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'dashboard'
WHERE [Id] = 110;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'StockLedger'
WHERE [Id] = 111;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'StockAnalysis'
WHERE [Id] = 112;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'dc-inout-report'
WHERE [Id] = 113;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Pending_Bills'
WHERE [Id] = 114;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'PaidBills'
WHERE [Id] = 115;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'serviceBills'
WHERE [Id] = 116;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'SalesPoPending'
WHERE [Id] = 117;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'PendingStatements'
WHERE [Id] = 118;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'ToolCribReport'
WHERE [Id] = 119;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'ItemWiseReport'
WHERE [Id] = 120;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'confirmationaccounts'
WHERE [Id] = 121;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'stockPositionInternalExternal'
WHERE [Id] = 122;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'taxDetailsList'
WHERE [Id] = 123;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Profit_LossAccounts'
WHERE [Id] = 124;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'ItemModificationReport'
WHERE [Id] = 125;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'RejectionMaster'
WHERE [Id] = 126;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Daybook'
WHERE [Id] = 127;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'labourpending'
WHERE [Id] = 128;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'po-tally'
WHERE [Id] = 129;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'ProductionPending'
WHERE [Id] = 130;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Rejection'
WHERE [Id] = 131;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'GSTITC'
WHERE [Id] = 132;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'hr-hrmaster'
WHERE [Id] = 133;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'biometric-Excel'
WHERE [Id] = 134;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'print-salaryHeadSettings'
WHERE [Id] = 135;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'salaryList'
WHERE [Id] = 136;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'attendanceList'
WHERE [Id] = 137;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'staffLoanList'
WHERE [Id] = 138;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'bomLabourList'
WHERE [Id] = 139;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Ratings'
WHERE [Id] = 140;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Purchase-Sales_Track'
WHERE [Id] = 141;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'estimationList'
WHERE [Id] = 142;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'RouteCardAnalysis'
WHERE [Id] = 143;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'stockIssReqList'
WHERE [Id] = 144;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'creditdebitSummaryReport'
WHERE [Id] = 145;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'tdsSummaryReport'
WHERE [Id] = 146;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'hsnCodeSummaryReport'
WHERE [Id] = 147;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'prpoRating'
WHERE [Id] = 148;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'candidate'
WHERE [Id] = 149;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'offer_Letter'
WHERE [Id] = 150;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'appointment_Letter'
WHERE [Id] = 151;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'joborderAnalysis'
WHERE [Id] = 152;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'Material_stockLeft'
WHERE [Id] = 153;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'qmsdocuments'
WHERE [Id] = 154;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'VendorPerformance'
WHERE [Id] = 155;
SELECT @@ROWCOUNT;


UPDATE [Screens] SET [Navigation] = N'OperatorSummary'
WHERE [Id] = 156;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (157, CAST(0 AS bit), N'bomPRScn', 157, N'BOM PRSCN'),
(158, CAST(0 AS bit), N'summarygraphs', 158, N'Summary and Graphs'),
(159, CAST(0 AS bit), N'customscreensetting', 159, N'CustomScreenSetting');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260807113009_customSett', N'9.0.5');

ALTER TABLE [Users] ADD [IsDefaultMail] bit NOT NULL DEFAULT CAST(0 AS bit);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (39, N'When enabled, the system will use the Custom Navigation configuration defined in Custom Screen Settings. When disabled, the system will use the default navigation menu.', N'CustomNavigation', CAST(0 AS bit), N'Custom Navigation', N'Custom Navigation Requirement');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

UPDATE [Users] SET [IsDefaultMail] = CAST(0 AS bit)
WHERE [UserId] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260808093858_custom', N'9.0.5');

ALTER TABLE [MfgQuote] ADD [ItemUnits] nvarchar(100) NULL;

ALTER TABLE [MfgQuote] ADD [Regards] nvarchar(300) NULL;

CREATE TABLE [ProcessEmployeeAssigns] (
    [AssignmentId] int NOT NULL IDENTITY,
    [WeekNo] int NOT NULL,
    [fromDate] date NOT NULL,
    [toDate] date NOT NULL,
    [ProcessId] int NOT NULL,
    [StaffId] int NOT NULL,
    [CreatedBy] nvarchar(50) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(50) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_ProcessEmployeeAssigns] PRIMARY KEY ([AssignmentId]),
    CONSTRAINT [FK_ProcessEmployeeAssigns_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProcessEmployeeAssigns_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES [Staff] ([StaffID]) ON DELETE CASCADE
);

CREATE TABLE [ProductionAttendancelog] (
    [Id] int NOT NULL IDENTITY,
    [WeekNo] int NOT NULL,
    [ProcessId] int NOT NULL,
    [StaffId] int NOT NULL,
    [Ldetail] nvarchar(max) NULL,
    [OtDetail] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    [InTime] nvarchar(max) NULL,
    [OutTime] nvarchar(max) NULL,
    CONSTRAINT [PK_ProductionAttendancelog] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductionAttendancelog_Process_ProcessId] FOREIGN KEY ([ProcessId]) REFERENCES [Process] ([ProcessId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductionAttendancelog_Staff_StaffId] FOREIGN KEY ([StaffId]) REFERENCES [Staff] ([StaffID]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (160, CAST(0 AS bit), N'processemployeeassignlist', 160, N'ProcessEmployeeAssign'),
(161, CAST(0 AS bit), N'productionattendanceloglist', 161, N'ProductionAttendancelog');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_ProcessEmployeeAssigns_ProcessId] ON [ProcessEmployeeAssigns] ([ProcessId]);

CREATE INDEX [IX_ProcessEmployeeAssigns_StaffId] ON [ProcessEmployeeAssigns] ([StaffId]);

CREATE INDEX [IX_ProductionAttendancelog_ProcessId] ON [ProductionAttendancelog] ([ProcessId]);

CREATE INDEX [IX_ProductionAttendancelog_StaffId] ON [ProductionAttendancelog] ([StaffId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260811122144_prodAttend', N'9.0.5');

ALTER TABLE [Item] ADD [CutSize] nvarchar(max) NULL;

ALTER TABLE [Item] ADD [FinDia] nvarchar(max) NULL;

ALTER TABLE [Item] ADD [FinLen] nvarchar(max) NULL;

ALTER TABLE [Item] ADD [FinSqrLen] nvarchar(max) NULL;

ALTER TABLE [Item] ADD [FinSqrThk] nvarchar(max) NULL;

ALTER TABLE [Item] ADD [FinSqrWid] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260812042117_itemfield', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (162, CAST(0 AS bit), N'StoreAddReport', 162, N'Store Add Summary'),
(163, CAST(0 AS bit), N'ProductionWorkOrderIssueAssemblyComponent', 163, N'Production WorkOrder Issue');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260819040717_prodissueord', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (164, CAST(0 AS bit), N'matIssueNoteSummaryReport', 164, N'MaterialIssueNote Report'),
(165, CAST(0 AS bit), N'incomingInspectionReport', 165, N'Inspection Report');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260819105010_insprpt', N'9.0.5');

ALTER TABLE [IncomingInspections] ADD [RefLabGRNSubId] int NULL;

ALTER TABLE [IncomingInspections] ADD [RefSubconGRNSubId] int NULL;

ALTER TABLE [FinalInspection] ADD [RefLabDcSubID] int NULL;

CREATE INDEX [IX_IncomingInspections_RefLabGRNSubId] ON [IncomingInspections] ([RefLabGRNSubId]);

CREATE INDEX [IX_IncomingInspections_RefSubconGRNSubId] ON [IncomingInspections] ([RefSubconGRNSubId]);

CREATE INDEX [IX_FinalInspection_RefLabDcSubID] ON [FinalInspection] ([RefLabDcSubID]);

ALTER TABLE [FinalInspection] ADD CONSTRAINT [FK_FinalInspection_LabourDcOutgoingSub_RefLabDcSubID] FOREIGN KEY ([RefLabDcSubID]) REFERENCES [LabourDcOutgoingSub] ([DcSubId]) ON DELETE NO ACTION;

ALTER TABLE [IncomingInspections] ADD CONSTRAINT [FK_IncomingInspections_LabourGRNSub_RefLabGRNSubId] FOREIGN KEY ([RefLabGRNSubId]) REFERENCES [LabourGRNSub] ([GRNSubId]) ON DELETE NO ACTION;

ALTER TABLE [IncomingInspections] ADD CONSTRAINT [FK_IncomingInspections_SubConGRNSub_RefSubconGRNSubId] FOREIGN KEY ([RefSubconGRNSubId]) REFERENCES [SubConGRNSub] ([GRNSubId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260821111406_inspectSat', N'9.0.5');

ALTER TABLE [SubConDcOutSub] ADD [DueDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [SubConDcOutSub] ADD [Weightkgs] decimal(18,2) NULL;

ALTER TABLE [PerformaInv] ADD [BoxSize] decimal(18,2) NULL;

ALTER TABLE [PerformaInv] ADD [GrossWt] decimal(18,2) NULL;

ALTER TABLE [PerformaInv] ADD [NetWt] decimal(18,2) NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (166, CAST(0 AS bit), N'ProductionReport', 166, N'Daily Log Summary');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260825111606_netPerform', N'9.0.5');

DECLARE @var23 sysname;
SELECT @var23 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SubConDcOutSub]') AND [c].[name] = N'DueDate');
IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [SubConDcOutSub] DROP CONSTRAINT [' + @var23 + '];');
ALTER TABLE [SubConDcOutSub] ALTER COLUMN [DueDate] datetime2 NULL;

CREATE TABLE [DBBackupSetting] (
    [Id] int NOT NULL IDENTITY,
    [SystemId] int NULL,
    [DatabaseName] nvarchar(max) NOT NULL,
    [BackupPath] nvarchar(max) NOT NULL,
    [BackupType] nvarchar(max) NOT NULL,
    [Frequency] nvarchar(max) NOT NULL,
    [BackupTime] time NULL,
    [RetentionDays] int NOT NULL,
    [IsEnabled] bit NOT NULL,
    [LastBackupDate] datetime2 NULL,
    [LastBackupFile] nvarchar(max) NULL,
    [LastBackupStatus] nvarchar(max) NULL,
    [LastBackupMessage] nvarchar(max) NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_DBBackupSetting] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260826113907_dbbacksett', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (167, CAST(0 AS bit), N'live-dashboard', 167, N'Production Live View');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260827073928_livedash', N'9.0.5');

CREATE TABLE [ChatConversation] (
    [Id] int NOT NULL IDENTITY,
    [User1Id] int NOT NULL,
    [User2Id] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastMessageDate] datetime2 NULL,
    CONSTRAINT [PK_ChatConversation] PRIMARY KEY ([Id])
);

CREATE TABLE [MessengerScreenUserSettings] (
    [Id] int NOT NULL IDENTITY,
    [ScreenCode] int NOT NULL,
    [FromUserId] int NOT NULL,
    [UserId] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreatedDate] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_MessengerScreenUserSettings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MessengerScreenUserSettings_Screens_ScreenCode] FOREIGN KEY ([ScreenCode]) REFERENCES [Screens] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MessengerScreenUserSettings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
);

CREATE TABLE [ChatMessage] (
    [Id] bigint NOT NULL IDENTITY,
    [ConversationId] int NOT NULL,
    [SenderId] int NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [SentDate] datetime2 NOT NULL,
    [IsRead] bit NOT NULL,
    [ReadDate] datetime2 NULL,
    CONSTRAINT [PK_ChatMessage] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ChatMessage_ChatConversation_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [ChatConversation] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [ChatMessageAttachment] (
    [Id] bigint NOT NULL IDENTITY,
    [MessageId] bigint NOT NULL,
    [FileName] nvarchar(255) NOT NULL,
    [FilePath] nvarchar(500) NOT NULL,
    [ContentType] nvarchar(100) NOT NULL,
    [FileSize] bigint NULL,
    [CreatedDate] datetime2 NOT NULL,
    [Image] varbinary(max) NULL,
    CONSTRAINT [PK_ChatMessageAttachment] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ChatMessageAttachment_ChatMessage_MessageId] FOREIGN KEY ([MessageId]) REFERENCES [ChatMessage] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (168, CAST(0 AS bit), N'MessengerScreenUserSetting', 168, N'MessengerScreenUserSetting'),
(169, CAST(0 AS bit), N'messenger', 169, N'ERPScreenChatNotification');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

CREATE INDEX [IX_ChatMessage_ConversationId] ON [ChatMessage] ([ConversationId]);

CREATE INDEX [IX_ChatMessageAttachment_MessageId] ON [ChatMessageAttachment] ([MessageId]);

CREATE INDEX [IX_MessengerScreenUserSettings_ScreenCode] ON [MessengerScreenUserSettings] ([ScreenCode]);

CREATE INDEX [IX_MessengerScreenUserSettings_UserId] ON [MessengerScreenUserSettings] ([UserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260827113631_messenger', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (40, N'When enabled, User Can Select the Excel Upload2 Sheet for UploadQuotation For Inovit Fusion.', N'ExcelUploadSheet2', CAST(0 AS bit), N'Quotation', N'EnableExcelUpload2');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (170, CAST(0 AS bit), N'gstr1', 170, N'GSTR1');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260903065906_invfus', N'9.0.5');

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (41, N'When enabled, the Digital Signature feature will be available in the application.', N'DigitalSignatureEnable', CAST(0 AS bit), N'Digital Signature', N'DigitalSignatureEnable');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260915070559_digsign', N'9.0.5');

ALTER TABLE [MfgQuoteSub] ADD [MATLSPCN] nvarchar(max) NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (42, N'When this setting is enabled, Forging Estimation Sheet based upload to Quatation and Add New Field ''MATL.SPCN''.', N'QUATATION Excel Upload - ForgingCal', CAST(0 AS bit), N'Quotation', N'Enable Setting Based on Forging Calculation based upload');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260916104408_rrforgqte', N'9.0.5');

COMMIT;
GO

