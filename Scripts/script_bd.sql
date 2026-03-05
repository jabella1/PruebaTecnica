-- TODO: CREAAR BD PRIMERO ANTES DE CORRER EL SCRIPT, EN MI CASO LA LLAME (esta asociada en el .env que subire al repositorio aprovechando que no tiene datos sensibles): 
--PruebaTW SQL Server - esquema para Productos y Pedidos

IF OBJECT_ID('dbo.OrderItems', 'U') IS NOT NULL DROP TABLE dbo.OrderItems;
IF OBJECT_ID('dbo.Orders', 'U')     IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID('dbo.Products', 'U')   IS NOT NULL DROP TABLE dbo.Products;
GO

CREATE TABLE dbo.Products (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    [Name]    NVARCHAR(120) NOT NULL,
    Price     DECIMAL(18,2) NOT NULL,
    Stock     INT NOT NULL,
    CreatedAt DATETIME2(7) NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT CK_Products_Price_Positive CHECK (Price > 0),
    CONSTRAINT CK_Products_Stock_NonNegative CHECK (Stock >= 0)
);
GO

CREATE TABLE dbo.Orders (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerName NVARCHAR(120) NOT NULL,
    CreatedAt    DATETIME2(7) NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT (SYSUTCDATETIME())
);
GO

CREATE TABLE dbo.OrderItems (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId   INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity  INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products
        FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id) ON DELETE NO ACTION,
    CONSTRAINT CK_OrderItems_Quantity_Positive CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_UnitPrice_Positive CHECK (UnitPrice > 0)
);
GO

-- indices
CREATE INDEX IX_Products_Name ON dbo.Products([Name]);
CREATE INDEX IX_OrderItems_OrderId ON dbo.OrderItems(OrderId);
CREATE INDEX IX_OrderItems_ProductId ON dbo.OrderItems(ProductId);
GO

-- Datos semilla
INSERT INTO dbo.Products ([Name], Price, Stock) VALUES
(N'Laptop Pro 14', 5200.00, 10),
(N'Mouse Wireless', 95.50, 100),
(N'Keyboard Mechanical', 240.00, 50),
(N'Monitor 27"', 1100.00, 25),
(N'USB-C Hub', 180.00, 60);
GO

-- Pedido de ejemplo
INSERT INTO dbo.Orders (CustomerName) VALUES (N'Acme S.A.');
DECLARE @OrderId INT = SCOPE_IDENTITY();

INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
SELECT @OrderId, p.Id, v.Quantity, p.Price
FROM (VALUES (1, 2), (3, 1)) v(ProductId, Quantity)
JOIN dbo.Products p ON p.Id = v.ProductId;
GO