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
CREATE TABLE [AuditEvents] (
    [Id] uniqueidentifier NOT NULL,
    [Action] nvarchar(max) NOT NULL,
    [EntityType] nvarchar(max) NOT NULL,
    [EntityId] uniqueidentifier NOT NULL,
    [PerformedByUserId] uniqueidentifier NULL,
    [Details] nvarchar(max) NOT NULL,
    [OccurredAt] datetime2 NOT NULL,
    CONSTRAINT [PK_AuditEvents] PRIMARY KEY ([Id])
);

CREATE TABLE [CrisisEvents] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [StartedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_CrisisEvents] PRIMARY KEY ([Id])
);

CREATE TABLE [Resources] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Unit] nvarchar(max) NOT NULL,
    [QuantityAvailable] int NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    CONSTRAINT [PK_Resources] PRIMARY KEY ([Id])
);

CREATE TABLE [Shelters] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [Capacity] int NOT NULL,
    [CurrentOccupancy] int NOT NULL,
    [IsOpen] bit NOT NULL,
    CONSTRAINT [PK_Shelters] PRIMARY KEY ([Id])
);

CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

CREATE TABLE [AssistanceRequests] (
    [Id] uniqueidentifier NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [AidNeeded] nvarchar(max) NOT NULL,
    [PeopleAffected] int NOT NULL,
    [Urgency] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [RequestedByUserId] uniqueidentifier NOT NULL,
    [CrisisEventId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_AssistanceRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AssistanceRequests_CrisisEvents_CrisisEventId] FOREIGN KEY ([CrisisEventId]) REFERENCES [CrisisEvents] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssistanceRequests_Users_RequestedByUserId] FOREIGN KEY ([RequestedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AiRecommendations] (
    [Id] uniqueidentifier NOT NULL,
    [AssistanceRequestId] uniqueidentifier NOT NULL,
    [SuggestedUrgency] nvarchar(max) NOT NULL,
    [Confidence] float NOT NULL,
    [Rationale] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [Decision] nvarchar(max) NOT NULL,
    [FinalUrgency] nvarchar(max) NULL,
    [ReviewedByUserId] uniqueidentifier NULL,
    [ReviewReason] nvarchar(max) NULL,
    [ReviewedAt] datetime2 NULL,
    CONSTRAINT [PK_AiRecommendations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AiRecommendations_AssistanceRequests_AssistanceRequestId] FOREIGN KEY ([AssistanceRequestId]) REFERENCES [AssistanceRequests] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Allocations] (
    [Id] uniqueidentifier NOT NULL,
    [AssistanceRequestId] uniqueidentifier NOT NULL,
    [ShelterId] uniqueidentifier NULL,
    [ResourceId] uniqueidentifier NULL,
    [Quantity] int NOT NULL,
    [AllocatedByUserId] uniqueidentifier NOT NULL,
    [AllocatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Allocations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Allocations_AssistanceRequests_AssistanceRequestId] FOREIGN KEY ([AssistanceRequestId]) REFERENCES [AssistanceRequests] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Allocations_Resources_ResourceId] FOREIGN KEY ([ResourceId]) REFERENCES [Resources] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Allocations_Shelters_ShelterId] FOREIGN KEY ([ShelterId]) REFERENCES [Shelters] ([Id]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'IsActive', N'Name', N'StartedAt', N'Type') AND [object_id] = OBJECT_ID(N'[CrisisEvents]'))
    SET IDENTITY_INSERT [CrisisEvents] ON;
INSERT INTO [CrisisEvents] ([Id], [Description], [IsActive], [Name], [StartedAt], [Type])
VALUES ('22222222-2222-2222-2222-222222222222', N'Seed Crisis used for testing.', CAST(1 AS bit), N'Southern Province Floods', '2026-11-20T00:00:00.0000000Z', N'Flood');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'IsActive', N'Name', N'StartedAt', N'Type') AND [object_id] = OBJECT_ID(N'[CrisisEvents]'))
    SET IDENTITY_INSERT [CrisisEvents] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'PasswordHash', N'Role') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([Id], [CreatedAt], [Email], [FullName], [IsActive], [PasswordHash], [Role])
VALUES ('11111111-1111-1111-1111-111111111111', '2026-11-26T00:00:00.0000000Z', N'citizen@test.local', N'Test Citizen', CAST(1 AS bit), N'SEED-ONLY-NOT-A-REAL-HASH', N'Citizen');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'PasswordHash', N'Role') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;

