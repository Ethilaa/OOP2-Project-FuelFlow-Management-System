-- ============================================================================
-- Fuel Management System - Database Schema Only (DDL)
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
-- 6. FUEL ORDERS & SALES TABLE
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
-- 7. TANK REFILLS TABLE (Supplier Restocking History)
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
