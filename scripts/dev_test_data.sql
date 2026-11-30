-- Dev-only setup for HumanitarianPlatform (localhost\SQLEXPRESS).
-- Run once after applying migrations. This is NOT a migration: it changes no schema
-- and must never be applied to production. Demo password for all seeded accounts: Demo123!

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE HumanitarianPlatform;
GO

DECLARE @DemoHash nvarchar(100) = N'$2a$12$o90uUig.I5ANWhfDqueaD.yTR7tQMOeB1Y7jkkWfhHwo.BeWM3C4q';
DECLARE @CitizenId uniqueidentifier = '11111111-1111-1111-1111-111111111111';
DECLARE @Citizen2Id uniqueidentifier = '55555555-5555-5555-5555-555555555554';
DECLARE @CoordinatorId uniqueidentifier = '55555555-5555-5555-5555-555555555551';
DECLARE @AdminId uniqueidentifier = '55555555-5555-5555-5555-555555555552';
DECLARE @VolunteerId uniqueidentifier = '55555555-5555-5555-5555-555555555553';
DECLARE @CrisisId uniqueidentifier = '22222222-2222-2222-2222-222222222222';
DECLARE @ShelterId uniqueidentifier = '33333333-3333-3333-3333-333333333331';
DECLARE @SmallShelterId uniqueidentifier = '33333333-3333-3333-3333-333333333332';
DECLARE @FoodResourceId uniqueidentifier = '44444444-4444-4444-4444-444444444441';
DECLARE @WaterResourceId uniqueidentifier = '44444444-4444-4444-4444-444444444442';
DECLARE @CampaignId uniqueidentifier = '77777777-7777-7777-7777-777777777771';
DECLARE @DonorId uniqueidentifier = '88888888-8888-8888-8888-888888888881';
DECLARE @DonationId uniqueidentifier = '99999999-9999-9999-9999-999999999991';

UPDATE Users
SET PasswordHash = @DemoHash,
    EmailNotificationsEnabled = 1,
    SmsNotificationsEnabled = 0,
    RequestStatusNotificationsEnabled = 1,
    IsActive = 1
WHERE Email = 'citizen@test.local';

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'citizen2.test@test.local')
    INSERT INTO Users (Id, FullName, Email, PasswordHash, Role, IsActive, CreatedAt, PhoneNumber, EmailNotificationsEnabled, SmsNotificationsEnabled, RequestStatusNotificationsEnabled)
    VALUES (@Citizen2Id, N'Second Citizen', 'citizen2.test@test.local', @DemoHash, N'Citizen', 1, GETUTCDATE(), NULL, 1, 0, 1);

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'coordinator.test@test.local')
    INSERT INTO Users (Id, FullName, Email, PasswordHash, Role, IsActive, CreatedAt, PhoneNumber, EmailNotificationsEnabled, SmsNotificationsEnabled, RequestStatusNotificationsEnabled)
    VALUES (@CoordinatorId, N'Test Coordinator', 'coordinator.test@test.local', @DemoHash, N'Coordinator', 1, GETUTCDATE(), NULL, 1, 0, 1);
ELSE
    UPDATE Users SET Role = N'Coordinator', IsActive = 1, PasswordHash = @DemoHash WHERE Email = 'coordinator.test@test.local';

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin.test@test.local')
    INSERT INTO Users (Id, FullName, Email, PasswordHash, Role, IsActive, CreatedAt, PhoneNumber, EmailNotificationsEnabled, SmsNotificationsEnabled, RequestStatusNotificationsEnabled)
    VALUES (@AdminId, N'Test Administrator', 'admin.test@test.local', @DemoHash, N'Admin', 1, GETUTCDATE(), NULL, 1, 0, 1);

IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'volunteer.test@test.local')
    INSERT INTO Users (Id, FullName, Email, PasswordHash, Role, IsActive, CreatedAt, PhoneNumber, EmailNotificationsEnabled, SmsNotificationsEnabled, RequestStatusNotificationsEnabled)
    VALUES (@VolunteerId, N'Test Volunteer', 'volunteer.test@test.local', @DemoHash, N'Volunteer', 1, GETUTCDATE(), N'+94771234567', 1, 0, 1);

IF NOT EXISTS (SELECT 1 FROM Shelters WHERE Id = @ShelterId)
    INSERT INTO Shelters (Id, Name, Address, Latitude, Longitude, Capacity, CurrentOccupancy, IsOpen, Availability, WheelchairAccessible)
    VALUES (@ShelterId, N'Test Shelter North', N'North school hall', -17.80, 31.05, 50, 0, 1, N'Available', 1);

IF NOT EXISTS (SELECT 1 FROM Shelters WHERE Id = @SmallShelterId)
    INSERT INTO Shelters (Id, Name, Address, Latitude, Longitude, Capacity, CurrentOccupancy, IsOpen, Availability, WheelchairAccessible)
    VALUES (@SmallShelterId, N'Test Shelter South', N'South community centre', -17.95, 31.10, 10, 0, 1, N'Available', 0);

IF NOT EXISTS (SELECT 1 FROM Resources WHERE Id = @FoodResourceId)
    INSERT INTO Resources (Id, Name, Category, Unit, QuantityAvailable, Latitude, Longitude, ReorderLevel, StorageLocation)
    VALUES (@FoodResourceId, N'Test Food Store', N'Food', N'packs', 100, -17.82, 31.02, 10, N'North depot');

IF NOT EXISTS (SELECT 1 FROM Resources WHERE Id = @WaterResourceId)
    INSERT INTO Resources (Id, Name, Category, Unit, QuantityAvailable, Latitude, Longitude, ReorderLevel, StorageLocation)
    VALUES (@WaterResourceId, N'Test Water Depot', N'Water', N'bottles', 20, -17.90, 31.08, 5, N'South depot');

IF NOT EXISTS (SELECT 1 FROM Volunteers WHERE UserId = @VolunteerId)
BEGIN
    INSERT INTO Volunteers (Id, UserId, OrganisationId, Phone, Address, EmergencyContactName, EmergencyContactPhone, Notes, Status, CreatedAt)
    VALUES ('AAAAAAAA-AAAA-AAAA-AAAA-AAAAAAAAAAA1', @VolunteerId, NULL, N'+94771234567', N'12 Main Street', N'Emergency Contact', N'+94770000000', N'Demo volunteer', N'Active', GETUTCDATE());

    INSERT INTO VolunteerSkills (Id, VolunteerId, Name, Proficiency)
    VALUES ('BBBBBBBB-BBBB-BBBB-BBBB-BBBBBBBBBB01', 'AAAAAAAA-AAAA-AAAA-AAAA-AAAAAAAAAAA1', N'First Aid', N'Intermediate');

    INSERT INTO VolunteerAvailabilities (Id, VolunteerId, AvailableFrom, AvailableTo, OperationalArea, Notes)
    VALUES ('CCCCCCCC-CCCC-CCCC-CCCC-CCCCCCCCCCC1', 'AAAAAAAA-AAAA-AAAA-AAAA-AAAAAAAAAAA1', DATEADD(day, 1, GETUTCDATE()), DATEADD(day, 7, GETUTCDATE()), N'Southern Province', N'Available for flood response');
END;

IF NOT EXISTS (SELECT 1 FROM AssistanceRequests WHERE Id = '66666666-6666-6666-6666-666666666661')
    INSERT INTO AssistanceRequests (Id, Title, Description, AidNeeded, PeopleAffected, Urgency, Status, Latitude, Longitude, CreatedAt, RequestedByUserId, CrisisEventId)
    VALUES ('66666666-6666-6666-6666-666666666661', N'Flood family needs food', N'Family of five displaced by flooding.', N'Food', 5, N'High', N'Submitted', -17.81, 31.03, DATEADD(hour, -2, GETUTCDATE()), @CitizenId, @CrisisId);

