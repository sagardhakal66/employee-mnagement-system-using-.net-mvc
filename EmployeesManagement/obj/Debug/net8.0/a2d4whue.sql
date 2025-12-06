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
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(128) NOT NULL,
    [ProviderKey] nvarchar(128) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(128) NOT NULL,
    [Name] nvarchar(128) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'00000000000000_CreateIdentitySchema', N'9.0.4');

CREATE TABLE [Employees] (
    [Id] int NOT NULL IDENTITY,
    [EmpNo] nvarchar(max) NOT NULL,
    [FirstName] nvarchar(max) NOT NULL,
    [MiddleName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [PhoneNumber] int NOT NULL,
    [EmailAddress] nvarchar(max) NOT NULL,
    [Country] nvarchar(max) NOT NULL,
    [DateOfBirth] datetime2 NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Department] nvarchar(max) NOT NULL,
    [Desgination] nvarchar(max) NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Employees] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250320103015_EmployeesDetails', N'9.0.4');

CREATE TABLE [Banks] (
    [Id] int NOT NULL IDENTITY,
    [Code] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [AccountNo] int NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Banks] PRIMARY KEY ([Id])
);

CREATE TABLE [Departments] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])
);

CREATE TABLE [Designations] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Designations] PRIMARY KEY ([Id])
);

CREATE TABLE [SLeaveTypes] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_SLeaveTypes] PRIMARY KEY ([Id])
);

CREATE TABLE [SystemCodes] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_SystemCodes] PRIMARY KEY ([Id])
);

CREATE TABLE [SystemCodeDetails] (
    [Id] int NOT NULL IDENTITY,
    [SystemCodeId] int NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [OrderNo] int NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_SystemCodeDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SystemCodeDetails_SystemCodes_SystemCodeId] FOREIGN KEY ([SystemCodeId]) REFERENCES [SystemCodes] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_SystemCodeDetails_SystemCodeId] ON [SystemCodeDetails] ([SystemCodeId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250326050919_SettingsDetails', N'9.0.4');

CREATE TABLE [Countries] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Countries] PRIMARY KEY ([Id])
);

CREATE TABLE [Cities] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [CountryId] int NOT NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Cities_Countries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [Countries] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Cities_CountryId] ON [Cities] ([CountryId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250326053103_Countries', N'9.0.4');

ALTER TABLE [AspNetRoleClaims] DROP CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId];

ALTER TABLE [AspNetUserClaims] DROP CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId];

ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId];

ALTER TABLE [AspNetUserRoles] DROP CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId];

ALTER TABLE [AspNetUserRoles] DROP CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId];

ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId];

ALTER TABLE [Cities] DROP CONSTRAINT [FK_Cities_Countries_CountryId];

ALTER TABLE [SystemCodeDetails] DROP CONSTRAINT [FK_SystemCodeDetails_SystemCodes_SystemCodeId];

CREATE TABLE [LeaveApplications] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [NoOfDays] int NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [DurationId] int NOT NULL,
    [LeaveTypeId] int NOT NULL,
    [Attachement] nvarchar(max) NULL,
    [Description] nvarchar(max) NOT NULL,
    [StatusId] int NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NOT NULL,
    [ApprovedById] nvarchar(max) NULL,
    [ApprovedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_LeaveApplications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LeaveApplications_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LeaveApplications_SLeaveTypes_LeaveTypeId] FOREIGN KEY ([LeaveTypeId]) REFERENCES [SLeaveTypes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LeaveApplications_SystemCodeDetails_DurationId] FOREIGN KEY ([DurationId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LeaveApplications_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_LeaveApplications_DurationId] ON [LeaveApplications] ([DurationId]);

CREATE INDEX [IX_LeaveApplications_EmployeeId] ON [LeaveApplications] ([EmployeeId]);

CREATE INDEX [IX_LeaveApplications_LeaveTypeId] ON [LeaveApplications] ([LeaveTypeId]);

CREATE INDEX [IX_LeaveApplications_StatusId] ON [LeaveApplications] ([StatusId]);

ALTER TABLE [AspNetRoleClaims] ADD CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [AspNetUserClaims] ADD CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [AspNetUserLogins] ADD CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [AspNetUserRoles] ADD CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [AspNetUserRoles] ADD CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [AspNetUserTokens] ADD CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Cities] ADD CONSTRAINT [FK_Cities_Countries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [Countries] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SystemCodeDetails] ADD CONSTRAINT [FK_SystemCodeDetails_SystemCodes_SystemCodeId] FOREIGN KEY ([SystemCodeId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250326103038_LeaveApplications', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250402135632_LeaveApplication', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250403090509_InitialIdentitySetup', N'9.0.4');

DECLARE @var sysname;
SELECT @var = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Employees]') AND [c].[name] = N'PhoneNumber');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Employees] DROP CONSTRAINT [' + @var + '];');
ALTER TABLE [Employees] ALTER COLUMN [PhoneNumber] nvarchar(10) NOT NULL;

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserTokens]') AND [c].[name] = N'Name');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [AspNetUserTokens] ALTER COLUMN [Name] nvarchar(450) NOT NULL;

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserTokens]') AND [c].[name] = N'LoginProvider');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [AspNetUserTokens] ALTER COLUMN [LoginProvider] nvarchar(450) NOT NULL;

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserLogins]') AND [c].[name] = N'ProviderKey');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [AspNetUserLogins] ALTER COLUMN [ProviderKey] nvarchar(450) NOT NULL;

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserLogins]') AND [c].[name] = N'LoginProvider');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [AspNetUserLogins] ALTER COLUMN [LoginProvider] nvarchar(450) NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250409104310_UpdatePhoneNumberType', N'9.0.4');

