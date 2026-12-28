CREATE DATABASE [RozenbergDB];
GO
USE [RozenbergDB];
GO

CREATE TABLE [dbo].[castumer] (
    [Id] NVARCHAR(50) NOT NULL,
    [firstName] NVARCHAR(50) NOT NULL,
    [lastName] NVARCHAR(50) NOT NULL,
    [bornYear] INT NOT NULL,
    [code] NVARCHAR(50) NULL,
    [gender] NVARCHAR(50) NOT NULL,
    [sector] INT NOT NULL,
    [email] NVARCHAR(50) NOT NULL,
    [phone] NVARCHAR(50) NOT NULL,
    [address] NVARCHAR(50) NOT NULL,
    [houseNumber] NVARCHAR(50) NOT NULL,
    [city] INT NOT NULL,
    [waitForApproval] BIT NOT NULL,
    [status] BIT NOT NULL,
    [isCastumer] BIT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id])
);
GO

CREATE TABLE [dbo].[city] (
    [code] INT NOT NULL,
    [city] NVARCHAR(50) NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[demonstration] (
    [code] INT NOT NULL,
    [city] INT NOT NULL,
    [address] NVARCHAR(50) NOT NULL,
    [description] NVARCHAR(50) NOT NULL,
    [beginningTime] DATETIME NOT NULL,
    [castumerId] NVARCHAR(50) NOT NULL,
    [approved] BIT NOT NULL,
    [status] BIT NOT NULL,
    [demonstrationDate] DATETIME NOT NULL,
    [joins] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[joinersInDemo] (
    [code] INT NOT NULL,
    [demoCode] INT NOT NULL,
    [castumerId] NVARCHAR(50) NOT NULL,
    [status] BIT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[order] (
    [code] INT NOT NULL,
    [castumerId] NVARCHAR(50) NOT NULL,
    [date] DATETIME NOT NULL,
    [finalPrice] FLOAT NOT NULL,
    [isSand] BIT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[picture] (
    [code] INT NOT NULL,
    [picture] NVARCHAR(50) NOT NULL,
    [demonstration] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[pramition] (
    [code] INT NOT NULL,
    [demonstrationCode] INT NOT NULL,
    [date] DATETIME NOT NULL,
    [status] BIT NOT NULL,
    [time] DATETIME NOT NULL,
    [massege] NVARCHAR(MAX) NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[product] (
    [code] INT NOT NULL,
    [description] NVARCHAR(50) NOT NULL,
    [price] FLOAT NOT NULL,
    [picture] NVARCHAR(50) NULL,
    [status] BIT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[productInOrder] (
    [code] INT NOT NULL,
    [codeProduct] INT NOT NULL,
    [amount] INT NOT NULL,
    [codeOrder] INT NOT NULL,
    [status] BIT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[respoun] (
    [code] INT NOT NULL,
    [id] NVARCHAR(50) NOT NULL,
    [content] NVARCHAR(MAX) NOT NULL,
    [demonstrationNumber] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[sector] (
    [code] INT NOT NULL,
    [description] NVARCHAR(50) NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

CREATE TABLE [dbo].[sectorProduct] (
    [code] INT NOT NULL,
    [productCode] INT NOT NULL,
    [sector] INT NOT NULL,
    [status] BIT NOT NULL,
    PRIMARY KEY CLUSTERED ([code])
);
GO

ALTER TABLE [dbo].[castumer] ADD CONSTRAINT [FK_castumer_Tocity] FOREIGN KEY ([city]) REFERENCES [dbo].[city] ([code]);
ALTER TABLE [dbo].[castumer] ADD CONSTRAINT [FK_castumer_Tosector] FOREIGN KEY ([sector]) REFERENCES [dbo].[sector] ([code]);
ALTER TABLE [dbo].[demonstration] ADD CONSTRAINT [FK_demonstration_Tocastumer] FOREIGN KEY ([castumerId]) REFERENCES [dbo].[castumer] ([Id]);
ALTER TABLE [dbo].[demonstration] ADD CONSTRAINT [FK_demonstration_Tocity] FOREIGN KEY ([city]) REFERENCES [dbo].[city] ([code]);
ALTER TABLE [dbo].[joinersInDemo] ADD CONSTRAINT [FK_joinersInDemo_ToCastumer] FOREIGN KEY ([castumerId]) REFERENCES [dbo].[castumer] ([Id]);
ALTER TABLE [dbo].[joinersInDemo] ADD CONSTRAINT [FK_joinersInDemo_ToDemo] FOREIGN KEY ([demoCode]) REFERENCES [dbo].[demonstration] ([code]);
ALTER TABLE [dbo].[order] ADD CONSTRAINT [FK_order_Tocastumer] FOREIGN KEY ([castumerId]) REFERENCES [dbo].[castumer] ([Id]);
ALTER TABLE [dbo].[picture] ADD CONSTRAINT [FK_picture_Todemonstration] FOREIGN KEY ([demonstration]) REFERENCES [dbo].[demonstration] ([code]);
ALTER TABLE [dbo].[pramition] ADD CONSTRAINT [FK_pramition_Todemonstration] FOREIGN KEY ([demonstrationCode]) REFERENCES [dbo].[demonstration] ([code]);
ALTER TABLE [dbo].[productInOrder] ADD CONSTRAINT [FK_productInOrder_ToOrder] FOREIGN KEY ([codeOrder]) REFERENCES [dbo].[order] ([code]);
ALTER TABLE [dbo].[productInOrder] ADD CONSTRAINT [FK_productInOrder_Toproduct] FOREIGN KEY ([codeProduct]) REFERENCES [dbo].[product] ([code]);
ALTER TABLE [dbo].[sectorProduct] ADD CONSTRAINT [FK_sectorProduct_Toproduct] FOREIGN KEY ([productCode]) REFERENCES [dbo].[product] ([code]);
ALTER TABLE [dbo].[sectorProduct] ADD CONSTRAINT [FK_sectorProduct_Tosector] FOREIGN KEY ([sector]) REFERENCES [dbo].[sector] ([code]);
ALTER TABLE [dbo].[respoun] ADD CONSTRAINT [FK_Table_Tocastumer] FOREIGN KEY ([id]) REFERENCES [dbo].[castumer] ([Id]);
ALTER TABLE [dbo].[respoun] ADD CONSTRAINT [FK_Table_Todemonstration] FOREIGN KEY ([demonstrationNumber]) REFERENCES [dbo].[demonstration] ([code]);
GO
