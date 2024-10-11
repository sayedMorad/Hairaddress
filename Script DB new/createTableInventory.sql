
/* inventory_schema.sql
   Generated: Comprehensive SQL script for InventoryTransactions design.
   Contains: CREATE TABLEs, VIEW, Stored Procedures, Indexes, optional trigger (commented).
   Target: Microsoft SQL Server (T-SQL)
*/

-- =====================
-- TABLES
-- =====================





IF OBJECT_ID('dbo.InventoryTransactions','U') IS NOT NULL DROP TABLE dbo.InventoryTransactions;
CREATE TABLE dbo.InventoryTransactions (
    InvID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL,
    Qty DECIMAL(18,2) NOT NULL,   -- positive values: IN or OUT; TranType decides direction in view
    TranType NVARCHAR(20) NOT NULL,   -- 'IN','OUT','OPERATING_OUT','RETURN_IN','RETURN_OUT','ADJUST'
    StockType NVARCHAR(20) NOT NULL,  -- 'Distribution','Operating','Both'
    UnitPrice DECIMAL(18,4) NULL,
    SourceTable NVARCHAR(50) NULL,    -- 'Purchases','Sales','OperatingIssue',...
    SourceID INT NULL,                -- reference id in SourceTable
    TranDate DATETIME NOT NULL DEFAULT GETDATE(),
    Notes NVARCHAR(400) NULL,
    CONSTRAINT FK_IT_Product FOREIGN KEY (ProductID) REFERENCES dbo.Products(P_Id)
);
GO

IF OBJECT_ID('dbo.OperatingMaterialIssue','U') IS NOT NULL DROP TABLE dbo.OperatingMaterialIssue;
CREATE TABLE dbo.OperatingMaterialIssue (
    IssueID INT IDENTITY(1,1) PRIMARY KEY,
    InvID INT NULL,           -- will be linked to InventoryTransactions.InvID
    EmployeeID INT NOT NULL,
    IssueDate DATETIME DEFAULT GETDATE(),
    Notes NVARCHAR(400) NULL,
    CONSTRAINT FK_Issue_Emp FOREIGN KEY (EmployeeID) REFERENCES dbo.tblWorker(W_ID)
);
GO

-- =====================
-- VIEW: product stock (distribution, operating, total)
-- =====================
IF OBJECT_ID('dbo.v_ProductStock','V') IS NOT NULL DROP VIEW dbo.v_ProductStock;
GO
CREATE VIEW dbo.v_ProductStock
AS
SELECT
    p.P_Id,
    p.P_NameProduct,
    COALESCE(SUM(CASE WHEN it.TranType = 'IN' AND it.StockType IN ('Distribution','Both') THEN it.Qty END),0)
      - COALESCE(SUM(CASE WHEN it.TranType IN ('OUT','RETURN_OUT') AND it.StockType IN ('Distribution','Both') THEN it.Qty END),0) AS Stock_Distribution,
    COALESCE(SUM(CASE WHEN it.TranType = 'IN' AND it.StockType IN ('Operating','Both') THEN it.Qty END),0)
      - COALESCE(SUM(CASE WHEN it.TranType IN ('OPERATING_OUT','RETURN_OUT') AND it.StockType IN ('Operating','Both') THEN it.Qty END),0) AS Stock_Operating,
    COALESCE(SUM(CASE WHEN it.TranType = 'IN' THEN it.Qty END),0)
      - COALESCE(SUM(CASE WHEN it.TranType IN ('OUT','OPERATING_OUT','RETURN_OUT') THEN it.Qty END),0) AS Stock_Total
FROM dbo.Products p
LEFT JOIN dbo.InventoryTransactions it ON it.ProductID = p.P_Id
GROUP BY p.P_Id, p.P_NameProduct;
GO

-- =====================
-- INDEXES
-- =====================
CREATE INDEX IX_IT_Product_TranDate ON dbo.InventoryTransactions(ProductID, TranDate);
CREATE INDEX IX_IT_Source ON dbo.InventoryTransactions(SourceTable, SourceID);
CREATE NONCLUSTERED INDEX IX_TasksWorker_Year_Worker
ON tblTasksWorker (T_DateExecuate, Id_Worker)

GO