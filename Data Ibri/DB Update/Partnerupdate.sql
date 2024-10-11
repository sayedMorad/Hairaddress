USE [HairDresserDB]
GO

/****** Object:  Table [dbo].[tblPartnershipType]    Script Date: 12/2/2022 2:19:13 PM ******/
DROP TABLE [dbo].[tblPartnershipType]
GO

/****** Object:  Table [dbo].[tblPartnershipType]    Script Date: 12/2/2022 2:19:13 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tblPartnershipType](
	[Ps_ID] [int]  NOT NULL,
	[Ps_NamePart] [nvarchar](50) NULL,
	[Ps_CostPart] [decimal](18, 3) NULL,
	[Ps_createBy] [int] NULL,
	[Ps_CreateDate] [datetime] NULL CONSTRAINT [DF_tblPartnershipType_Ps_CreateDate]  DEFAULT (getdate()),
 CONSTRAINT [PK_tblPartnershipType] PRIMARY KEY CLUSTERED 
(
	[Ps_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


