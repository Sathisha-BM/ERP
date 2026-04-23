BEGIN TRANSACTION;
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

COMMIT;
GO

