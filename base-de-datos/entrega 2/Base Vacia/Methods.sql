create table Methods
(
    Id              int identity
        constraint PK_Methods
            primary key,
    Name            nvarchar(max)                 not null,
    IsAbstract      bit                           not null,
    IsSealed        bit                           not null,
    ReturnTypeId    int                           not null
        constraint FK_Methods_SimulatedTypes_ReturnTypeId
            references SimulatedTypes,
    AccessTypeId    int                           not null
        constraint FK_Methods_Accesses_AccessTypeId
            references Accesses,
    DeclaringTypeId int                           not null
        constraint FK_Methods_SimulatedTypes_DeclaringTypeId
            references SimulatedTypes
            on delete cascade,
    Discriminator   nvarchar(21)                  not null,
    IsStatic        bit default CONVERT([bit], 0) not null,
    IsOverride      bit default CONVERT([bit], 0) not null,
    IsVirtual       bit default CONVERT([bit], 0) not null
)
go

create index IX_Methods_AccessTypeId
    on Methods (AccessTypeId)
go

create index IX_Methods_DeclaringTypeId
    on Methods (DeclaringTypeId)
go

create index IX_Methods_ReturnTypeId
    on Methods (ReturnTypeId)
go

INSERT INTO ObjectSimulator.dbo.Methods (Id, Name, IsAbstract, IsSealed, ReturnTypeId, AccessTypeId, DeclaringTypeId, Discriminator, IsStatic, IsOverride, IsVirtual) VALUES (1, N'ToString', 0, 0, 2, 1, 4, N'CompositeMethod', 0, 0, 0);
INSERT INTO ObjectSimulator.dbo.Methods (Id, Name, IsAbstract, IsSealed, ReturnTypeId, AccessTypeId, DeclaringTypeId, Discriminator, IsStatic, IsOverride, IsVirtual) VALUES (2, N'Equals', 0, 0, 3, 1, 4, N'CompositeMethod', 0, 0, 0);
