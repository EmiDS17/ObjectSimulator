-- Creates new empty DB

CREATE DATABASE [ObjectSimulator];
GO

IF SERVERPROPERTY('EngineEdition') <> 5
BEGIN
    ALTER DATABASE [ObjectSimulator] SET READ_COMMITTED_SNAPSHOT ON;
END;
GO