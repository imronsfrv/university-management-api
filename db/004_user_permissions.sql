-- Этап 3: личные права пользователя в дополнение к правам его ролей.
-- Применяется один раз поверх 003_common_fields.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.ПользователиРазрешения') IS NOT NULL
    THROW 50006, N'Скрипт 004 уже применён.', 1;

BEGIN TRANSACTION;

-- Область: All - все записи, Faculty - один факультет, Own - только свои
CREATE TABLE dbo.ПользователиРазрешения (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ПользователиРазрешения PRIMARY KEY,
    КодПользователя int NOT NULL
        CONSTRAINT FK_ПользователиРазрешения_Пользователи REFERENCES dbo.Пользователи (Код),
    КодРазрешения int NOT NULL
        CONSTRAINT FK_ПользователиРазрешения_Разрешения REFERENCES dbo.Разрешения (Код),
    Область nvarchar(10) NOT NULL,
    КодФакультета int NULL
        CONSTRAINT FK_ПользователиРазрешения_Факультеты REFERENCES dbo.Факультеты (Код),
    Создан datetime2(0) NOT NULL CONSTRAINT DF_ПользователиРазрешения_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_ПользователиРазрешения_Удален DEFAULT 0,
    CONSTRAINT CK_ПользователиРазрешения_Область CHECK (Область IN (N'All', N'Faculty', N'Own')),
    -- Факультет указывается только для области Faculty, и тогда обязательно
    CONSTRAINT CK_ПользователиРазрешения_Факультет CHECK (
        (Область = N'Faculty' AND КодФакультета IS NOT NULL)
        OR (Область <> N'Faculty' AND КодФакультета IS NULL))
);

CREATE UNIQUE INDEX UQ_ПользователиРазрешения
    ON dbo.ПользователиРазрешения (КодПользователя, КодРазрешения, Область, КодФакультета)
    WHERE Удален = 0;
CREATE INDEX IX_ПользователиРазрешения_КодРазрешения ON dbo.ПользователиРазрешения (КодРазрешения);
CREATE INDEX IX_ПользователиРазрешения_КодФакультета ON dbo.ПользователиРазрешения (КодФакультета);

COMMIT TRANSACTION;
GO
