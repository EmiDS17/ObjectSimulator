create table ClassInterface
(
    ClassId      int not null
        constraint FK_ClassInterface_SimulatedTypes_ClassId
            references SimulatedTypes,
    InterfacesId int not null
        constraint FK_ClassInterface_SimulatedTypes_InterfacesId
            references SimulatedTypes
            on delete cascade,
    constraint PK_ClassInterface
        primary key (ClassId, InterfacesId)
)
go

create index IX_ClassInterface_InterfacesId
    on ClassInterface (InterfacesId)
go

