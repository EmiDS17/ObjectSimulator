create table SimulatedAttributes
(
    Id              int identity
        constraint PK_SimulatedAttributes
            primary key,
    Name            nvarchar(max)                 not null,
    ReferenceTypeId int                           not null
        constraint FK_SimulatedAttributes_SimulatedTypes_ReferenceTypeId
            references SimulatedTypes
            on delete cascade,
    AccessTypeId    int                           not null
        constraint FK_SimulatedAttributes_Accesses_AccessTypeId
            references Accesses
            on delete cascade,
    ClassId         int
        constraint FK_SimulatedAttributes_SimulatedTypes_ClassId
            references SimulatedTypes,
    InstanceTypeId  int default 0                 not null
        constraint FK_SimulatedAttributes_SimulatedTypes_InstanceTypeId
            references SimulatedTypes,
    IsStatic        bit default CONVERT([bit], 0) not null
)
go

create index IX_SimulatedAttributes_AccessTypeId
    on SimulatedAttributes (AccessTypeId)
go

create index IX_SimulatedAttributes_ClassId
    on SimulatedAttributes (ClassId)
go

create index IX_SimulatedAttributes_ReferenceTypeId
    on SimulatedAttributes (ReferenceTypeId)
go

create index IX_SimulatedAttributes_InstanceTypeId
    on SimulatedAttributes (InstanceTypeId)
go

