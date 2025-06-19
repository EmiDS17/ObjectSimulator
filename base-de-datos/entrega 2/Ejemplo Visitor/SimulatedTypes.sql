INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (1, N'int', N'SimulatedType', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (2, N'string', N'SimulatedType', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (3, N'bool', N'SimulatedType', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (4, N'Object', N'Class', 0, 0, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (5, N'void', N'SimulatedType', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (6, N'Concrete Element', N'Class', 0, 0, 4, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (7, N'Visitor', N'Interface', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (8, N'Element', N'Interface', null, null, null, 1);
INSERT INTO ObjectSimulator.dbo.SimulatedTypes (Id, Name, Discriminator, IsAbstract, IsSealed, BaseClassId, NamespaceId) VALUES (9, N'Concrete Visitor', N'Class', 0, 0, 4, 1);
