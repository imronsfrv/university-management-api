-- Этап 5: движение студентов (приказы), гражданство, сканы документов, ключи статусов.
-- Применяется один раз поверх 006_structure_and_public_pages.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.ДвижениеСтудентов') IS NOT NULL
    THROW 50011, N'Скрипт 007 уже применён.', 1;

-- Форма обучения удаляется, а прежним студентам нечем заполнить историю приказов
IF EXISTS (SELECT 1 FROM dbo.Студенты)
    THROW 50012, N'Таблица студентов не пустая: нужен перенос данных.', 1;

BEGIN TRANSACTION;

------------------------------------------------------------------------------
-- 1. Новая таблица: одна строка - один приказ
------------------------------------------------------------------------------

-- Вид: Enrolled - зачисление, Transferred - перевод, AcademicLeave - академический отпуск,
-- ReturnedFromLeave - выход из отпуска, Expelled - отчисление, Reinstated - восстановление,
-- Graduated - выпуск. КодГруппы - группа после приказа (при отчислении и выпуске - покинутая).
CREATE TABLE dbo.ДвижениеСтудентов (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ДвижениеСтудентов PRIMARY KEY,
    КодСтудента int NOT NULL
        CONSTRAINT FK_ДвижениеСтудентов_Студенты REFERENCES dbo.Студенты (Код),
    Вид nvarchar(20) NOT NULL,
    НомерПриказа nvarchar(50) NOT NULL,
    Дата date NOT NULL,
    Причина nvarchar(500) NULL,
    КодГруппы int NOT NULL
        CONSTRAINT FK_ДвижениеСтудентов_Группы REFERENCES dbo.Группы (Код),
    КодПредыдущейГруппы int NULL
        CONSTRAINT FK_ДвижениеСтудентов_ПредыдущиеГруппы REFERENCES dbo.Группы (Код),
    Создан datetime2(0) NOT NULL CONSTRAINT DF_ДвижениеСтудентов_Создан DEFAULT SYSUTCDATETIME(),
    Изменен datetime2(0) NULL,
    Удален bit NOT NULL CONSTRAINT DF_ДвижениеСтудентов_Удален DEFAULT 0,
    CONSTRAINT CK_ДвижениеСтудентов_Вид CHECK (Вид IN (
        N'Enrolled', N'Transferred', N'AcademicLeave', N'ReturnedFromLeave',
        N'Expelled', N'Reinstated', N'Graduated')),
    CONSTRAINT CK_ДвижениеСтудентов_ПредыдущаяГруппа CHECK (
        (Вид = N'Transferred' AND КодПредыдущейГруппы IS NOT NULL)
        OR (Вид <> N'Transferred' AND КодПредыдущейГруппы IS NULL))
);

------------------------------------------------------------------------------
-- 2. Изменения существующих таблиц
------------------------------------------------------------------------------

-- Форма обучения берётся из группы, чтобы значения не расходились
ALTER TABLE dbo.Студенты DROP COLUMN ФормаОбучения;

ALTER TABLE dbo.Студенты ADD
    КодСтраныГражданства int NULL
        CONSTRAINT FK_Студенты_СтраныГражданства REFERENCES dbo.Страны (Код);

ALTER TABLE dbo.Студенты ADD CONSTRAINT CK_Студенты_Пол CHECK (Пол IN (N'Male', N'Female'));

-- Один скан на документ
ALTER TABLE dbo.ДокументыСтудентов ADD
    ИмяФайла nvarchar(255) NULL,
    ТипФайла nvarchar(100) NULL,
    Размер int NULL,
    Содержимое varbinary(max) NULL;

-- По ключу программа узнаёт статус; название показывается людям
ALTER TABLE dbo.СтатусыСтудентов ADD Ключ nvarchar(20) NULL;
GO

IF @@TRANCOUNT = 0 SET NOEXEC ON; -- предыдущий блок упал: дальше ничего не выполнять

UPDATE dbo.СтатусыСтудентов
SET Ключ = CASE Название
    WHEN N'Обучается' THEN N'Studying'
    WHEN N'Академический отпуск' THEN N'AcademicLeave'
    WHEN N'Отчислен' THEN N'Expelled'
    WHEN N'Выпускник' THEN N'Graduated'
END;

IF EXISTS (SELECT 1 FROM dbo.СтатусыСтудентов WHERE Ключ IS NULL)
    THROW 50013, N'Есть статус студента с незнакомым названием.', 1;

ALTER TABLE dbo.СтатусыСтудентов ALTER COLUMN Ключ nvarchar(20) NOT NULL;

ALTER TABLE dbo.ДокументыСтудентов ADD CONSTRAINT CK_ДокументыСтудентов_Файл CHECK (
    (ИмяФайла IS NULL AND ТипФайла IS NULL AND Размер IS NULL AND Содержимое IS NULL)
    OR (ИмяФайла IS NOT NULL AND ТипФайла IS NOT NULL AND Размер > 0 AND Содержимое IS NOT NULL));
GO

IF @@TRANCOUNT = 0 SET NOEXEC ON;

------------------------------------------------------------------------------
-- 3. Уникальность и индексы
------------------------------------------------------------------------------

CREATE UNIQUE INDEX UQ_СтатусыСтудентов_Ключ ON dbo.СтатусыСтудентов (Ключ) WHERE Удален = 0;

CREATE INDEX IX_Студенты_КодСтраныГражданства ON dbo.Студенты (КодСтраныГражданства);
CREATE INDEX IX_ДвижениеСтудентов_КодСтудента ON dbo.ДвижениеСтудентов (КодСтудента);
CREATE INDEX IX_ДвижениеСтудентов_КодГруппы ON dbo.ДвижениеСтудентов (КодГруппы);
CREATE INDEX IX_ДвижениеСтудентов_КодПредыдущейГруппы ON dbo.ДвижениеСтудентов (КодПредыдущейГруппы);

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
