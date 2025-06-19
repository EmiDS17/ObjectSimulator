create table LocalVariables
(
    Id              int identity
        constraint PK_LocalVariables
            primary key,
    Name            nvarchar(max) not null,
    ReferenceTypeId int           not null
        constraint FK_LocalVariables_SimulatedTypes_ReferenceTypeId
            references SimulatedTypes
            on delete cascade,
    MethodId        int
        constraint FK_LocalVariables_Methods_MethodId
            references Methods,
    InstanceTypeId  int default 0 not null
        constraint FK_LocalVariables_SimulatedTypes_InstanceTypeId
            references SimulatedTypes
)
go

create index IX_LocalVariables_MethodId
    on LocalVariables (MethodId)
go

create index IX_LocalVariables_ReferenceTypeId
    on LocalVariables (ReferenceTypeId)
go

create index IX_LocalVariables_InstanceTypeId
    on LocalVariables (InstanceTypeId)
go

