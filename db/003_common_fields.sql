-- Общие поля и мягкое удаление: Создан, Изменен, Удален.
-- Всем таблицам со своим Кодом, кроме журнала и токенов обновления.
-- Уникальность теперь действует только среди неудалённых записей.
-- Применяется один раз поверх 002_audit_log.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF COL_LENGTH(N'dbo.Факультеты', N'Удален') IS NOT NULL
    THROW 50005, N'Скрипт 003 уже применён.', 1;

BEGIN TRANSACTION;

------------------------------------------------------------------------------
-- 1. Колонки (у Пользователи колонка Создан уже есть)
------------------------------------------------------------------------------

DECLARE @Таблицы TABLE (Имя sysname PRIMARY KEY);
INSERT INTO @Таблицы VALUES
    (N'Аудитории'), (N'ВидыЗанятий'), (N'ВидыОбразования'),
    (N'Группы'), (N'Дисциплина'), (N'ДокументыПреподавателей'),
    (N'ДокументыСтудентов'), (N'Занятия'), (N'Кафедры'),
    (N'КонтрольныеМероприятия'), (N'Национальности'), (N'Оценки'),
    (N'Пользователи'), (N'ПользователиРоли'), (N'Посещаемость'),
    (N'Предметы'), (N'ПредметыПланов'), (N'Преподаватели'),
    (N'Разрешения'), (N'РасписаниеЗанятий'), (N'РодителиСтудентов'),
    (N'Роли'), (N'Семестры'), (N'Специальности'),
    (N'СтатусыСтудентов'), (N'Страны'), (N'Студенты'),
    (N'СтудентыГрупп'), (N'ТипыАудиторий'), (N'УчебныеГоды'),
    (N'УчебныеПланы'), (N'Факультеты'), (N'ФормыКонтроля');

DECLARE @Команды nvarchar(max) = (
    SELECT STRING_AGG(CAST(
        N'ALTER TABLE dbo.' + QUOTENAME(Имя) + N' ADD Изменен datetime2(0) NULL, '
        + N'Удален bit NOT NULL CONSTRAINT ' + QUOTENAME(N'DF_' + Имя + N'_Удален') + N' DEFAULT 0'
        + IIF(COL_LENGTH(N'dbo.' + Имя, N'Создан') IS NULL,
            N', Создан datetime2(0) NOT NULL CONSTRAINT ' + QUOTENAME(N'DF_' + Имя + N'_Создан')
            + N' DEFAULT SYSUTCDATETIME()', N'')
        + N';' AS nvarchar(max)), NCHAR(10))
    FROM @Таблицы);
EXEC sys.sp_executesql @Команды;

------------------------------------------------------------------------------
-- 2. Уникальность без учёта удалённых
------------------------------------------------------------------------------

ALTER TABLE dbo.ВидыЗанятий DROP CONSTRAINT UQ_ВидыЗанятий_Название;
ALTER TABLE dbo.ВидыОбразования DROP CONSTRAINT UQ_ВидыОбразования_Название;
ALTER TABLE dbo.Группы DROP CONSTRAINT UQ_Группы_Название;
ALTER TABLE dbo.Кафедры DROP CONSTRAINT UQ_Кафедры_Название;
ALTER TABLE dbo.Национальности DROP CONSTRAINT UQ_Национальности_Название;
ALTER TABLE dbo.Предметы DROP CONSTRAINT UQ_Предметы_Название;
ALTER TABLE dbo.Специальности DROP CONSTRAINT UQ_Специальности_Название;
ALTER TABLE dbo.СтатусыСтудентов DROP CONSTRAINT UQ_СтатусыСтудентов_Название;
ALTER TABLE dbo.Страны DROP CONSTRAINT UQ_Страны_Название;
ALTER TABLE dbo.ТипыАудиторий DROP CONSTRAINT UQ_ТипыАудиторий_Название;
ALTER TABLE dbo.УчебныеГоды DROP CONSTRAINT UQ_УчебныеГоды_Название;
ALTER TABLE dbo.Факультеты DROP CONSTRAINT UQ_Факультеты_Название;
ALTER TABLE dbo.ФормыКонтроля DROP CONSTRAINT UQ_ФормыКонтроля_Название;
ALTER TABLE dbo.Разрешения DROP CONSTRAINT UQ_Разрешения_Имя;
ALTER TABLE dbo.Роли DROP CONSTRAINT UQ_Роли_Имя;
ALTER TABLE dbo.Дисциплина DROP CONSTRAINT UQ_Дисциплина;
ALTER TABLE dbo.Занятия DROP CONSTRAINT UQ_Занятия_Расписание;
ALTER TABLE dbo.Оценки DROP CONSTRAINT UQ_Оценки;
ALTER TABLE dbo.Пользователи DROP CONSTRAINT UQ_Пользователи_Логин;
ALTER TABLE dbo.ПользователиРоли DROP CONSTRAINT UQ_ПользователиРоли;
ALTER TABLE dbo.Посещаемость DROP CONSTRAINT UQ_Посещаемость;
ALTER TABLE dbo.ПредметыПланов DROP CONSTRAINT UQ_ПредметыПланов;
ALTER TABLE dbo.РасписаниеЗанятий DROP CONSTRAINT UQ_РасписаниеЗанятий_Группа;
ALTER TABLE dbo.Семестры DROP CONSTRAINT UQ_Семестры_Год_Номер;
ALTER TABLE dbo.УчебныеПланы DROP CONSTRAINT UQ_УчебныеПланы_Специальность_Год;
DROP INDEX UX_Пользователи_КодПреподавателя ON dbo.Пользователи;
DROP INDEX UX_Пользователи_КодСтудента ON dbo.Пользователи;
DROP INDEX UX_СтудентыГрупп_Действующая ON dbo.СтудентыГрупп;

