-- Этап 6: должности, ставка и специализация преподавателей, сканы их документов, права.
-- Применяется один раз поверх 007_students.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.Должности') IS NOT NULL
    THROW 50014, N'Скрипт 008 уже применён.', 1;

-- Старая должность удаляется, а прежним преподавателям нечем заполнить новую и ставку
IF EXISTS (SELECT 1 FROM dbo.Преподаватели)
    THROW 50015, N'Таблица преподавателей не пустая: нужен перенос данных.', 1;

BEGIN TRANSACTION;

------------------------------------------------------------------------------
-- 1. Справочник должностей
------------------------------------------------------------------------------

CREATE TABLE dbo.Должности (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Должности PRIMARY KEY,
    Название nvarchar(100) NOT NULL,
    Создан datetime2(0) NOT NULL CONSTRAINT DF_Должности_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_Должности_Удален DEFAULT 0
);

CREATE UNIQUE INDEX UQ_Должности_Название ON dbo.Должности (Название) WHERE Удален = 0;

INSERT INTO dbo.Должности (Название) VALUES
    (N'Ассистент'),
    (N'Старший преподаватель'),
    (N'Доцент'),
    (N'Профессор'),
    (N'Заведующий кафедрой');

------------------------------------------------------------------------------
-- 2. Изменения существующих таблиц
------------------------------------------------------------------------------

ALTER TABLE dbo.Преподаватели DROP COLUMN Должность;

-- Ставка: 1.00 - полная, 0.50 - половина; с совмещением не больше полутора
ALTER TABLE dbo.Преподаватели ADD
    КодДолжности int NOT NULL
        CONSTRAINT FK_Преподаватели_Должности REFERENCES dbo.Должности (Код),
    Ставка decimal(3,2) NOT NULL
        CONSTRAINT CK_Преподаватели_Ставка CHECK (Ставка > 0 AND Ставка <= 1.5),
    Специализация nvarchar(250) NULL;

ALTER TABLE dbo.Преподаватели ADD CONSTRAINT CK_Преподаватели_Пол CHECK (Пол IN (N'Male', N'Female'));

-- Один скан на документ, как у студентов
ALTER TABLE dbo.ДокументыПреподавателей ADD
    ИмяФайла nvarchar(255) NULL,
    ТипФайла nvarchar(100) NULL,
    Размер int NULL,
    Содержимое varbinary(max) NULL;
GO

IF @@TRANCOUNT = 0 SET NOEXEC ON; -- предыдущий блок упал: дальше ничего не выполнять

ALTER TABLE dbo.ДокументыПреподавателей ADD CONSTRAINT CK_ДокументыПреподавателей_Файл CHECK (
    (ИмяФайла IS NULL AND ТипФайла IS NULL AND Размер IS NULL AND Содержимое IS NULL)
    OR (ИмяФайла IS NOT NULL AND ТипФайла IS NOT NULL AND Размер > 0 AND Содержимое IS NOT NULL));

CREATE INDEX IX_Преподаватели_КодДолжности ON dbo.Преподаватели (КодДолжности);

------------------------------------------------------------------------------
-- 3. Права
------------------------------------------------------------------------------

-- Учебный отдел ведёт преподавателей, преподаватель видит свою карточку и документы
DECLARE @Права TABLE (Роль nvarchar(50), Разрешение nvarchar(100), Область nvarchar(10));
INSERT INTO @Права VALUES
    (N'AcademicOffice', N'teachers.manage', N'All'),
    (N'AcademicOffice', N'teachers.documents.read', N'All'),
    (N'AcademicOffice', N'teachers.documents.manage', N'All'),
    (N'Teacher', N'teachers.read', N'Own'),
    (N'Teacher', N'teachers.documents.read', N'Own');

INSERT INTO dbo.РолиРазрешения (КодРоли, КодРазрешения, Область)
SELECT r.Код, p.Код, x.Область
FROM @Права x
JOIN dbo.Роли r ON r.Имя = x.Роль
JOIN dbo.Разрешения p ON p.Имя = x.Разрешение;

-- Опечатка в имени роли или разрешения отбросила бы строку в JOIN
IF @@ROWCOUNT <> (SELECT COUNT(*) FROM @Права)
    THROW 50016, N'Не все права из списка сопоставились.', 1;

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
