-- ============================================================================
-- Fuel Management System Database Schema & Seed Data
-- Target: Microsoft SQL Server (SSMS)
-- Database: FuelManagementDB
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'FuelManagementDB')
BEGIN
    CREATE DATABASE FuelManagementDB;
END
GO

USE FuelManagementDB;
GO

ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE = OFF;
GO

-- ============================================================================
-- 1. USERS TABLE (Roles: SuperAdmin, Admin, Customer)
-- ============================================================================
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId          INT IDENTITY(1,1) PRIMARY KEY,
        FullName        NVARCHAR(120) NOT NULL,
        Username        NVARCHAR(60)  NOT NULL UNIQUE,
        Email           NVARCHAR(120) NOT NULL,
        Phone           NVARCHAR(30)  NOT NULL,
        [Password]      NVARCHAR(120) NOT NULL,
        Role            NVARCHAR(20)  NOT NULL CHECK (Role IN ('SuperAdmin', 'Admin', 'Customer')),
        IsActive        BIT           NOT NULL DEFAULT 1,
        CreatedAt       DATETIME2     NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- 2. STATIONS TABLE (Owned/Managed by Admin users)
-- ============================================================================
IF OBJECT_ID('dbo.Stations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Stations (
        StationId       INT IDENTITY(1,1) PRIMARY KEY,
        StationName     NVARCHAR(150) NOT NULL,
        StationCode     NVARCHAR(30)  NOT NULL UNIQUE,
        Address         NVARCHAR(250) NOT NULL,
        City            NVARCHAR(80)  NOT NULL,
        Phone           NVARCHAR(30)  NOT NULL,
        OwnerAdminId    INT           NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        PumpCount       INT           NOT NULL DEFAULT 4,
        PumpStatus      NVARCHAR(20)  NOT NULL DEFAULT 'Active' CHECK (PumpStatus IN ('Active', 'Maintenance', 'Offline')),
        CreatedAt       DATETIME2     NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- 3. FUEL TYPES TABLE (Global Fuel Catalog managed by SuperAdmin)
-- ============================================================================
IF OBJECT_ID('dbo.FuelTypes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FuelTypes (
        FuelTypeId      INT IDENTITY(1,1) PRIMARY KEY,
        FuelName        NVARCHAR(80)  NOT NULL UNIQUE,
        FuelCode        NVARCHAR(20)  NOT NULL UNIQUE,
        Unit            NVARCHAR(20)  NOT NULL DEFAULT 'Liter' CHECK (Unit IN ('Liter', 'Kg')),
        BasePrice       DECIMAL(18,2) NOT NULL CHECK (BasePrice > 0),
        Description     NVARCHAR(250) NULL,
        IsActive        BIT           NOT NULL DEFAULT 1
    );
END
GO

-- ============================================================================
-- 4. STATION FUEL INVENTORY TABLE (Per-Station Tank Stock & Local Price)
-- ============================================================================
IF OBJECT_ID('dbo.StationFuelInventory', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StationFuelInventory (
        InventoryId     INT IDENTITY(1,1) PRIMARY KEY,
        StationId       INT           NOT NULL FOREIGN KEY REFERENCES dbo.Stations(StationId),
        FuelTypeId      INT           NOT NULL FOREIGN KEY REFERENCES dbo.FuelTypes(FuelTypeId),
        TankCapacity    DECIMAL(18,2) NOT NULL CHECK (TankCapacity > 0),
        CurrentStock    DECIMAL(18,2) NOT NULL CHECK (CurrentStock >= 0),
        MinAlertLevel   DECIMAL(18,2) NOT NULL DEFAULT 500.00,
        SellingPrice    DECIMAL(18,2) NOT NULL CHECK (SellingPrice > 0),
        LastUpdated     DATETIME2     NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Station_Fuel UNIQUE (StationId, FuelTypeId)
    );
END
GO

-- ============================================================================
-- 5. VEHICLES TABLE (Customer Vehicles)
-- ============================================================================
IF OBJECT_ID('dbo.Vehicles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehicles (
        VehicleId           INT IDENTITY(1,1) PRIMARY KEY,
        CustomerId          INT          NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        PlateNumber         NVARCHAR(40) NOT NULL,
        VehicleType         NVARCHAR(40) NOT NULL, -- Car, Motorcycle, Truck, Bus, SUV
        BrandModel          NVARCHAR(80) NOT NULL,
        PreferredFuelTypeId INT          NULL FOREIGN KEY REFERENCES dbo.FuelTypes(FuelTypeId)
    );
END
GO

-- ============================================================================
-- 7. FUEL ORDERS & SALES TABLE
-- ============================================================================
IF OBJECT_ID('dbo.FuelOrders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FuelOrders (
        OrderId             INT IDENTITY(1,1) PRIMARY KEY,
        OrderNumber         NVARCHAR(40)  NOT NULL UNIQUE,
        CustomerId          INT           NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        StationId           INT           NOT NULL FOREIGN KEY REFERENCES dbo.Stations(StationId),
        FuelTypeId          INT           NOT NULL FOREIGN KEY REFERENCES dbo.FuelTypes(FuelTypeId),
        VehicleId           INT           NULL FOREIGN KEY REFERENCES dbo.Vehicles(VehicleId),
        VehicleModel        NVARCHAR(80)  NULL,
        PlateNumber         NVARCHAR(40)  NULL,
        Quantity            DECIMAL(18,2) NOT NULL CHECK (Quantity > 0),
        UnitPrice           DECIMAL(18,2) NOT NULL CHECK (UnitPrice > 0),
        TotalAmount         DECIMAL(18,2) NOT NULL CHECK (TotalAmount > 0),
        PaymentMethod       NVARCHAR(30)  NOT NULL CHECK (PaymentMethod IN ('Cash', 'Card', 'bKash', 'Nagad')),
        PaymentStatus       NVARCHAR(20)  NOT NULL DEFAULT 'Unpaid' CHECK (PaymentStatus IN ('Paid', 'Unpaid')),
        OrderStatus         NVARCHAR(20)  NOT NULL DEFAULT 'Pending' CHECK (OrderStatus IN ('Pending', 'Approved', 'Completed', 'Cancelled')),
        Notes               NVARCHAR(250) NULL,
        CreatedAt           DATETIME2     NOT NULL DEFAULT GETDATE(),
        CompletedAt         DATETIME2     NULL,
        ProcessedByAdminId  INT           NULL FOREIGN KEY REFERENCES dbo.Users(UserId)
    );
END
GO

-- ============================================================================
-- 8. TANK REFILLS TABLE (Supplier Restocking History)
-- ============================================================================
IF OBJECT_ID('dbo.TankRefills', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TankRefills (
        RefillId            INT IDENTITY(1,1) PRIMARY KEY,
        StationId           INT           NOT NULL FOREIGN KEY REFERENCES dbo.Stations(StationId),
        FuelTypeId          INT           NOT NULL FOREIGN KEY REFERENCES dbo.FuelTypes(FuelTypeId),
        SupplierName        NVARCHAR(120) NOT NULL,
        QuantityAdded       DECIMAL(18,2) NOT NULL CHECK (QuantityAdded > 0),
        CostPerUnit         DECIMAL(18,2) NOT NULL CHECK (CostPerUnit >= 0),
        TotalCost           DECIMAL(18,2) NOT NULL CHECK (TotalCost >= 0),
        RefillDate          DATETIME2     NOT NULL DEFAULT GETDATE(),
        RecordedByAdminId   INT           NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId)
    );
END
GO

-- ============================================================================
-- 8. ORDER REVIEWS TABLE (Customer Ratings & Feedback)
-- ============================================================================
IF OBJECT_ID('dbo.OrderReviews', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderReviews (
        ReviewId    INT IDENTITY(1,1) PRIMARY KEY,
        OrderId     INT           NOT NULL UNIQUE FOREIGN KEY REFERENCES dbo.FuelOrders(OrderId),
        CustomerId  INT           NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        StationId   INT           NOT NULL FOREIGN KEY REFERENCES dbo.Stations(StationId),
        Rating      INT           NOT NULL CHECK (Rating BETWEEN 1 AND 5),
        Comment     NVARCHAR(500) NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- SEED DATA (Only inserted if Users table is empty)
-- Passwords (SHA-256 Uppercase Hex):
--   superadmin -> Super@123
--   admin1     -> Admin@123
--   admin2     -> Admin@123
--   customer1  -> Customer@123
--   customer2  -> Customer@123
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    -- Users
    INSERT INTO dbo.Users (FullName, Username, Email, Phone, [Password], Role, IsActive)
    VALUES
    (N'System Admin', 'superadmin', 'superadmin@fuelflow.com', '01700000001', 'Super@123', 'SuperAdmin', 1),
    (N'Abdullah Miaji Tanvir', 'admin1', 'tanvir@fuelflow.com', '01711116666', 'Admin@123', 'Admin', 1),
    (N'Torsa Tabassum Ethila', 'admin2', 'ethila@fuelflow.com', '01811117777', 'Admin@123', 'Admin', 1),
    (N'Shahariyer Hosen', 'admin3', 'shahariyer@fuelflow.com', '01911118888', 'Admin@123', 'Admin', 1),
    (N'Tanvir Ahmed', 'customer1', 'tanvir@mail.com', '01911223344', 'Customer@123', 'Customer', 1),
    (N'Nusrat Jahan', 'customer2', 'nusrat@mail.com', '01611998877', 'Customer@123', 'Customer', 1);

    -- Stations
    DECLARE @Admin1Id INT = (SELECT UserId FROM dbo.Users WHERE Username = 'admin1');
    DECLARE @Admin2Id INT = (SELECT UserId FROM dbo.Users WHERE Username = 'admin2');
    DECLARE @Admin3Id INT = (SELECT UserId FROM dbo.Users WHERE Username = 'admin3');

    INSERT INTO dbo.Stations (StationName, StationCode, Address, City, Phone, OwnerAdminId)
    VALUES
    (N'Padma Highway Fuel Station', 'STN-DHK-01', N'Keraniganj, Dhaka', N'Dhaka', '02-9988771', @Admin1Id),
    (N'Jamuna City Energy Hub', 'STN-CTG-02', N'Nasirabad, Chattogram', N'Chattogram', '031-665544', @Admin2Id),
    (N'Meghna Green Fuel Point', 'STN-SYL-03', N'Ambarkhana, Sylhet', N'Sylhet', '0821-712233', @Admin3Id);

    -- Fuel Types
    INSERT INTO dbo.FuelTypes (FuelName, FuelCode, Unit, BasePrice, Description, IsActive)
    VALUES
    (N'Octane',    'OCT-95', 'Liter', 135.00, N'High-performance unleaded octane', 1),
    (N'Petrol',    'PET-92', 'Liter', 130.00, N'Standard unleaded motor gasoline', 1),
    (N'Diesel',    'DSL-01', 'Liter', 109.00, N'Ultra-low sulfur automotive diesel', 1),
    (N'CNG',       'CNG-01', 'Kg',     43.00, N'Compressed Natural Gas for eco vehicles', 1);

    DECLARE @Stn1 INT = (SELECT StationId FROM dbo.Stations WHERE StationCode = 'STN-DHK-01');
    DECLARE @Stn2 INT = (SELECT StationId FROM dbo.Stations WHERE StationCode = 'STN-CTG-02');
    DECLARE @Oct  INT = (SELECT FuelTypeId FROM dbo.FuelTypes WHERE FuelCode = 'OCT-95');
    DECLARE @Pet  INT = (SELECT FuelTypeId FROM dbo.FuelTypes WHERE FuelCode = 'PET-92');
    DECLARE @Dsl  INT = (SELECT FuelTypeId FROM dbo.FuelTypes WHERE FuelCode = 'DSL-01');
    DECLARE @Cng  INT = (SELECT FuelTypeId FROM dbo.FuelTypes WHERE FuelCode = 'CNG-01');

    -- Station Inventories
    INSERT INTO dbo.StationFuelInventory (StationId, FuelTypeId, TankCapacity, CurrentStock, MinAlertLevel, SellingPrice)
    VALUES
    (@Stn1, @Oct, 20000, 14500, 2000, 135.00),
    (@Stn1, @Pet, 25000, 18200, 2500, 130.00),
    (@Stn1, @Dsl, 30000,  1800, 3000, 109.00), -- Low stock example
    (@Stn1, @Cng, 10000,  7600, 1000,  43.00),
    (@Stn2, @Oct, 20000, 11000, 2000, 137.00),
    (@Stn2, @Pet, 20000, 15000, 2000, 132.00),
    (@Stn2, @Dsl, 25000, 19500, 2500, 111.00);

    -- Vehicles
    DECLARE @Cust1 INT = (SELECT UserId FROM dbo.Users WHERE Username = 'customer1');
    DECLARE @Cust2 INT = (SELECT UserId FROM dbo.Users WHERE Username = 'customer2');

    INSERT INTO dbo.Vehicles (CustomerId, PlateNumber, VehicleType, BrandModel, PreferredFuelTypeId)
    VALUES
    (@Cust1, 'DHAKA-METRO-GA-21-4589', 'Car', 'Toyota Corolla Axio', @Oct),
    (@Cust1, 'DHAKA-METRO-LA-15-9921', 'Motorcycle', 'Yamaha FZ-S V3', @Pet),
    (@Cust1, 'DHAKA-METRO-GA-27-1482', 'Car', 'Toyota Premio', @Oct),
    (@Cust1, 'DHAKA-METRO-GHA-13-6094', 'Car', 'Honda Civic', @Oct),
    (@Cust1, 'DHAKA-METRO-CHA-19-8321', 'SUV', 'Hyundai Tucson', @Oct),
    (@Cust1, 'DHAKA-METRO-LA-22-4715', 'Motorcycle', 'Suzuki Gixxer SF', @Pet),
    (@Cust1, 'DHAKA-METRO-CHA-16-5528', 'Van', 'Toyota HiAce', @Dsl),
    (@Cust1, 'DHAKA-METRO-TA-11-7740', 'Truck', 'Tata LPT 1615', @Dsl),
    (@Cust1, 'DHAKA-METRO-CHA-20-6193', 'Car', 'Toyota Noah (CNG)', @Cng),
    (@Cust1, 'DHAKA-METRO-THA-12-8804', 'Auto', 'Bajaj RE CNG', @Cng),
    (@Cust2, 'CHATTO-METRO-KHA-11-3302', 'SUV', 'Honda CR-V', @Oct),
    (@Cust2, 'CHATTO-METRO-GHA-14-9053', 'SUV', 'Mitsubishi Pajero', @Dsl),
    (@Cust2, 'CHATTO-METRO-LA-18-3347', 'Motorcycle', 'Bajaj Pulsar N160', @Pet),
    (@Cust2, 'SYLHET-METRO-GA-15-2469', 'Car', 'Toyota Fielder (CNG)', @Cng);

    -- Sample Orders
    DECLARE @Veh1 INT = (SELECT TOP 1 VehicleId FROM dbo.Vehicles WHERE CustomerId = @Cust1);

    INSERT INTO dbo.FuelOrders (OrderNumber, CustomerId, StationId, FuelTypeId, VehicleId, Quantity, UnitPrice, TotalAmount, PaymentMethod, PaymentStatus, OrderStatus, Notes, CreatedAt, CompletedAt, ProcessedByAdminId)
    VALUES
    ('ORD-20261201-0001', @Cust1, @Stn1, @Oct, @Veh1, 30.00, 135.00, 4050.00, 'bKash', 'Paid', 'Completed', N'Full tank refuel', DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -2, GETDATE()), @Admin1Id),
    ('ORD-20261201-0002', @Cust2, @Stn2, @Oct, NULL, 25.00, 136.00, 3400.00, 'Card', 'Paid', 'Pending', N'Arriving in 15 mins', GETDATE(), NULL, NULL),
    ('ORD-20261201-0003', @Cust1, @Stn1, @Pet, @Veh1, 15.00, 130.00, 1950.00, 'Cash', 'Unpaid', 'Pending', N'Pre-booked order', GETDATE(), NULL, NULL);

    -- Sample Review
    INSERT INTO dbo.OrderReviews (OrderId, CustomerId, StationId, Rating, Comment)
    SELECT TOP 1 OrderId, CustomerId, StationId, 5, N'Fast service and accurate fuel quantity!'
    FROM dbo.FuelOrders
    WHERE OrderStatus = 'Completed' AND CustomerId IS NOT NULL;
END
GO