IF NOT EXISTS (SELECT 1 FROM AssistanceRequests WHERE Id = '66666666-6666-6666-6666-666666666662')
    INSERT INTO AssistanceRequests (Id, Title, Description, AidNeeded, PeopleAffected, Urgency, Status, Latitude, Longitude, CreatedAt, RequestedByUserId, CrisisEventId)
    VALUES ('66666666-6666-6666-6666-666666666662', N'Drinking water for shelter', N'Water stock is running low after the flood.', N'Water', 25, N'Critical', N'UnderReview', -17.92, 31.09, DATEADD(hour, -1, GETUTCDATE()), @Citizen2Id, @CrisisId);

IF NOT EXISTS (SELECT 1 FROM AssistanceRequests WHERE Id = '66666666-6666-6666-6666-666666666663')
    INSERT INTO AssistanceRequests (Id, Title, Description, AidNeeded, PeopleAffected, Urgency, Status, Latitude, Longitude, CreatedAt, RequestedByUserId, CrisisEventId)
    VALUES ('66666666-6666-6666-6666-666666666663', N'Food parcels for approved request', N'Approved request used for allocation demonstrations.', N'Food', 4, N'Medium', N'Approved', -17.84, 31.04, GETUTCDATE(), @CitizenId, @CrisisId);

IF NOT EXISTS (SELECT 1 FROM Donors WHERE Id = @DonorId)
    INSERT INTO Donors (Id, UserId, Name, Email, Phone, Address, CreatedAt)
    VALUES (@DonorId, @CitizenId, N'Demo Donor', 'citizen@test.local', N'+94771234567', N'12 Main Street', GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM DonationCampaigns WHERE Id = @CampaignId)
    INSERT INTO DonationCampaigns (Id, Name, Description, CrisisEventId, MonetaryTarget, Currency, Status, StartsAt, EndsAt, CreatedByUserId, CreatedAt)
    VALUES (@CampaignId, N'Southern Flood Relief', N'Demo campaign for flood response.', @CrisisId, 10000, N'LKR', N'Active', DATEADD(day, -7, GETUTCDATE()), DATEADD(day, 30, GETUTCDATE()), @CoordinatorId, GETUTCDATE());

IF NOT EXISTS (SELECT 1 FROM Donations WHERE Id = @DonationId)
    INSERT INTO Donations (Id, DonorId, CampaignId, CrisisEventId, Type, Status, Amount, Currency, MaterialName, Unit, Quantity, Condition, PaymentReference, Notes, RecordedByUserId, CreatedAt, ReceivedAt)
    VALUES (@DonationId, @DonorId, @CampaignId, @CrisisId, N'Monetary', N'Received', 500, N'LKR', NULL, NULL, NULL, NULL, N'DEMO-001', N'Demo received donation', @CoordinatorId, DATEADD(day, -2, GETUTCDATE()), DATEADD(day, -1, GETUTCDATE()));

IF NOT EXISTS (SELECT 1 FROM DonationAllocations WHERE Id = 'DDDDDDDD-DDDD-DDDD-DDDD-DDDDDDDDDD01')
    INSERT INTO DonationAllocations (Id, DonationId, CrisisEventId, ShelterId, Amount, Quantity, Notes, AllocatedByUserId, AllocatedAt)
    VALUES ('DDDDDDDD-DDDD-DDDD-DDDD-DDDDDDDDDD01', @DonationId, NULL, @ShelterId, 250, NULL, N'Allocated to demo shelter', @CoordinatorId, GETUTCDATE());

PRINT 'Demo accounts: citizen@test.local, citizen2.test@test.local, coordinator.test@test.local, admin.test@test.local, volunteer.test@test.local';
PRINT 'Demo password: Demo123!';
GO
