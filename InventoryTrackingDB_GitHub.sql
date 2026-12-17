-- Inventory Tracking System - SQL Server setup
-- Run in SQL Server Management Studio on a SQL Server instance where
-- InventoryTrackingDB does not already exist.
-- Creates the four application tables and sample inventory data.
-- DEMO LOGIN ONLY: username admin, password InventoryDemo2026!
-- Change or remove the demo account for any non-demo deployment.
-- The application connection string must use your own SQL Server instance name.

USE [master];
GO
CREATE DATABASE [InventoryTrackingDB];
GO
USE [InventoryTrackingDB];
GO

CREATE TABLE [dbo].[Users] (
    [UserID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Username] VARCHAR(50) NOT NULL UNIQUE,
    [PasswordHash] VARCHAR(255) NOT NULL
);
GO

CREATE TABLE [dbo].[Products] (
    [ProductID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] VARCHAR(100) NOT NULL,
    [Description] VARCHAR(255) NULL,
    [Category] VARCHAR(50) NULL,
    [UnitPrice] DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE [dbo].[Locations] (
    [LocationID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] VARCHAR(100) NOT NULL,
    [Address] VARCHAR(255) NULL,
    [Type] VARCHAR(50) NULL
);
GO

CREATE TABLE [dbo].[StockOnHand] (
    [ProductID] INT NOT NULL,
    [LocationID] INT NOT NULL,
    [Quantity] INT NOT NULL CONSTRAINT [DF_StockOnHand_Quantity] DEFAULT (0),
    CONSTRAINT [PK_StockOnHand] PRIMARY KEY ([ProductID], [LocationID]),
    CONSTRAINT [FK_StockOnHand_Products] FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products]([ProductID]),
    CONSTRAINT [FK_StockOnHand_Locations] FOREIGN KEY ([LocationID]) REFERENCES [dbo].[Locations]([LocationID])
);
GO

-- Sample records from the exported database
SET IDENTITY_INSERT [dbo].[Locations] ON;
INSERT INTO [dbo].[Locations] ([LocationID], [Name], [Address], [Type])
VALUES (1, 'Downtown Store', '123 Main Sreet', 'Storefront');
SET IDENTITY_INSERT [dbo].[Locations] OFF;
GO

SET IDENTITY_INSERT [dbo].[Products] ON;
INSERT INTO [dbo].[Products] ([ProductID], [Name], [Description], [Category], [UnitPrice])
VALUES (1, 'Xbox controller', 'Wireless controller', 'Accessories', 49.99);
SET IDENTITY_INSERT [dbo].[Products] OFF;
GO

INSERT INTO [dbo].[StockOnHand] ([ProductID], [LocationID], [Quantity])
VALUES (1, 1, 25);
GO

-- A separate demonstration password hash, not the user's original account hash.
SET IDENTITY_INSERT [dbo].[Users] ON;
INSERT INTO [dbo].[Users] ([UserID], [Username], [PasswordHash])
VALUES (1, 'admin', 'UIIE1ghwC19L7veKHBSbwg==:Uvjw8efJcsNpN90iXQAl2p63T0cfRAss4jmfpgfWQgk=');
SET IDENTITY_INSERT [dbo].[Users] OFF;
GO
