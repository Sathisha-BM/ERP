BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] ON;
INSERT INTO [ScreenManagements] ([Id], [Description], [Display], [Required], [ScreenName], [Topic])
VALUES (47, N'When enabled, manually entered Work Order Numbers in the Sales Order screen will be validated customer-wise, allowing the same Work Order Number for different customers but preventing duplicate Work Order Numbers for the same customer.', N'Manual Work Order', CAST(0 AS bit), N'Sales-Order', N'Customer-Wise Work Order Number');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Display', N'Required', N'ScreenName', N'Topic') AND [object_id] = OBJECT_ID(N'[ScreenManagements]'))
    SET IDENTITY_INSERT [ScreenManagements] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261104114147_manwono', N'9.0.5');

COMMIT;
GO

