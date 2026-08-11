BEGIN TRANSACTION;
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

COMMIT;
GO

