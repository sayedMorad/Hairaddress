CREATE TABLE [dbo].[month](
	[month_num] [int] NOT NULL,
	[month_name] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_month] PRIMARY KEY CLUSTERED 
(
	[month_num] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

Go
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (1,N'يناير' )
GO

INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (2,N'فبراير' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (3,N'مارس' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (4,N'أبريل' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (5,N'مايو' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (6,N'يونيو' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (7,N'يوليو' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (8,N'أغسطس' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (9,N'سبتمبر' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (10,N'أكتوبر' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (11,N'نوفمبر' )
GO
INSERT INTO [dbo].[month] ([month_num] ,[month_name])
     VALUES (12,N'ديسمبر' )
GO

-------------------------------------------------

update T1  set T1.T_DateExecuate = T1.CreateDate, T_ValueService =T2.P_Price
from 
  tblTasksworker As T1  
  Inner join Products As T2
   on T1.T_IdProduct = T2.P_Id
 Go

 --------------------------------------------------
 Create PROCEDURE [CounterTeskWorkerNew]
	-- Add the parameters for the stored procedure here
	(@year int   ,@WorkerID int=null)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
SELECT m.month_name as [month]
 ,ISNULL(ServiceLocal,0) 'قيمة خدمات  الفرع' 
	,isnull(t.ServiceTransfar,0) 'قيمة الخدمات المحولة من فروع اخري'
   , isnull(p.total_services,0) 'اجمالى القيمة'
   ,isnull( total_pur,0) 'عدد الخدمات'
	
    FROM [month] m
    LEFT JOIN (SELECT YEAR(T_DateExecuate) AS y, MONTH(T_DateExecuate) AS m, isnull(SUM(T_ValueService),0) as total_services FROM tblTasksWorker 
	where Id_Worker = isnull(@WorkerID,Id_Worker)
	GROUP BY  YEAR(T_DateExecuate),  MONTH(T_DateExecuate)) p
        ON   p.y = isnull(@year,p.y) AND m.month_num = p.m 
	LEFT JOIN (SELECT YEAR(T_DateExecuate) AS y, MONTH(T_DateExecuate) AS m, isnull(SUM(T_ValueService),0) as ServiceTransfar FROM tblTasksWorker 
	where Id_Worker = isnull(@WorkerID,Id_Worker) and T_transfar = 1
	GROUP BY  YEAR(T_DateExecuate),  MONTH(T_DateExecuate)) t
        ON  t.y = isnull(@year,t.y) AND m.month_num = t.m 
	LEFT JOIN (SELECT YEAR(T_DateExecuate) AS y, MONTH(T_DateExecuate) AS m, isnull(SUM(T_ValueService),0) as ServiceLocal FROM tblTasksWorker 
	where Id_Worker = isnull(@WorkerID,Id_Worker) and T_transfar = 0
	GROUP BY  YEAR(T_DateExecuate),  MONTH(T_DateExecuate)) L
        ON  L.y = isnull(@year,L.y) AND m.month_num = L.m 
    LEFT JOIN (SELECT YEAR(T_DateExecuate) AS y, MONTH(T_DateExecuate) AS m, SUM(Qty) AS total_pur FROM tblTasksWorker 
	where Id_Worker = isnull(@WorkerID,Id_Worker)
	GROUP BY YEAR(T_DateExecuate),  MONTH(T_DateExecuate)) i
        ON m.month_num = i.m AND i.y = isnull(@year,i.y)
	
	where  m.month_num = isnull(null,m.month_num)
    ORDER BY m.month_num 

END

