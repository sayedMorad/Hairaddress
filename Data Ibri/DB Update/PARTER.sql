USE [HairDresserDB]
GO

ALTER TABLE [dbo].[tblPartnershipType] DROP CONSTRAINT [DF_tblPartnershipType_Ps_CreateDate]
GO

/****** Object:  Table [dbo].[tblPartnershipType]    Script Date: 12/1/2022 9:53:34 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblPartnershipType]') AND type in (N'U'))
DROP TABLE [dbo].[tblPartnershipType]
GO

/****** Object:  Table [dbo].[tblPartnershipType]    Script Date: 12/1/2022 9:53:34 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblPartnershipType](
	[Ps_ID] [int]   NOT NULL,
	[Ps_NamePart] [nvarchar](50) NULL,
	[Ps_CostPart] [decimal](18, 3) NULL,
	[Ps_createBy] [int] NULL,
	[Ps_CreateDate] [datetime] NULL,
 CONSTRAINT [PK_tblPartnershipType] PRIMARY KEY CLUSTERED 
(
	[Ps_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[tblPartnershipType] ADD  CONSTRAINT [DF_tblPartnershipType_Ps_CreateDate]  DEFAULT (getdate()) FOR [Ps_CreateDate]
GO




INSERT [dbo].[tblPartnershipType] ([Ps_ID], [Ps_NamePart], [Ps_CostPart], [Ps_createBy], [Ps_CreateDate]) VALUES (1, N'الاشتراك الذهبي', CAST(30.000 AS Decimal(18, 3)), 1, CAST(N'2019-01-29T12:29:27.880' AS DateTime))
INSERT [dbo].[tblPartnershipType] ([Ps_ID], [Ps_NamePart], [Ps_CostPart], [Ps_createBy], [Ps_CreateDate]) VALUES (2, N'الاشتراك الفضي', CAST(10.000 AS Decimal(18, 3)), 1, CAST(N'2019-01-29T12:31:21.940' AS DateTime))
INSERT [dbo].[tblPartnershipType] ([Ps_ID], [Ps_NamePart], [Ps_CostPart], [Ps_createBy], [Ps_CreateDate]) VALUES (3, N'الاشتراك البرونزى', CAST(1.000 AS Decimal(18, 3)), 1, CAST(N'2019-01-29T12:31:55.670' AS DateTime))

GO