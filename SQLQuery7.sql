DECLARE @Year INT = 2024;     -- ← ضع السنة هنا
DECLARE @WorkerID INT = NULL; -- ← ضع Id للعامل أو اتركه NULL لعرض الجميع

SELECT 
    
    TW.Id_Worker,
	W.W_name,
    YEAR(TW.T_DateExecuate) AS [Year],
    MONTH(TW.T_DateExecuate) AS [Month],
    DATENAME(MONTH, TW.T_DateExecuate) AS [MonthName],
    SUM(TW.Qty) AS TotalServicesCount,
    SUM(TW.T_ValueService) AS TotalServicesValue
FROM tblTasksWorker TW
INNER JOIN tblWorker W 
    ON TW.Id_Worker = W.W_id
WHERE 
    YEAR(TW.T_DateExecuate) = @Year
    AND (@WorkerID IS NULL OR TW.Id_Worker = @WorkerID)
GROUP BY 
    W.W_name,
    TW.Id_Worker,
    YEAR(TW.T_DateExecuate),
    MONTH(TW.T_DateExecuate),
    DATENAME(MONTH, TW.T_DateExecuate)
ORDER BY 
    W.W_name,
    YEAR(TW.T_DateExecuate),
    MONTH(TW.T_DateExecuate);
