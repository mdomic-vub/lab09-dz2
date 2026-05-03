IF OBJECT_ID('dbo.Notes', 'U') IS NOT NULL
    DROP TABLE dbo.Notes;
GO

CREATE TABLE dbo.Notes (
    Id      INT           NOT NULL PRIMARY KEY IDENTITY(1,1),
    Name    VARCHAR(50)   NOT NULL,
    Content VARCHAR(200)  NOT NULL DEFAULT ''
);
GO
