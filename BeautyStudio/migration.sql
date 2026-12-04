IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Appointments] (
    [Id] int NOT NULL IDENTITY,
    [LocationId] int NOT NULL,
    [ClientId] int NOT NULL,
    [EmployeeId] int NOT NULL,
    [ServiceId] int NOT NULL,
    [StartAt] datetime2 NOT NULL,
    [EndAt] datetime2 NOT NULL,
    [Status] int NOT NULL,
    [Notes] nvarchar(1000) NULL,
    CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id])
);

CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [Clients] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [Email] nvarchar(100) NULL,
    [Phone] nvarchar(20) NULL,
    [Notes] nvarchar(2000) NULL,
    [HairType] nvarchar(50) NULL,
    [HairLength] nvarchar(max) NULL,
    [HairColor] nvarchar(max) NULL,
    [ScalpType] nvarchar(max) NULL,
    [Allergies] nvarchar(500) NULL,
    [Sensitivities] nvarchar(max) NULL,
    [AvailablePoints] int NOT NULL,
    [LifetimePoints] int NOT NULL,
    [ClientLevelId] int NULL,
    [TotalVisits] int NOT NULL,
    [TotalSpentMinor] int NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY ([Id])
);

CREATE TABLE [Employees] (
    [Id] int NOT NULL IDENTITY,
    [LocationId] int NOT NULL,
    [UserId] int NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [RoleId] int NOT NULL,
    [Bio] nvarchar(1000) NULL,
    [ProfilePhotoUrl] nvarchar(500) NULL,
    [ExperienceYears] int NOT NULL,
    [EmploymentStatus] int NOT NULL,
    [CanReceiveAppointments] bit NOT NULL,
    [IsVisibleInBooking] bit NOT NULL,
    [Points] int NOT NULL,
    CONSTRAINT [PK_Employees] PRIMARY KEY ([Id])
);

CREATE TABLE [EmployeeServices] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [ServiceId] int NOT NULL,
    CONSTRAINT [PK_EmployeeServices] PRIMARY KEY ([Id])
);

CREATE TABLE [Locations] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Address] nvarchar(200) NOT NULL,
    [City] nvarchar(100) NOT NULL,
    [Country] nvarchar(100) NOT NULL,
    [Phone] nvarchar(30) NOT NULL,
    [TimeZone] nvarchar(100) NOT NULL,
    [WorkingHours] nvarchar(max) NOT NULL,
    [IsAvailable] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Locations] PRIMARY KEY ([Id])
);

CREATE TABLE [PortfolioItems] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [ServiceId] int NULL,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(2000) NOT NULL,
    [LocationId] int NOT NULL,
    [ImageUrl] nvarchar(500) NOT NULL,
    [ThumbnailUrl] nvarchar(500) NULL,
    [ServiceDate] datetime2 NOT NULL,
    [IsPublished] bit NOT NULL,
    [IsFeatured] bit NOT NULL,
    [PositiveVotes] int NOT NULL,
    [NegativeVotes] int NOT NULL,
    CONSTRAINT [PK_PortfolioItems] PRIMARY KEY ([Id])
);

CREATE TABLE [RoleRules] (
    [RoleId] int NOT NULL,
    [Type] int NOT NULL,
    [Code] int NOT NULL,
    CONSTRAINT [PK_RoleRules] PRIMARY KEY ([RoleId], [Type], [Code]),
    CONSTRAINT [CK_RoleRules_RoleId] CHECK ([RoleId] BETWEEN 0 AND 10),
    CONSTRAINT [CK_RoleRules_Type] CHECK ([Type] IN (1, 2))
);

CREATE TABLE [Services] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(1000) NOT NULL,
    [DurationMinutes] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [CategoryId] int NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Services] PRIMARY KEY ([Id])
);

