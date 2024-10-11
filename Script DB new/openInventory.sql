BEGIN TRAN;

-- 1. Insert positive stock into InventoryTransactions
INSERT INTO InventoryTransactions
(
    ProductID, Qty, TranType, StockType, UnitPrice,
    SourceTable, SourceID, TranDate, Notes
)
SELECT 
    P_Id,
    P_StockOnHand,
    'IN',
    'OpeningBalance',
    P_Price,
    'Frist Producat',
    1,
    GETDATE(),
    'Auto insert for positive stock'
FROM Products
WHERE P_StockOnHand > 0;

-- 2. Fix negative stock
UPDATE Products
SET P_StockOnHand = 0
WHERE P_StockOnHand < 0;

COMMIT;