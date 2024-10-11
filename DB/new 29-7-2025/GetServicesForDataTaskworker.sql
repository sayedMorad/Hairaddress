create PROCEDURE [dbo].[GetServiceseForDataToTaskWorker]
    @From DATETIME,
    @To DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT OD.Id, OD.QTE, OD.Price, OD.Amount, ISNULL([NAME], N'نقدى') AS CustmerName,
               P_NameProduct, OD.Id_PRODUCT, DATE_ORDER, OfferOrder
        FROM OrderDetails OD
        LEFT JOIN Products ON P_Id = Id_PRODUCT
        LEFT JOIN [ORDER] ON [ORDER].Id_ORDER = OD.Id_ORDER
        LEFT JOIN CUSTMER ON Custmer.Id = OD.Id_Custmer
        WHERE Date_Order BETWEEN @From AND @To
          AND OD.QTE > 0
          AND NOT EXISTS (
              SELECT 1
              FROM tbltasksWorker tw
              WHERE tw.Id_OrderDetails = OD.Id
          );
    END TRY
    BEGIN CATCH
        -- معالجة الأخطاء
        SELECT ERROR_MESSAGE() AS ErrorMessage;
    END CATCH
END