CREATE INDEX [IX_AiRecommendations_AssistanceRequestId] ON [AiRecommendations] ([AssistanceRequestId]);

CREATE INDEX [IX_Allocations_AssistanceRequestId] ON [Allocations] ([AssistanceRequestId]);

CREATE INDEX [IX_Allocations_ResourceId] ON [Allocations] ([ResourceId]);

CREATE INDEX [IX_Allocations_ShelterId] ON [Allocations] ([ShelterId]);

CREATE INDEX [IX_AssistanceRequests_CrisisEventId] ON [AssistanceRequests] ([CrisisEventId]);

CREATE INDEX [IX_AssistanceRequests_RequestedByUserId] ON [AssistanceRequests] ([RequestedByUserId]);

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126140242_InitialCreate', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
UPDATE [Users] SET [PasswordHash] = N'$2b$12$V3692I936tFM/cX1p9miBOmwiQm8Jp9lmirzRC11odtdFP3idAkfq'
WHERE [Id] = '11111111-1111-1111-1111-111111111111';
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126165527_SeedRealCitizenPasswordHash', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Notifications] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Title] nvarchar(150) NOT NULL,
    [Message] nvarchar(1000) NOT NULL,
    [DeduplicationKey] nvarchar(200) NOT NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_Notifications_UserId_DeduplicationKey] ON [Notifications] ([UserId], [DeduplicationKey]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126203044_AddNotifications', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE UNIQUE INDEX [IX_Allocations_AssistanceRequestId] ON [Allocations] ([AssistanceRequestId]) WHERE [ResourceId] IS NOT NULL WITH (DROP_EXISTING = ON);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126210142_AddAllocationUniqueIndexes', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[Allocations].[IX_Allocations_AssistanceRequestId]', N'IX_Allocations_AssistanceRequestId_Resource', 'INDEX';

CREATE UNIQUE INDEX [IX_Allocations_AssistanceRequestId_Shelter] ON [Allocations] ([AssistanceRequestId]) WHERE [ShelterId] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126220156_FixAllocationUniqueIndexes', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Organisations] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [RegistrationNumber] nvarchar(100) NULL,
    [ContactEmail] nvarchar(max) NOT NULL,
    [ContactPhone] nvarchar(max) NULL,
    [Address] nvarchar(max) NOT NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Organisations] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_Organisations_RegistrationNumber] ON [Organisations] ([RegistrationNumber]) WHERE [RegistrationNumber] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261128112050_AddOrganisations', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME(OBJECT_NAME([c].[default_object_id]))
FROM [sys].[columns] [c]
WHERE [c].[object_id] = OBJECT_ID(N'[Shelters]') AND [c].[name] = N'Name';
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Shelters] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Shelters] ALTER COLUMN [Name] nvarchar(150) NOT NULL;

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME(OBJECT_NAME([c].[default_object_id]))
FROM [sys].[columns] [c]
WHERE [c].[object_id] = OBJECT_ID(N'[Shelters]') AND [c].[name] = N'Address';
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Shelters] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Shelters] ALTER COLUMN [Address] nvarchar(500) NOT NULL;

ALTER TABLE [Shelters] ADD [Availability] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Shelters] ADD [WheelchairAccessible] bit NOT NULL DEFAULT CAST(0 AS bit);

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME(OBJECT_NAME([c].[default_object_id]))
FROM [sys].[columns] [c]
WHERE [c].[object_id] = OBJECT_ID(N'[Resources]') AND [c].[name] = N'Name';
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Resources] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [Resources] ALTER COLUMN [Name] nvarchar(150) NOT NULL;

ALTER TABLE [Resources] ADD [ReorderLevel] int NOT NULL DEFAULT 0;

ALTER TABLE [Resources] ADD [StorageLocation] nvarchar(500) NOT NULL DEFAULT N'';

CREATE TABLE [ResourceMovements] (
    [Id] uniqueidentifier NOT NULL,
    [ResourceId] uniqueidentifier NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    [Reason] nvarchar(300) NOT NULL,
    [PerformedByUserId] uniqueidentifier NOT NULL,
    [AssistanceRequestId] uniqueidentifier NULL,
    [OccurredAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ResourceMovements] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ResourceMovements_Resources_ResourceId] FOREIGN KEY ([ResourceId]) REFERENCES [Resources] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ShelterFacilities] (
    [Id] uniqueidentifier NOT NULL,
    [ShelterId] uniqueidentifier NOT NULL,
    [Name] nvarchar(80) NOT NULL,
    [IsAccessible] bit NOT NULL,
    CONSTRAINT [PK_ShelterFacilities] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ShelterFacilities_Shelters_ShelterId] FOREIGN KEY ([ShelterId]) REFERENCES [Shelters] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_ResourceMovements_ResourceId_OccurredAt] ON [ResourceMovements] ([ResourceId], [OccurredAt]);

