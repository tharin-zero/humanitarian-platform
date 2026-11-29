BEGIN TRANSACTION;
ALTER TABLE [Allocations] ADD CONSTRAINT [CK_Allocations_ExactlyOneTarget] CHECK (([ShelterId] IS NOT NULL AND [ResourceId] IS NULL) OR ([ShelterId] IS NULL AND [ResourceId] IS NOT NULL));

ALTER TABLE [Allocations] ADD CONSTRAINT [CK_Allocations_PositiveQuantity] CHECK ([Quantity] > 0);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261129160000_EnforceAllocationIntegrity', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Users] ADD [PhoneNumber] nvarchar(30) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261129170000_AddUserPhoneNumberForNotifications', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Users] ADD [EmailNotificationsEnabled] bit NOT NULL DEFAULT CAST(1 AS bit);

ALTER TABLE [Users] ADD [SmsNotificationsEnabled] bit NOT NULL DEFAULT CAST(0 AS bit);

UPDATE [Users] SET [EmailNotificationsEnabled] = CAST(1 AS bit)
WHERE [Id] = '11111111-1111-1111-1111-111111111111';
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261129171000_AddNotificationPreferences', N'11.0.0');

COMMIT;
GO

