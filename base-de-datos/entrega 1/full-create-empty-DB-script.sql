-- Creates new empty DB

USE master;
GO

CREATE DATABASE [ObjectSimulator];
GO

IF SERVERPROPERTY('EngineEdition') <> 5
BEGIN
    ALTER DATABASE [ObjectSimulator] SET READ_COMMITTED_SNAPSHOT ON;
END;
GO

USE ObjectSimulator;
GO


-- Load DB to a new already created database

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
GO

CREATE TABLE [Accesses] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Accesses] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [SimulatedTypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SimulatedTypes] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Classes] (
    [Id] int NOT NULL,
    [IsAbstract] bit NOT NULL,
    [IsSealed] bit NOT NULL,
    [BaseClassId] int NULL,
    CONSTRAINT [PK_Classes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Classes_Classes_BaseClassId] FOREIGN KEY ([BaseClassId]) REFERENCES [Classes] ([Id]),
    CONSTRAINT [FK_Classes_SimulatedTypes_Id] FOREIGN KEY ([Id]) REFERENCES [SimulatedTypes] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Methods] (
    [Id] int NOT NULL IDENTITY,
    [ReturnTypeId] int NOT NULL,
    [AccessTypeId] int NOT NULL,
    [SimulatedTypeId] int NOT NULL,
    CONSTRAINT [PK_Methods] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Methods_Accesses_AccessTypeId] FOREIGN KEY ([AccessTypeId]) REFERENCES [Accesses] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Methods_SimulatedTypes_ReturnTypeId] FOREIGN KEY ([ReturnTypeId]) REFERENCES [SimulatedTypes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Methods_SimulatedTypes_SimulatedTypeId] FOREIGN KEY ([SimulatedTypeId]) REFERENCES [SimulatedTypes] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [SimulatedAttributes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [SimulatedTypeId] int NOT NULL,
    [AccessTypeId] int NOT NULL,
    [ClassId] int NULL,
    CONSTRAINT [PK_SimulatedAttributes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SimulatedAttributes_Accesses_AccessTypeId] FOREIGN KEY ([AccessTypeId]) REFERENCES [Accesses] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_SimulatedAttributes_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES [Classes] ([Id]),
    CONSTRAINT [FK_SimulatedAttributes_SimulatedTypes_SimulatedTypeId] FOREIGN KEY ([SimulatedTypeId]) REFERENCES [SimulatedTypes] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [CompositeMethods] (
    [Id] int NOT NULL,
    CONSTRAINT [PK_CompositeMethods] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CompositeMethods_Methods_Id] FOREIGN KEY ([Id]) REFERENCES [Methods] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [InnerMethodLink] (
    [Id] int NOT NULL IDENTITY,
    [Source] nvarchar(max) NOT NULL,
    [InnerMethodId] int NOT NULL,
    CONSTRAINT [PK_InnerMethodLink] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InnerMethodLink_Methods_InnerMethodId] FOREIGN KEY ([InnerMethodId]) REFERENCES [Methods] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [LocalVariables] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [SimulatedTypeId] int NOT NULL,
    [MethodId] int NULL,
    CONSTRAINT [PK_LocalVariables] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LocalVariables_Methods_MethodId] FOREIGN KEY ([MethodId]) REFERENCES [Methods] ([Id]),
    CONSTRAINT [FK_LocalVariables_SimulatedTypes_SimulatedTypeId] FOREIGN KEY ([SimulatedTypeId]) REFERENCES [SimulatedTypes] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Parameters] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [SimulatedTypeId] int NOT NULL,
    [MethodId] int NULL,
    CONSTRAINT [PK_Parameters] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Parameters_Methods_MethodId] FOREIGN KEY ([MethodId]) REFERENCES [Methods] ([Id]),
    CONSTRAINT [FK_Parameters_SimulatedTypes_SimulatedTypeId] FOREIGN KEY ([SimulatedTypeId]) REFERENCES [SimulatedTypes] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Classes_BaseClassId] ON [Classes] ([BaseClassId]);
GO

CREATE INDEX [IX_InnerMethodLink_InnerMethodId] ON [InnerMethodLink] ([InnerMethodId]);
GO

CREATE INDEX [IX_LocalVariables_MethodId] ON [LocalVariables] ([MethodId]);
GO

CREATE INDEX [IX_LocalVariables_SimulatedTypeId] ON [LocalVariables] ([SimulatedTypeId]);
GO

