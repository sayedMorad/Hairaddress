USE [HairDresserDB]
GO

/****** Object:  StoredProcedure [dbo].[spSalesReport]    Script Date: 12/17/2020 9:31:00 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spProductsSales] 
	-- Add the parameters for the stored procedure here
	(@StarDate datetime,
	@EndDate datetime,@custmerId int =null , @ProductId int =null)

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT [DATE_ORDER] N'«· «—ÌŒ',isnull([NAME],N'‰ﬁœÏ') as N'«·⁄„Ì·',[Discount] N'«·Œ’„'  ,[TotalAmount] N'≈Ã„«·Ì «·›« Ê—…'
	,P_NameProduct N'«·Œœ„…',QTE N'«·ﬂ„Ì…',Price N'«·”⁄—',Amount '«·ﬁÌ„…'	  , [us_Username] N'«·ﬂ«‘Ì—', [PayedFree] N'Œœ„… „Ã«‰Ì…'
				,isnull([VisaPayment],0) N'›Ì“«' ,isnull(BankPayment,0) N'«Ìœ«⁄ »‰ﬂÌ'
                 FROM [dbo].[ORDER]  left join tblBoxShift on BSt_ID=SheftID 
                  left join CUSTMER on CUSTMER.Id=[ORDER].CUSTMER_ID  left join tblUsers on us_id=Bst_CasherID 
				  left join OrderDetails on OrderDetails.ID_ORDER = [ORDER].Id_ORDER
				  left join Products on P_Id=OrderDetails.Id_PRODUCT
                where DATE_ORDER Between @StarDate and @EndDate 
				and P_CategoryID = 20
				and Id_PRODUCT =isnull(@ProductID , Id_PRODUCT)
				and [ORDER].CUSTMER_ID = ISNULL(@custmerId,[ORDER].CUSTMER_ID)
				order by DATE_ORDER
END
GO