-- В EXEC: новые колонки ещё не видны остальной части этого пакета
EXEC(N'
CREATE UNIQUE INDEX UQ_ВидыЗанятий_Название ON dbo.ВидыЗанятий (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_ВидыОбразования_Название ON dbo.ВидыОбразования (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Группы_Название ON dbo.Группы (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Кафедры_Название ON dbo.Кафедры (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Национальности_Название ON dbo.Национальности (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Предметы_Название ON dbo.Предметы (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Специальности_Название ON dbo.Специальности (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_СтатусыСтудентов_Название ON dbo.СтатусыСтудентов (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Страны_Название ON dbo.Страны (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_ТипыАудиторий_Название ON dbo.ТипыАудиторий (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_УчебныеГоды_Название ON dbo.УчебныеГоды (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Факультеты_Название ON dbo.Факультеты (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_ФормыКонтроля_Название ON dbo.ФормыКонтроля (Название) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Разрешения_Имя ON dbo.Разрешения (Имя) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Роли_Имя ON dbo.Роли (Имя) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Дисциплина ON dbo.Дисциплина (КодПредмета, КодГруппы, КодСеместра, КодПреподавателя) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Занятия_Расписание ON dbo.Занятия (КодРасписания) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Оценки ON dbo.Оценки (КодМероприятия, КодСтудента, Попытка) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Пользователи_Логин ON dbo.Пользователи (Логин) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_ПользователиРоли ON dbo.ПользователиРоли (КодПользователя, КодРоли, КодФакультета) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Посещаемость ON dbo.Посещаемость (КодЗанятия, КодСтудента) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_ПредметыПланов ON dbo.ПредметыПланов (КодУчебногоПлана, КодПредмета, Семестр) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_РасписаниеЗанятий_Группа ON dbo.РасписаниеЗанятий (КодГруппы, Дата, Пара, Подгруппа) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_Семестры_Год_Номер ON dbo.Семестры (КодУчебногоГода, Номер) WHERE Удален = 0;
CREATE UNIQUE INDEX UQ_УчебныеПланы_Специальность_Год ON dbo.УчебныеПланы (КодСпециальности, ГодПоступления) WHERE Удален = 0;
CREATE UNIQUE INDEX UX_Пользователи_КодПреподавателя ON dbo.Пользователи (КодПреподавателя) WHERE КодПреподавателя IS NOT NULL AND Удален = 0;
CREATE UNIQUE INDEX UX_Пользователи_КодСтудента ON dbo.Пользователи (КодСтудента) WHERE КодСтудента IS NOT NULL AND Удален = 0;
CREATE UNIQUE INDEX UX_СтудентыГрупп_Действующая ON dbo.СтудентыГрупп (КодСтудента) WHERE ДатаОтчисления IS NULL AND Удален = 0;
');

COMMIT TRANSACTION;
GO
