create table Parameters
(
    Id              int identity
        constraint PK_Parameters
            primary key,
    Name            nvarchar(max) not null,
    ReferenceTypeId int           not null
        constraint FK_Parameters_SimulatedTypes_ReferenceTypeId
            references SimulatedTypes
            on delete cascade,
    MethodId        int
        constraint FK_Parameters_Methods_MethodId
            references Methods
)
go

create index IX_Parameters_MethodId
    on Parameters (MethodId)
go

create index IX_Parameters_ReferenceTypeId
    on Parameters (ReferenceTypeId)
go

