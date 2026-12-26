-- Этап 4: корпуса, недостающие поля структуры, расписание звонков, объявления и нормативные документы.
-- Применяется один раз поверх 005_super_admin.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.Корпуса') IS NOT NULL
    THROW 50008, N'Скрипт 006 уже применён.', 1;

-- Новые обязательные поля нечем заполнить у уже существующих строк
IF EXISTS (SELECT 1 FROM dbo.Аудитории)
    OR EXISTS (SELECT 1 FROM dbo.Специальности)
    OR EXISTS (SELECT 1 FROM dbo.Группы)
    THROW 50009, N'Таблицы не пустые: нужен перенос данных.', 1;

BEGIN TRANSACTION;

------------------------------------------------------------------------------
-- 1. Новые таблицы
------------------------------------------------------------------------------

CREATE TABLE dbo.Корпуса (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Корпуса PRIMARY KEY,
    Название nvarchar(100) NOT NULL,
    Адрес nvarchar(300) NULL,
    Создан datetime2(0) NOT NULL CONSTRAINT DF_Корпуса_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_Корпуса_Удален DEFAULT 0
);

-- Одно расписание звонков на весь университет
CREATE TABLE dbo.РасписаниеЗвонков (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_РасписаниеЗвонков PRIMARY KEY,
    Пара tinyint NOT NULL,
    ВремяНачала time(0) NOT NULL,
    ВремяОкончания time(0) NOT NULL,
    Создан datetime2(0) NOT NULL CONSTRAINT DF_РасписаниеЗвонков_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_РасписаниеЗвонков_Удален DEFAULT 0,
    CONSTRAINT CK_РасписаниеЗвонков_Пара CHECK (Пара BETWEEN 1 AND 8),
    CONSTRAINT CK_РасписаниеЗвонков_Время CHECK (ВремяОкончания > ВремяНачала)
);

CREATE TABLE dbo.Объявления (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Объявления PRIMARY KEY,
    Заголовок nvarchar(200) NOT NULL,
    Текст nvarchar(max) NOT NULL,
    Создан datetime2(0) NOT NULL CONSTRAINT DF_Объявления_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_Объявления_Удален DEFAULT 0
);

CREATE TABLE dbo.НормативныеДокументы (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_НормативныеДокументы PRIMARY KEY,
    Название nvarchar(200) NOT NULL,
    Описание nvarchar(1000) NULL,
    ИмяФайла nvarchar(255) NOT NULL,
    ТипФайла nvarchar(100) NOT NULL,
    Размер int NOT NULL,
    Содержимое varbinary(max) NOT NULL,
    Создан datetime2(0) NOT NULL CONSTRAINT DF_НормативныеДокументы_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_НормативныеДокументы_Удален DEFAULT 0,
    CONSTRAINT CK_НормативныеДокументы_Размер CHECK (Размер > 0)
);

------------------------------------------------------------------------------
-- 2. Новые поля
------------------------------------------------------------------------------

ALTER TABLE dbo.Аудитории ADD
    КодКорпуса int NOT NULL CONSTRAINT FK_Аудитории_Корпуса REFERENCES dbo.Корпуса (Код),
    Этаж smallint NULL,
    Вместимость smallint NULL CONSTRAINT CK_Аудитории_Вместимость CHECK (Вместимость > 0),
    Оснащение nvarchar(500) NULL;

ALTER TABLE dbo.Специальности ADD Шифр nvarchar(20) NOT NULL;

-- ФормаОбучения: FullTime - очная, Mixed - очно-заочная, Extramural - заочная
ALTER TABLE dbo.Группы ADD
    КодВидаОбразования int NOT NULL
        CONSTRAINT FK_Группы_ВидыОбразования REFERENCES dbo.ВидыОбразования (Код),
    ФормаОбучения nvarchar(20) NOT NULL
        CONSTRAINT CK_Группы_ФормаОбучения CHECK (ФормаОбучения IN (N'FullTime', N'Mixed', N'Extramural'));
GO

IF @@TRANCOUNT = 0 SET NOEXEC ON; -- предыдущий блок упал: дальше ничего не выполнять

------------------------------------------------------------------------------
-- 3. Уникальность и индексы
------------------------------------------------------------------------------

-- Бакалавриат и магистратура часто называются одинаково, различает их шифр
DROP INDEX UQ_Специальности_Название ON dbo.Специальности;
CREATE UNIQUE INDEX UQ_Специальности_Шифр ON dbo.Специальности (Шифр) WHERE Удален = 0;

CREATE UNIQUE INDEX UQ_Корпуса_Название ON dbo.Корпуса (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Аудитории_Корпус_Номер ON dbo.Аудитории (КодКорпуса, Номер) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_РасписаниеЗвонков_Пара ON dbo.РасписаниеЗвонков (Пара) WHERE Удален = 0;

CREATE INDEX IX_Аудитории_КодКорпуса ON dbo.Аудитории (КодКорпуса);
CREATE INDEX IX_Группы_КодВидаОбразования ON dbo.Группы (КодВидаОбразования);

------------------------------------------------------------------------------
-- 4. Данные: виды образования и права
------------------------------------------------------------------------------

INSERT INTO dbo.ВидыОбразования (Название)
SELECT v.Название
FROM (VALUES (N'Бакалавриат'), (N'Специалитет'), (N'Магистратура')) AS v (Название)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ВидыОбразования e WHERE e.Название = v.Название AND e.Удален = 0);

INSERT INTO dbo.Разрешения (Имя, Описание)
VALUES (N'announcements.manage', N'Публикация объявлений и нормативных документов');

DECLARE @Права TABLE (Роль nvarchar(50), Разрешение nvarchar(100), Область nvarchar(10));
INSERT INTO @Права VALUES
    (N'Admin', N'announcements.manage', N'All'),
    (N'AcademicOffice', N'announcements.manage', N'All'),
    (N'Student', N'structure.read', N'All');

INSERT INTO dbo.РолиРазрешения (КодРоли, КодРазрешения, Область)
SELECT r.Код, p.Код, m.Область
FROM @Права m
JOIN dbo.Роли r ON r.Имя = m.Роль AND r.Удален = 0
JOIN dbo.Разрешения p ON p.Имя = m.Разрешение AND p.Удален = 0;

-- Опечатка в имени роли или разрешения отбросила бы строку в JOIN
IF @@ROWCOUNT <> (SELECT COUNT(*) FROM @Права)
    THROW 50010, N'Не все права из списка сопоставились.', 1;

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
