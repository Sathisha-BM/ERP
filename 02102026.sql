BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (44, N'Automatically takes the Unit Price from the Item Master when the item is selected in the  Purchase PO,Purchase GRN,Subcon DcOut,Subcon GRN.', N'Unit Price From Item Master', CAST(0 AS bit), N'OutSource', N'Unit Price');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (171, CAST(0 AS bit), N'ProductionAnalysis', 171, N'ProductionAnalysis'),
(172, CAST(0 AS bit), N'PoSummaryReport', 172, N'PO Summary Report'),
(173, CAST(0 AS bit), N'SupplierPoTracker', 173, N'SupplierPoTracker');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260930120655_iftprptadd', N'9.0.5');

ALTER TABLE [PurchaseQuote] ADD [DeliveryTerms] nvarchar(500) NULL;

ALTER TABLE [PurchaseQuote] ADD [PayTerms] nvarchar(500) NULL;

ALTER TABLE [MfgPoSub] ADD [PoExtraQty] decimal(18,2) NOT NULL DEFAULT 0.0;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (45, N'When enabled, the PO quantity can be manually increased beyond the quoted quantity.', N'Allow PO Qty Increase Against Quote', CAST(0 AS bit), N'Sales-Order', N'PO Quantity Increase Against Quote');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (174, CAST(0 AS bit), N'ratecomparisonRpt', 174, N'Unit Price Comparison Report');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

UPDATE [Stores] SET [CanIssue] = CAST(0 AS bit)
WHERE [StoreId] = 2;
SELECT @@ROWCOUNT;


UPDATE [Stores] SET [CanIssue] = CAST(0 AS bit)
WHERE [StoreId] = 3;
SELECT @@ROWCOUNT;


UPDATE [Stores] SET [CanIssue] = CAST(0 AS bit)
WHERE [StoreId] = 4;
SELECT @@ROWCOUNT;


UPDATE [Stores] SET [CanIssue] = CAST(0 AS bit)
WHERE [StoreId] = 5;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261001131637_ratecomprpt', N'9.0.5');

ALTER TABLE [ContractReviewMaster] ADD [ReviewHeaders] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261002060305_mastchecklst', N'9.0.5');

ALTER TABLE [EnquirySales] ADD [CustomerRefNo] nvarchar(50) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261002125717_enqrefno', N'9.0.5');

COMMIT;
GO

