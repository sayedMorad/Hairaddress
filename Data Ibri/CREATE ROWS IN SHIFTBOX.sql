ALTER TABLE [tblBoxShift]
ADD 
    [ShiftEndNotes] NVARCHAR(MAX),
    [CashShiftSales] DECIMAL(18, 3) DEFAULT 0 CHECK ([CashShiftSales] >= 0),
    [VisaShiftSales] DECIMAL(18, 3) DEFAULT 0 CHECK ([VisaShiftSales] >= 0),
    [DepositShiftSales] DECIMAL(18, 3) DEFAULT 0 CHECK ([DepositShiftSales] >= 0),
	[TotalShiftSales] DECIMAL(18, 3) DEFAULT 0 CHECK ([TotalShiftSales] >= 0),
	[ShiftExpenses] DECIMAL(18, 3) DEFAULT 0 CHECK ([ShiftExpenses] >= 0);