-- Этап 9: кто из студентов ходит на занятия подгруппы. Подгруппы по разным предметам могут
-- различаться, поэтому студент связывается с закреплением (Дисциплина), а не получает один номер.
-- Применяется один раз поверх 010_lesson_type_load.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.СтудентыПодгрупп') IS NOT NULL
    THROW 50020, N'Скрипт 011 уже применён.', 1;

BEGIN TRANSACTION;

-- Номер подгруппы, предмет, вид занятий, семестр и группа берутся из закрепления
CREATE TABLE dbo.СтудентыПодгрупп (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_СтудентыПодгрупп PRIMARY KEY,
    КодСтудента int NOT NULL
        CONSTRAINT FK_СтудентыПодгрупп_Студенты REFERENCES dbo.Студенты (Код),
    КодДисциплины int NOT NULL
        CONSTRAINT FK_СтудентыПодгрупп_Дисциплина REFERENCES dbo.Дисциплина (Код),
    Создан datetime2(0) NOT NULL CONSTRAINT DF_СтудентыПодгрупп_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_СтудентыПодгрупп_Удален DEFAULT 0
);

CREATE UNIQUE INDEX UQ_СтудентыПодгрупп
    ON dbo.СтудентыПодгрупп (КодДисциплины, КодСтудента) WHERE Удален = 0;

CREATE INDEX IX_СтудентыПодгрупп_КодСтудента ON dbo.СтудентыПодгрупп (КодСтудента);

COMMIT TRANSACTION;
GO
