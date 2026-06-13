USE master;
GO
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ICADTarefasDB')
    CREATE DATABASE ICADTarefasDB;
GO
USE ICADTarefasDB;
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
    CREATE TABLE Users (
        Id       INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50)  NOT NULL UNIQUE,
        Password NVARCHAR(255) NOT NULL,
        FullName NVARCHAR(100) NOT NULL
    );
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tasks' AND xtype='U')
    CREATE TABLE Tasks (
        Id                INT           IDENTITY(1,1) PRIMARY KEY,
        Title             NVARCHAR(200) NOT NULL,
        Description       NVARCHAR(MAX) NULL,
        DueDate           DATETIME2     NOT NULL,
        ResponsibleUserId INT           NOT NULL REFERENCES Users(Id),
        Difficulty        NVARCHAR(20)  NOT NULL DEFAULT 'Médio',
        IsCompleted       BIT           NOT NULL DEFAULT 0
    );
GO
PRINT 'Banco ICADTarefasDB pronto. Execute a API para criar o usuário admin automaticamente.';
GO
