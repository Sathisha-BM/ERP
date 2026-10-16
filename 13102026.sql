BEGIN TRANSACTION;
ALTER TABLE [SubConDcOut] ADD [IsSameItemPlusForWPo] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [MfgPo] ADD [FinalShipmentDate] datetime2 NULL;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] ON;
INSERT INTO [Screens] ([Id], [IsPrintRequired], [Navigation], [ScreenCode], [ScreenName])
VALUES (177, CAST(0 AS bit), N'FeasibilityStudyMasterList', 177, N'Enquiry Feasibility Master');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsPrintRequired', N'Navigation', N'ScreenCode', N'ScreenName') AND [object_id] = OBJECT_ID(N'[Screens]'))
    SET IDENTITY_INSERT [Screens] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261013122941_invitpodc', N'9.0.5');

COMMIT;
GO

