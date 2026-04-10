BEGIN TRANSACTION;
ALTER TABLE [MfgPoSub] ADD [PoDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260409115307_modifyExcelUploadMaterialreqAnalysis', N'9.0.5');

COMMIT;
GO