CREATE INDEX [IX_ShelterFacilities_ShelterId] ON [ShelterFacilities] ([ShelterId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261128122524_CompletePhase3ShelterResourceManagement', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Volunteers] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [OrganisationId] uniqueidentifier NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [EmergencyContactName] nvarchar(max) NOT NULL,
    [EmergencyContactPhone] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Volunteers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Volunteers_Organisations_OrganisationId] FOREIGN KEY ([OrganisationId]) REFERENCES [Organisations] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Volunteers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VolunteerAssignments] (
    [Id] uniqueidentifier NOT NULL,
    [VolunteerId] uniqueidentifier NOT NULL,
    [CrisisEventId] uniqueidentifier NOT NULL,
    [OrganisationId] uniqueidentifier NULL,
    [Title] nvarchar(150) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [OperationalArea] nvarchar(150) NOT NULL,
    [StartsAt] datetime2 NOT NULL,
    [EndsAt] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [AssignedByUserId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [AcceptedAt] datetime2 NULL,
    [CompletedAt] datetime2 NULL,
    [VerifiedByUserId] uniqueidentifier NULL,
    [VerifiedAt] datetime2 NULL,
    [CompletionNotes] nvarchar(max) NULL,
    CONSTRAINT [PK_VolunteerAssignments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VolunteerAssignments_CrisisEvents_CrisisEventId] FOREIGN KEY ([CrisisEventId]) REFERENCES [CrisisEvents] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VolunteerAssignments_Volunteers_VolunteerId] FOREIGN KEY ([VolunteerId]) REFERENCES [Volunteers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VolunteerAvailabilities] (
    [Id] uniqueidentifier NOT NULL,
    [VolunteerId] uniqueidentifier NOT NULL,
    [AvailableFrom] datetime2 NOT NULL,
    [AvailableTo] datetime2 NOT NULL,
    [OperationalArea] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_VolunteerAvailabilities] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VolunteerAvailabilities_Volunteers_VolunteerId] FOREIGN KEY ([VolunteerId]) REFERENCES [Volunteers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VolunteerSkills] (
    [Id] uniqueidentifier NOT NULL,
    [VolunteerId] uniqueidentifier NOT NULL,
    [Name] nvarchar(80) NOT NULL,
    [Proficiency] nvarchar(max) NULL,
    CONSTRAINT [PK_VolunteerSkills] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VolunteerSkills_Volunteers_VolunteerId] FOREIGN KEY ([VolunteerId]) REFERENCES [Volunteers] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_VolunteerAssignments_CrisisEventId] ON [VolunteerAssignments] ([CrisisEventId]);

CREATE INDEX [IX_VolunteerAssignments_VolunteerId_StartsAt_EndsAt] ON [VolunteerAssignments] ([VolunteerId], [StartsAt], [EndsAt]);

CREATE INDEX [IX_VolunteerAvailabilities_VolunteerId] ON [VolunteerAvailabilities] ([VolunteerId]);

CREATE INDEX [IX_Volunteers_OrganisationId] ON [Volunteers] ([OrganisationId]);

CREATE UNIQUE INDEX [IX_Volunteers_UserId] ON [Volunteers] ([UserId]);

CREATE INDEX [IX_VolunteerSkills_VolunteerId] ON [VolunteerSkills] ([VolunteerId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261128124951_AddVolunteerManagement', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [DonationCampaigns] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [CrisisEventId] uniqueidentifier NULL,
    [MonetaryTarget] decimal(18,2) NULL,
    [Currency] nvarchar(3) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [StartsAt] datetime2 NOT NULL,
    [EndsAt] datetime2 NULL,
    [CreatedByUserId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_DonationCampaigns] PRIMARY KEY ([Id])
);

CREATE TABLE [Donors] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NULL,
    [Name] nvarchar(150) NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [Phone] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Donors] PRIMARY KEY ([Id])
);

