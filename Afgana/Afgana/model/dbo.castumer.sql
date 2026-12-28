CREATE TABLE [dbo].[castumer] (
    [Id]              NVARCHAR (50) NOT NULL,
    [firstName]       NVARCHAR (50) NOT NULL,
    [lastName]        NVARCHAR (50) NOT NULL,
    [bornYear]        INT           NOT NULL,
    [code]            NVARCHAR (50) NULL,
    [gender]          NVARCHAR (50) NOT NULL,
    [sector]          INT           NOT NULL,
    [email]           NVARCHAR (50) NOT NULL,
    [phone]           NVARCHAR (50) NOT NULL,
    [address]         NVARCHAR (50) NOT NULL,
    [houseNumber]     NVARCHAR (50) NOT NULL,
    [city]            INT           NOT NULL,
    [waitForApproval] BIT           NOT NULL,
    [status]          BIT           NOT NULL,
    [isCastumer]      BIT           NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_castumer_Tosector] FOREIGN KEY ([sector]) REFERENCES [dbo].[sector] ([code]),
    CONSTRAINT [FK_castumer_Tocity] FOREIGN KEY ([city]) REFERENCES [dbo].[city] ([code])
);

