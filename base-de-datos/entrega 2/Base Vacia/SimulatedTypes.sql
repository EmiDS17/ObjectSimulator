create table SimulatedTypes
(
    Id            int identity
        constraint PK_SimulatedTypes
            primary key,
    Name          nvarchar(max) not null,
    Discriminator nvarchar(13)  not null,
    IsAbstract    bit,
    IsSealed      bit,
    BaseClassId   int
        constraint FK_SimulatedTypes_SimulatedTypes_BaseClassId
            references SimulatedTypes,
    NamespaceId   int default 0 not null
        constraint FK_SimulatedTypes_Namespaces_NamespaceId
            references Namespaces
)
go

create index IX_SimulatedTypes_BaseClassId
    on SimulatedTypes (BaseClassId)
go

create index IX_SimulatedTypes_NamespaceId
    on SimulatedTypes (NamespaceId)
go

INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (1, N'int', N'SimulatedType', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (2, N'string', N'SimulatedType', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (3, N'bool', N'SimulatedType', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (4, N'Object', N'Class', 0, 0, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (5, N'void', N'SimulatedType', null, null, null, 1);
