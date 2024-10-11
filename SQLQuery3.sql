/****** Script for SelectTopNRows command from SSMS  ******/
SELECT TOP (1000) [P_Id]
      ,[P_NameProduct]
      ,[P_barcode]
      ,[P_Price]
      ,[P_CategoryID]
      ,[P_CreateBy]
      ,[P_CreateDate]
      ,P_StockOnHand
  FROM [HairDresserDB].[dbo].[Products]
  order by P_StockOnHand Desc 