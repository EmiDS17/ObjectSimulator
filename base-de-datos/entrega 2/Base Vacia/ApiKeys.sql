create table ApiKeys
(
    Id        int identity
        constraint PK_ApiKeys
            primary key,
    [Key]     uniqueidentifier not null,
    IsActive  bit              not null,
    CreatedAt datetime2        not null
)
go

INSERT INTO ObjectSimulator.dbo.ApiKeys (Id, [Key], IsActive, CreatedAt) VALUES (2, N'397C0EE5-F25D-45A0-871B-39091C798310', 1, N'2025-06-18 20:38:24.0000000');