CREATE INDEX [IX_Methods_AccessTypeId] ON [Methods] ([AccessTypeId]);
GO

CREATE INDEX [IX_Methods_ReturnTypeId] ON [Methods] ([ReturnTypeId]);
GO

CREATE INDEX [IX_Methods_SimulatedTypeId] ON [Methods] ([SimulatedTypeId]);
GO

CREATE INDEX [IX_Parameters_MethodId] ON [Parameters] ([MethodId]);
GO

CREATE INDEX [IX_Parameters_SimulatedTypeId] ON [Parameters] ([SimulatedTypeId]);
GO

CREATE INDEX [IX_SimulatedAttributes_AccessTypeId] ON [SimulatedAttributes] ([AccessTypeId]);
GO

CREATE INDEX [IX_SimulatedAttributes_ClassId] ON [SimulatedAttributes] ([ClassId]);
GO

CREATE INDEX [IX_SimulatedAttributes_SimulatedTypeId] ON [SimulatedAttributes] ([SimulatedTypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250416220546_InitialCreation', N'8.0.15');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [SimulatedAttributes] DROP CONSTRAINT [FK_SimulatedAttributes_Classes_ClassId];
GO

DROP TABLE [Classes];
GO

ALTER TABLE [SimulatedTypes] ADD [BaseClassId] int NULL;
GO

ALTER TABLE [SimulatedTypes] ADD [Discriminator] nvarchar(13) NOT NULL DEFAULT N'';
GO

ALTER TABLE [SimulatedTypes] ADD [IsAbstract] bit NULL;
GO

ALTER TABLE [SimulatedTypes] ADD [IsSealed] bit NULL;
GO

CREATE INDEX [IX_SimulatedTypes_BaseClassId] ON [SimulatedTypes] ([BaseClassId]);
GO

ALTER TABLE [SimulatedAttributes] ADD CONSTRAINT [FK_SimulatedAttributes_SimulatedTypes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES [SimulatedTypes] ([Id]);
GO

ALTER TABLE [SimulatedTypes] ADD CONSTRAINT [FK_SimulatedTypes_SimulatedTypes_BaseClassId] FOREIGN KEY ([BaseClassId]) REFERENCES [SimulatedTypes] ([Id]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250419185918_HierarchyConfigUpdate', N'8.0.15');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [InnerMethodLink] DROP CONSTRAINT [FK_InnerMethodLink_Methods_InnerMethodId];
GO

ALTER TABLE [Methods] DROP CONSTRAINT [FK_Methods_Accesses_AccessTypeId];
GO

ALTER TABLE [Methods] DROP CONSTRAINT [FK_Methods_SimulatedTypes_SimulatedTypeId];
GO

EXEC sp_rename N'[Methods].[SimulatedTypeId]', N'DeclaringTypeId', N'COLUMN';
GO

EXEC sp_rename N'[Methods].[IX_Methods_SimulatedTypeId]', N'IX_Methods_DeclaringTypeId', N'INDEX';
GO

ALTER TABLE [Methods] ADD [IsAbstract] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [Methods] ADD [IsSealed] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [Methods] ADD [Name] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [InnerMethodLink] ADD [MethodId] int NULL;
GO

CREATE INDEX [IX_InnerMethodLink_MethodId] ON [InnerMethodLink] ([MethodId]);
GO

ALTER TABLE [InnerMethodLink] ADD CONSTRAINT [FK_InnerMethodLink_Methods_InnerMethodId] FOREIGN KEY ([InnerMethodId]) REFERENCES [Methods] ([Id]) ON DELETE NO ACTION;
GO

ALTER TABLE [InnerMethodLink] ADD CONSTRAINT [FK_InnerMethodLink_Methods_MethodId] FOREIGN KEY ([MethodId]) REFERENCES [Methods] ([Id]);
GO

ALTER TABLE [Methods] ADD CONSTRAINT [FK_Methods_Accesses_AccessTypeId] FOREIGN KEY ([AccessTypeId]) REFERENCES [Accesses] ([Id]) ON DELETE NO ACTION;
GO

ALTER TABLE [Methods] ADD CONSTRAINT [FK_Methods_SimulatedTypes_DeclaringTypeId] FOREIGN KEY ([DeclaringTypeId]) REFERENCES [SimulatedTypes] ([Id]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250505051448_NewDbSetAndFKs', N'8.0.15');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250508060125_MethodTPHConfig', N'8.0.15');
GO

COMMIT;
GO

