create table Accesses
(
    Id   int identity
        constraint PK_Accesses
            primary key,
    Name nvarchar(max) not null
)
go

INSERT INTO ObjectSimulator.dbo.Accesses (Id, Name) VALUES (1, N'public');
INSERT INTO ObjectSimulator.dbo.Accesses (Id, Name) VALUES (2, N'private');
INSERT INTO ObjectSimulator.dbo.Accesses (Id, Name) VALUES (3, N'protected');
