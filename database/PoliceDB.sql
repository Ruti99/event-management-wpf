CREATE DATABASE [PoliceDB];
GO
USE [PoliceDB];
GO

CREATE TABLE [dbo].[demoToPrem] (
    [code] INT NOT NULL,
    [codeDemo] INT NOT NULL,
    [status] BIT NULL,
    [date] DATETIME NOT NULL,
    [address] NVARCHAR(50) NOT NULL,
    [sector] NVARCHAR(50) NOT NULL,
    [describe] NVARCHAR(50) NOT NULL,
    [castumerId] NCHAR(10) NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

GO
