BEGIN TRANSACTION;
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

COMMIT;
GO

