/* DROP TRIGGER [OM_UpdateStockPro];
Drop Trigger [Update_OM_WhenWithdraw];
Drop Trigger [AddoutgoingtblStockInHand];
Drop TRigger [InsertCustmerStockOut];
Drop Trigger [UpdateProStockOut];
drop Trigger [AddOperaingMateral];
drop trigger [OM_UpdateStockPro];
drop trigger [tblOperatingMaterials_Withdraw]
DROP TABLE tblStockProduct;
DROP TABLE tblOperatingMaterials;
DROP TABLE tblOperatingMaterials_Withdraw; 
Drop trigger [UpdateProStockOut];
drop trigger [InsertCustmerStockOut];
drop table Stockin ;
drop table stockout ;

SELECT name, parent_id 
FROM sys.triggers; */

-- =====================
-- OPTIONAL TRIGGER: update cached stock in Products (commented by default)
-- =====================
CREATE TRIGGER trg_IT_AfterInsert ON dbo.InventoryTransactions
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE p
    SET p.P_StockOnHand = v.Stock_Total
    FROM dbo.Products p
    JOIN (
        SELECT ProductID, SUM(CASE WHEN TranType='IN' THEN Qty ELSE -Qty END) AS Stock_Total
        FROM dbo.InventoryTransactions
        GROUP BY ProductID
    ) v ON v.ProductID = p.P_Id
    WHERE p.P_Id IN (SELECT DISTINCT ProductID FROM inserted);
END;
GO

