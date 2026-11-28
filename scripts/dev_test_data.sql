-- Dev-only setup for HumanitarianPlatform (localhost\SQLEXPRESS).
-- Run once in SSMS or VS Code. This is NOT a migration: it changes no schema
-- and should not be committed with the backend code.

USE HumanitarianPlatform;
GO

-- 1. Make the test coordinator a Coordinator
UPDATE Users SET Role = 'Coordinator' WHERE Email = 'coordinator.test@test.local';
SELECT Email, Role FROM Users WHERE Email = 'coordinator.test@test.local';

-- 2. Test shelters (capacity used by the allocation tests)
IF NOT EXISTS (SELECT 1 FROM Shelters WHERE Id = '33333333-3333-3333-3333-333333333331')
    INSERT INTO Shelters (Id, Name, Address, Latitude, Longitude, Capacity, CurrentOccupancy, IsOpen)
    VALUES ('33333333-3333-3333-3333-333333333331', 'Test Shelter North', 'North school hall', -17.80, 31.05, 50, 0, 1);

IF NOT EXISTS (SELECT 1 FROM Shelters WHERE Id = '33333333-3333-3333-3333-333333333332')
    INSERT INTO Shelters (Id, Name, Address, Latitude, Longitude, Capacity, CurrentOccupancy, IsOpen)
    VALUES ('33333333-3333-3333-3333-333333333332', 'Test Shelter South', 'South community centre', -17.95, 31.10, 10, 0, 1);

-- 3. Test resources (stock used by the resource allocation tests)
IF NOT EXISTS (SELECT 1 FROM Resources WHERE Id = '44444444-4444-4444-4444-444444444441')
    INSERT INTO Resources (Id, Name, Category, Unit, QuantityAvailable, Latitude, Longitude)
    VALUES ('44444444-4444-4444-4444-444444444441', 'Test Food Store', 'Food', 'packs', 100, -17.82, 31.02);

IF NOT EXISTS (SELECT 1 FROM Resources WHERE Id = '44444444-4444-4444-4444-444444444442')
    INSERT INTO Resources (Id, Name, Category, Unit, QuantityAvailable, Latitude, Longitude)
    VALUES ('44444444-4444-4444-4444-444444444442', 'Test Water Depot', 'Water', 'bottles', 20, -17.90, 31.08);

-- 4. Confirm what is in place
SELECT Name, Capacity, CurrentOccupancy, IsOpen FROM Shelters;
SELECT Name, Category, QuantityAvailable FROM Resources;
GO
