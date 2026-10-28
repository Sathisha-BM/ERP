BEGIN TRANSACTION;
ALTER TABLE [Item] ADD [IsInspection] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261027095313_iteminspect', N'9.0.5');

COMMIT;
GO

