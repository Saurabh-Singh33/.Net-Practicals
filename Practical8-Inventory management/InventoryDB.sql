-- =============================================
-- Database: InventoryDB
-- Module: Inventory Management
-- Practical 8: ADO.NET & CRUD Operations
-- =============================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'InventoryDB')
BEGIN
    CREATE DATABASE InventoryDB;
END
GO

USE InventoryDB;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE Products
    (
        ProductId INT PRIMARY KEY IDENTITY(1,1),
        ProductName VARCHAR(100) NOT NULL,
        Quantity INT NOT NULL,
        Price DECIMAL(10,2) NOT NULL
    );

    INSERT INTO Products (ProductName, Quantity, Price)
    VALUES
    ('Keyboard', 20, 500.00),
    ('Mouse', 30, 250.00),
    ('Monitor', 10, 7500.00);
END
GO

SELECT * FROM Products;
GO