CREATE TABLE [ContactForms] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [PhoneNumber] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [SubmittedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ContactForms] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250409111135_AddContactFormTable', N'9.0.4');

DROP TABLE [ContactForms];

ALTER TABLE [AspNetUsers] ADD [Discriminator] nvarchar(21) NOT NULL DEFAULT N'';

ALTER TABLE [AspNetUsers] ADD [FirstName] nvarchar(max) NULL;

ALTER TABLE [AspNetUsers] ADD [LastName] nvarchar(max) NULL;

CREATE TABLE [Attendances] (
    [Id] int NOT NULL IDENTITY,
    [Date] datetime2 NOT NULL,
    [IsPresent] bit NOT NULL,
    [Remarks] nvarchar(max) NULL,
    [EmployeeId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_Attendances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Attendances_AspNetUsers_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Salaries] (
    [Id] int NOT NULL IDENTITY,
    [MonthYear] datetime2 NOT NULL,
    [BasicSalary] decimal(18,2) NOT NULL,
    [Bonus] decimal(18,2) NOT NULL,
    [Deductions] decimal(18,2) NOT NULL,
    [EmployeeId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_Salaries] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Salaries_AspNetUsers_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Attendances_EmployeeId] ON [Attendances] ([EmployeeId]);

CREATE INDEX [IX_Salaries_EmployeeId] ON [Salaries] ([EmployeeId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250410090014_AddFirstNameLastNameColumns', N'9.0.4');

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'AspNetUsers' AND COLUMN_NAME = 'Discriminator') BEGIN ALTER TABLE AspNetUsers ADD Discriminator NVARCHAR(MAX) NULL END

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250410090954_AddDiscriminatorColumn', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250410093538_AddFirstNameLastNameToApplicationUser', N'9.0.4');

ALTER TABLE [AspNetUsers] ADD [CreatedById] nvarchar(max) NULL;

ALTER TABLE [AspNetUsers] ADD [CreatedOn] datetime2 NULL;

ALTER TABLE [AspNetUsers] ADD [MiddleName] nvarchar(max) NULL;

ALTER TABLE [AspNetUsers] ADD [ModifiedById] nvarchar(max) NULL;

ALTER TABLE [AspNetUsers] ADD [ModifiedOn] datetime2 NULL;

ALTER TABLE [AspNetUsers] ADD [NationalId] nvarchar(max) NULL;

ALTER TABLE [AspNetUsers] ADD [PasswordChangedOn] datetime2 NULL;

ALTER TABLE [AspNetUsers] ADD [RoleId] nvarchar(450) NULL;

CREATE INDEX [IX_AspNetUsers_RoleId] ON [AspNetUsers] ([RoleId]);

ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250413052434_UpdatesUserDetails', N'9.0.4');

CREATE TABLE [ESalarys] (
    [Id] int NOT NULL IDENTITY,
    [EmployeeId] int NOT NULL,
    [EmployeeName] nvarchar(100) NOT NULL,
    [BasicSalary] decimal(18,2) NOT NULL,
    [Allowance] decimal(18,2) NOT NULL,
    [Deduction] decimal(18,2) NOT NULL,
    [PaymentDate] datetime2 NULL,
    [PaymentMethod] nvarchar(50) NOT NULL DEFAULT N'Bank Transfer',
    [PaymentReference] nvarchar(100) NULL,
    CONSTRAINT [PK_ESalarys] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ESalarys_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_ESalarys_EmployeeId] ON [ESalarys] ([EmployeeId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250415055004_AddESalaryTable', N'9.0.4');

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ESalarys]') AND [c].[name] = N'EmployeeName');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [ESalarys] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [ESalarys] ALTER COLUMN [EmployeeName] nvarchar(100) NULL;

ALTER TABLE [ESalarys] ADD [EmployeeId] int NOT NULL DEFAULT 0;

ALTER TABLE [ESalarys] ADD [PaymentDate] datetime2 NULL;

ALTER TABLE [ESalarys] ADD [PaymentMethod] nvarchar(50) NOT NULL DEFAULT N'';

ALTER TABLE [ESalarys] ADD [PaymentReference] nvarchar(100) NULL;

CREATE INDEX [IX_ESalarys_EmployeeId] ON [ESalarys] ([EmployeeId]);

ALTER TABLE [ESalarys] ADD CONSTRAINT [FK_ESalarys_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250415072017_UpdateESalaryModel', N'9.0.4');

COMMIT;
GO

