create table __EFMigrationsHistory
(
    MigrationId    nvarchar(150) not null
        constraint PK___EFMigrationsHistory
            primary key,
    ProductVersion nvarchar(32)  not null
)
go

INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250508235631_NewCreation', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250525063422_InterfaceAddition', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250531073611_InitialSeedData', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250603041445_AttributeInstanceType', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250603235053_LocalVariableInstanceType', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250612052657_NamespaceAddition', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250613020635_StaticMethodsAndAttributes', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250613023740_ApiKeyAddition', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250613052654_VirtualAndOverrideMethods', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250613102519_ParameterInstanceAddition', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250613215633_VoidTypeSeedData', N'8.0.15');
INSERT INTO ObjectSimulator.dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES (N'20250618194451_ParameterInstanceCascade', N'8.0.15');
