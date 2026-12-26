-- Этап 8: вид занятий узнаётся по виду нагрузки, чтобы пара расписания соответствовала закреплению.
-- Применяется один раз поверх 009_curricula.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF COL_LENGTH(N'dbo.ВидыЗанятий', N'ВидНагрузки') IS NOT NULL
    THROW 50019, N'Скрипт 010 уже применён.', 1;

BEGIN TRANSACTION;

-- Пусто у видов занятий, добавленных пользователем: в расписание они не попадают
ALTER TABLE dbo.ВидыЗанятий ADD
    ВидНагрузки nvarchar(20) NULL
        CONSTRAINT CK_ВидыЗанятий_ВидНагрузки CHECK (ВидНагрузки IN (
            N'Lecture', N'Practice', N'Seminar', N'Lab', N'Consultation', N'Credit', N'Exam'));
GO

IF @@TRANCOUNT = 0 SET NOEXEC ON; -- предыдущий блок упал: дальше ничего не выполнять

CREATE UNIQUE INDEX UQ_ВидыЗанятий_ВидНагрузки
    ON dbo.ВидыЗанятий (ВидНагрузки) WHERE Удален = 0 AND ВидНагрузки IS NOT NULL;

DECLARE @Виды TABLE (Название nvarchar(50), ВидНагрузки nvarchar(20));
INSERT INTO @Виды VALUES
    (N'Лекция', N'Lecture'), (N'Практика', N'Practice'), (N'Семинар', N'Seminar'),
    (N'Лабораторная', N'Lab'), (N'Консультация', N'Consultation'),
    (N'Зачёт', N'Credit'), (N'Экзамен', N'Exam');

-- Имеющиеся виды получают пометку по названию, недостающие добавляются
UPDATE t SET ВидНагрузки = v.ВидНагрузки
FROM dbo.ВидыЗанятий t
JOIN @Виды v ON v.Название = t.Название
WHERE t.Удален = 0;

INSERT INTO dbo.ВидыЗанятий (Название, ВидНагрузки)
SELECT v.Название, v.ВидНагрузки
FROM @Виды v
WHERE NOT EXISTS (SELECT 1 FROM dbo.ВидыЗанятий t WHERE t.Удален = 0 AND t.ВидНагрузки = v.ВидНагрузки);

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
