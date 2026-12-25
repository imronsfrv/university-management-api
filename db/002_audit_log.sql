-- Этап 2: журнал изменений из двух таблиц.
-- ЖурналИзменений - одна запись на сохранение (кто, когда, откуда),
-- ЗаписиЖурнала - изменённые в нём объекты.
-- Применяется один раз поверх 001_stage1_schema.sql (журнал должен быть пустым).
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.ЗаписиЖурнала') IS NOT NULL
    THROW 50003, N'Скрипт 002 уже применён.', 1;

IF EXISTS (SELECT 1 FROM dbo.ЖурналИзменений)
    THROW 50004, N'Журнал не пустой: нужен перенос данных.', 1;

BEGIN TRANSACTION;

DROP TABLE dbo.ЖурналИзменений;

CREATE TABLE dbo.ЖурналИзменений (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ЖурналИзменений PRIMARY KEY,
    Дата datetime2(3) NOT NULL CONSTRAINT DF_ЖурналИзменений_Дата DEFAULT SYSUTCDATETIME(),
    КодПользователя int NULL CONSTRAINT FK_ЖурналИзменений_Пользователи REFERENCES dbo.Пользователи (Код),
    IPАдрес nvarchar(45) NULL
);

-- Операция: 1 - добавление, 2 - изменение, 3 - удаление (и отключение)
-- Сущность - имя класса в API (User, UserRole); КодСущности пуст у составных ключей
-- КодЦелевогоПользователя - чью учётную запись изменили
-- Изменения - JSON: [{"name": "...", "oldValue": ..., "newValue": ...}]
CREATE TABLE dbo.ЗаписиЖурнала (
    Код bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_ЗаписиЖурнала PRIMARY KEY,
    КодЖурнала int NOT NULL CONSTRAINT FK_ЗаписиЖурнала_ЖурналИзменений REFERENCES dbo.ЖурналИзменений (Код),
    Операция tinyint NOT NULL,
    Сущность nvarchar(128) NOT NULL,
    КодСущности int NULL,
    КодЦелевогоПользователя int NULL CONSTRAINT FK_ЗаписиЖурнала_Пользователи REFERENCES dbo.Пользователи (Код),
    Изменения nvarchar(max) NOT NULL,
    CONSTRAINT CK_ЗаписиЖурнала_Операция CHECK (Операция IN (1, 2, 3)),
    CONSTRAINT CK_ЗаписиЖурнала_Изменения CHECK (ISJSON(Изменения) = 1)
);

CREATE INDEX IX_ЖурналИзменений_Пользователь ON dbo.ЖурналИзменений (КодПользователя, Дата);
CREATE INDEX IX_ЖурналИзменений_Дата ON dbo.ЖурналИзменений (Дата);
CREATE INDEX IX_ЗаписиЖурнала_КодЖурнала ON dbo.ЗаписиЖурнала (КодЖурнала);
CREATE INDEX IX_ЗаписиЖурнала_Сущность ON dbo.ЗаписиЖурнала (Сущность, КодСущности);
CREATE INDEX IX_ЗаписиЖурнала_КодЦелевогоПользователя ON dbo.ЗаписиЖурнала (КодЦелевогоПользователя);

COMMIT TRANSACTION;
GO
