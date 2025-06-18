create table Namespaces
(
    Id       int identity
        constraint PK_Namespaces
            primary key,
    Name     nvarchar(max) not null,
    ParentId int
        constraint FK_Namespaces_Namespaces_ParentId
            references Namespaces
)
go

create index IX_Namespaces_ParentId
    on Namespaces (ParentId)
go

INSERT INTO ObjectSimulator.dbo.Namespaces (Id, Name, ParentId) VALUES (1, N'System', null);
