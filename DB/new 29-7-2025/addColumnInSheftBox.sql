Alter table [tblBoxShift]
Add [ShiftEndNotes] nvarchar(max)
,[CashShiftSales] decimal(18, 3)
,[VisaShiftSales] decimal(18, 3)
,[DepositShiftSales] decimal(18, 3)
,[TotalShiftSales] decimal(18, 3)
,[ShiftExpenses] decimal(18, 3)

EXEC sp_columns [tblBoxShift];