CREATE TABLE [EmployeeCertifications] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Issuer] nvarchar(max) NULL,
    [CertificateNumber] nvarchar(max) NULL,
    [IssuedAt] datetime2 NULL,
    [ExpiresAt] datetime2 NULL,
    [DocumentUrl] nvarchar(max) NULL,
    [IsVerified] bit NOT NULL,
    CONSTRAINT [PK_EmployeeCertifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EmployeeCertifications_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [EmployeeSkills] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [SkillName] nvarchar(max) NOT NULL,
    [SkillLevel] int NOT NULL,
    [VerifiedByEmployeeId] int NULL,
    [VerifiedAt] datetime2 NULL,
    CONSTRAINT [PK_EmployeeSkills] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EmployeeSkills_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [PortfolioVote] (
    [Id] int NOT NULL IDENTITY,
    [PortfolioItemId] int NOT NULL,
    [UserId] int NOT NULL,
    [Vote] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_PortfolioVote] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PortfolioVote_PortfolioItems_PortfolioItemId] FOREIGN KEY ([PortfolioItemId]) REFERENCES [PortfolioItems] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Appointments_ClientId] ON [Appointments] ([ClientId]);

CREATE INDEX [IX_Appointments_EmployeeId] ON [Appointments] ([EmployeeId]);

CREATE INDEX [IX_Appointments_EmployeeId_StartAt] ON [Appointments] ([EmployeeId], [StartAt]);

CREATE INDEX [IX_Appointments_LocationId] ON [Appointments] ([LocationId]);

CREATE INDEX [IX_Appointments_LocationId_StartAt] ON [Appointments] ([LocationId], [StartAt]);

CREATE INDEX [IX_Appointments_StartAt] ON [Appointments] ([StartAt]);

CREATE INDEX [IX_Clients_Email] ON [Clients] ([Email]);

CREATE UNIQUE INDEX [IX_Clients_UserId] ON [Clients] ([UserId]);

CREATE INDEX [IX_EmployeeCertifications_EmployeeId] ON [EmployeeCertifications] ([EmployeeId]);

CREATE INDEX [IX_Employees_IsVisibleInBooking] ON [Employees] ([IsVisibleInBooking]);

CREATE INDEX [IX_Employees_LocationId] ON [Employees] ([LocationId]);

CREATE INDEX [IX_Employees_RoleId] ON [Employees] ([RoleId]);

CREATE UNIQUE INDEX [IX_Employees_UserId] ON [Employees] ([UserId]);

CREATE INDEX [IX_EmployeeSkills_EmployeeId] ON [EmployeeSkills] ([EmployeeId]);

CREATE INDEX [IX_Locations_City] ON [Locations] ([City]);

CREATE INDEX [IX_Locations_City_Country] ON [Locations] ([City], [Country]);

CREATE INDEX [IX_Locations_Country] ON [Locations] ([Country]);

CREATE INDEX [IX_Locations_IsAvailable] ON [Locations] ([IsAvailable]);

CREATE INDEX [IX_PortfolioItems_EmployeeId] ON [PortfolioItems] ([EmployeeId]);

CREATE INDEX [IX_PortfolioItems_IsPublished] ON [PortfolioItems] ([IsPublished]);

CREATE INDEX [IX_PortfolioItems_LocationId] ON [PortfolioItems] ([LocationId]);

CREATE INDEX [IX_PortfolioItems_ServiceDate] ON [PortfolioItems] ([ServiceDate]);

CREATE INDEX [IX_PortfolioItems_ServiceId] ON [PortfolioItems] ([ServiceId]);

CREATE INDEX [IX_PortfolioVote_PortfolioItemId] ON [PortfolioVote] ([PortfolioItemId]);

CREATE INDEX [IX_RoleRules_RoleId_Type_Code] ON [RoleRules] ([RoleId], [Type], [Code]);

CREATE INDEX [IX_Services_CategoryId] ON [Services] ([CategoryId]);

CREATE INDEX [IX_Services_Name] ON [Services] ([Name]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261122105831_InitialCreate', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Votes] (
    [Id] int NOT NULL IDENTITY,
    [ClientId] int NOT NULL,
    [EmployeeId] int NOT NULL,
    [ServiceId] int NOT NULL,
    [AppointmentId] int NOT NULL,
    [Score] int NOT NULL,
    [Message] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Votes] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_Votes_AppointmentId] ON [Votes] ([AppointmentId]);

CREATE INDEX [IX_Votes_EmployeeId] ON [Votes] ([EmployeeId]);

CREATE INDEX [IX_Votes_ServiceId] ON [Votes] ([ServiceId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126182412_AddVotes', N'10.0.15');

COMMIT;
GO

