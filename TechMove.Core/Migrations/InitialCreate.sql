CREATE TABLE [Clients] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(120) NOT NULL,
    [ContactDetails] nvarchar(250) NOT NULL,
    [Region] nvarchar(80) NOT NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY ([Id])
);

CREATE TABLE [Contracts] (
    [Id] int NOT NULL IDENTITY,
    [ClientId] int NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [Status] int NOT NULL,
    [ServiceLevel] nvarchar(80) NOT NULL,
    [SignedAgreementFileName] nvarchar(max) NULL,
    [SignedAgreementPath] nvarchar(max) NULL,
    CONSTRAINT [PK_Contracts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Contracts_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [ServiceRequests] (
    [Id] int NOT NULL IDENTITY,
    [ContractId] int NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [UsdCost] decimal(18,2) NOT NULL,
    [Cost] decimal(18,2) NOT NULL,
    [ExchangeRate] decimal(18,4) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_ServiceRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ServiceRequests_Contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [Contracts] ([Id]) ON DELETE CASCADE
);

SET IDENTITY_INSERT [Clients] ON;
INSERT INTO [Clients] ([Id], [ContactDetails], [Name], [Region])
VALUES
    (1, N'ops@capefreight.example | +27 21 555 0110', N'Cape Freight Partners', N'Western Cape'),
    (2, N'admin@globalrelocation.example | +1 212 555 0188', N'Global Relocation Co.', N'International');
SET IDENTITY_INSERT [Clients] OFF;

SET IDENTITY_INSERT [Contracts] ON;
INSERT INTO [Contracts] ([Id], [ClientId], [EndDate], [ServiceLevel], [SignedAgreementFileName], [SignedAgreementPath], [StartDate], [Status])
VALUES
    (1, 1, '2026-12-31T00:00:00.0000000', N'Premium', NULL, NULL, '2026-01-01T00:00:00.0000000', 1),
    (2, 2, '2025-12-31T00:00:00.0000000', N'Standard', NULL, NULL, '2025-01-01T00:00:00.0000000', 2);
SET IDENTITY_INSERT [Contracts] OFF;

CREATE INDEX [IX_Contracts_ClientId] ON [Contracts] ([ClientId]);
CREATE INDEX [IX_ServiceRequests_ContractId] ON [ServiceRequests] ([ContractId]);
