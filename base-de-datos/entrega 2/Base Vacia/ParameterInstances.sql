create table ParameterInstances
(
    Id                int identity
        constraint PK_ParameterInstances
            primary key,
    ParameterName     nvarchar(max) not null,
    InstanceTypeId    int           not null
        constraint FK_ParameterInstances_SimulatedTypes_InstanceTypeId
            references SimulatedTypes,
    InnerMethodLinkId int
        constraint FK_ParameterInstances_InnerMethodLink_InnerMethodLinkId
            references InnerMethodLink
            on delete cascade
)
go

create index IX_ParameterInstances_InnerMethodLinkId
    on ParameterInstances (InnerMethodLinkId)
go

create index IX_ParameterInstances_InstanceTypeId
    on ParameterInstances (InstanceTypeId)
go

