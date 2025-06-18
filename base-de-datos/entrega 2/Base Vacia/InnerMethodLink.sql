create table InnerMethodLink
(
    Id            int identity
        constraint PK_InnerMethodLink
            primary key,
    Source        nvarchar(max) not null,
    InnerMethodId int           not null
        constraint FK_InnerMethodLink_Methods_InnerMethodId
            references Methods,
    MethodId      int
        constraint FK_InnerMethodLink_Methods_MethodId
            references Methods
)
go

create index IX_InnerMethodLink_InnerMethodId
    on InnerMethodLink (InnerMethodId)
go

create index IX_InnerMethodLink_MethodId
    on InnerMethodLink (MethodId)
go