CREATE TABLE [Donations] (
    [Id] uniqueidentifier NOT NULL,
    [DonorId] uniqueidentifier NOT NULL,
    [CampaignId] uniqueidentifier NULL,
    [CrisisEventId] uniqueidentifier NULL,
    [Type] nvarchar(max) NOT NULL,
    [Status] nvarchar(450) NOT NULL,
    [Amount] decimal(18,2) NULL,
    [Currency] nvarchar(3) NULL,
    [MaterialName] nvarchar(150) NULL,
    [Unit] nvarchar(max) NULL,
    [Quantity] decimal(18,3) NULL,
    [Condition] nvarchar(max) NULL,
    [PaymentReference] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [RecordedByUserId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReceivedAt] datetime2 NULL,
    CONSTRAINT [PK_Donations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Donations_CrisisEvents_CrisisEventId] FOREIGN KEY ([CrisisEventId]) REFERENCES [CrisisEvents] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Donations_DonationCampaigns_CampaignId] FOREIGN KEY ([CampaignId]) REFERENCES [DonationCampaigns] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Donations_Donors_DonorId] FOREIGN KEY ([DonorId]) REFERENCES [Donors] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DonationAllocations] (
    [Id] uniqueidentifier NOT NULL,
    [DonationId] uniqueidentifier NOT NULL,
    [CrisisEventId] uniqueidentifier NULL,
    [ShelterId] uniqueidentifier NULL,
    [Amount] decimal(18,2) NULL,
    [Quantity] decimal(18,3) NULL,
    [Notes] nvarchar(max) NULL,
    [AllocatedByUserId] uniqueidentifier NOT NULL,
    [AllocatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_DonationAllocations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DonationAllocations_CrisisEvents_CrisisEventId] FOREIGN KEY ([CrisisEventId]) REFERENCES [CrisisEvents] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DonationAllocations_Donations_DonationId] FOREIGN KEY ([DonationId]) REFERENCES [Donations] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DonationAllocations_Shelters_ShelterId] FOREIGN KEY ([ShelterId]) REFERENCES [Shelters] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_DonationAllocations_CrisisEventId] ON [DonationAllocations] ([CrisisEventId]);

CREATE INDEX [IX_DonationAllocations_DonationId] ON [DonationAllocations] ([DonationId]);

CREATE INDEX [IX_DonationAllocations_ShelterId] ON [DonationAllocations] ([ShelterId]);

CREATE INDEX [IX_Donations_CampaignId_Status] ON [Donations] ([CampaignId], [Status]);

CREATE INDEX [IX_Donations_CrisisEventId] ON [Donations] ([CrisisEventId]);

CREATE INDEX [IX_Donations_DonorId_CreatedAt] ON [Donations] ([DonorId], [CreatedAt]);

CREATE UNIQUE INDEX [IX_Donors_UserId] ON [Donors] ([UserId]) WHERE [UserId] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261128132212_AddDonationManagement', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [OutboxMessages] (
    [Id] uniqueidentifier NOT NULL,
    [EventType] nvarchar(150) NOT NULL,
    [Payload] nvarchar(max) NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [Attempts] int NOT NULL,
    [OccurredAt] datetime2 NOT NULL,
    [NextAttemptAt] datetime2 NOT NULL,
    [ProcessedAt] datetime2 NULL,
    [LockedUntil] datetime2 NULL,
    [LastError] nvarchar(2000) NULL,
    CONSTRAINT [PK_OutboxMessages] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_OutboxMessages_Status_NextAttemptAt_OccurredAt] ON [OutboxMessages] ([Status], [NextAttemptAt], [OccurredAt]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261128135154_AddReliableOutbox', N'11.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [RequestEvidenceFiles] (
    [Id] uniqueidentifier NOT NULL,
    [AssistanceRequestId] uniqueidentifier NOT NULL,
    [UploadedByUserId] uniqueidentifier NOT NULL,
    [OriginalFileName] nvarchar(255) NOT NULL,
    [StoredFileName] nvarchar(100) NOT NULL,
    [ContentType] nvarchar(100) NOT NULL,
    [SizeBytes] bigint NOT NULL,
    [UploadedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_RequestEvidenceFiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RequestEvidenceFiles_AssistanceRequests_AssistanceRequestId] FOREIGN KEY ([AssistanceRequestId]) REFERENCES [AssistanceRequests] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_RequestEvidenceFiles_AssistanceRequestId_UploadedAt] ON [RequestEvidenceFiles] ([AssistanceRequestId], [UploadedAt]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261128135921_AddRequestEvidenceFiles', N'11.0.0');

COMMIT;
GO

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

