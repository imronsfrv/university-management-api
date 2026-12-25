-- Этап 1: структура университета, учебный процесс, пользователи, права, журнал изменений.
-- Применяется один раз поверх 000_initial_schema.sql (таблицы должны быть пустыми).
-- Каскадных удалений нет намеренно: они проходят мимо журнала изменений.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.Пользователи') IS NOT NULL
    THROW 50001, N'Скрипт 001 уже применён.', 1;

IF EXISTS (SELECT 1 FROM dbo.Предметы)
    OR EXISTS (SELECT 1 FROM dbo.Дисциплина)
    OR EXISTS (SELECT 1 FROM dbo.Преподаватели)
    OR EXISTS (SELECT 1 FROM dbo.Студенты)
    OR EXISTS (SELECT 1 FROM dbo.Аудитории)
    OR EXISTS (SELECT 1 FROM dbo.Специальности)
    OR EXISTS (SELECT 1 FROM dbo.ФормыКонтроля)
    THROW 50002, N'Таблицы не пустые: нужен перенос данных.', 1;

BEGIN TRANSACTION;

------------------------------------------------------------------------------
-- 1. Изменения существующих таблиц
------------------------------------------------------------------------------

EXEC sp_rename N'dbo.Студенты.КодНациональсти', N'КодНациональности', N'COLUMN';

-- Часы и форма контроля переезжают в ПредметыПланов
ALTER TABLE dbo.Предметы DROP COLUMN
    Лекции, Практическое, Семинары, Лабораторные, Зачет,
    Консультация, Экзамен, Рейтинг, ДругиеРаботы, Курсовые;
ALTER TABLE dbo.Дисциплина DROP COLUMN КодФормыКонтроля;

------------------------------------------------------------------------------
-- 2. Структура университета и учебный календарь
------------------------------------------------------------------------------

CREATE TABLE dbo.Факультеты (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Факультеты PRIMARY KEY,
    Название nvarchar(200) NOT NULL CONSTRAINT UQ_Факультеты_Название UNIQUE
);

CREATE TABLE dbo.Кафедры (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Кафедры PRIMARY KEY,
    Название nvarchar(200) NOT NULL CONSTRAINT UQ_Кафедры_Название UNIQUE,
    КодФакультета int NOT NULL CONSTRAINT FK_Кафедры_Факультеты REFERENCES dbo.Факультеты (Код)
);

CREATE TABLE dbo.УчебныеГоды (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_УчебныеГоды PRIMARY KEY,
    Название nvarchar(20) NOT NULL CONSTRAINT UQ_УчебныеГоды_Название UNIQUE,
    ДатаНачала date NOT NULL,
    ДатаОкончания date NOT NULL,
    CONSTRAINT CK_УчебныеГоды_Даты CHECK (ДатаОкончания > ДатаНачала)
);

CREATE TABLE dbo.Семестры (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Семестры PRIMARY KEY,
    КодУчебногоГода int NOT NULL CONSTRAINT FK_Семестры_УчебныеГоды REFERENCES dbo.УчебныеГоды (Код),
    Номер tinyint NOT NULL,
    ДатаНачала date NOT NULL,
    ДатаОкончания date NOT NULL,
    CONSTRAINT UQ_Семестры_Год_Номер UNIQUE (КодУчебногоГода, Номер),
    CONSTRAINT CK_Семестры_Номер CHECK (Номер IN (1, 2)),
    CONSTRAINT CK_Семестры_Даты CHECK (ДатаОкончания > ДатаНачала)
);

------------------------------------------------------------------------------
-- 3. Учебные планы
------------------------------------------------------------------------------

-- План действует для набора: специальность + год поступления
CREATE TABLE dbo.УчебныеПланы (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_УчебныеПланы PRIMARY KEY,
    Название nvarchar(200) NOT NULL,
    КодСпециальности int NOT NULL CONSTRAINT FK_УчебныеПланы_Специальности REFERENCES dbo.Специальности (Код),
    ГодПоступления smallint NOT NULL,
    CONSTRAINT UQ_УчебныеПланы_Специальность_Год UNIQUE (КодСпециальности, ГодПоступления)
);

CREATE TABLE dbo.ПредметыПланов (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ПредметыПланов PRIMARY KEY,
    КодУчебногоПлана int NOT NULL CONSTRAINT FK_ПредметыПланов_УчебныеПланы REFERENCES dbo.УчебныеПланы (Код),
    КодПредмета int NOT NULL CONSTRAINT FK_ПредметыПланов_Предметы REFERENCES dbo.Предметы (Код),
    Семестр tinyint NOT NULL,
    КодФормыКонтроля int NOT NULL CONSTRAINT FK_ПредметыПланов_ФормыКонтроля REFERENCES dbo.ФормыКонтроля (Код),
    Лекции smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Лекции DEFAULT 0,
    Практическое smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Практическое DEFAULT 0,
    Семинары smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Семинары DEFAULT 0,
    Лабораторные smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Лабораторные DEFAULT 0,
    Зачет smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Зачет DEFAULT 0,
    Консультация smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Консультация DEFAULT 0,
    Экзамен smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Экзамен DEFAULT 0,
    Рейтинг smallint NOT NULL CONSTRAINT DF_ПредметыПланов_Рейтинг DEFAULT 0,
    ДругиеРаботы smallint NOT NULL CONSTRAINT DF_ПредметыПланов_ДругиеРаботы DEFAULT 0,
    Курсовые bit NOT NULL CONSTRAINT DF_ПредметыПланов_Курсовые DEFAULT 0,
    CONSTRAINT UQ_ПредметыПланов UNIQUE (КодУчебногоПлана, КодПредмета, Семестр),
    CONSTRAINT CK_ПредметыПланов_Семестр CHECK (Семестр BETWEEN 1 AND 12),
    CONSTRAINT CK_ПредметыПланов_Часы CHECK (
        Лекции >= 0 AND Практическое >= 0 AND Семинары >= 0 AND Лабораторные >= 0 AND Зачет >= 0
        AND Консультация >= 0 AND Экзамен >= 0 AND Рейтинг >= 0 AND ДругиеРаботы >= 0)
);

------------------------------------------------------------------------------
-- 4. Занятия, посещаемость, оценки
------------------------------------------------------------------------------

-- Фактически проведённое занятие по строке расписания
CREATE TABLE dbo.Занятия (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Занятия PRIMARY KEY,
    КодРасписания int NOT NULL CONSTRAINT FK_Занятия_Расписание REFERENCES dbo.РасписаниеЗанятий (Код),
    КодПреподавателя int NOT NULL CONSTRAINT FK_Занятия_Преподаватели REFERENCES dbo.Преподаватели (Код),
    Тема nvarchar(300) NULL,
    CONSTRAINT UQ_Занятия_Расписание UNIQUE (КодРасписания)
);

CREATE TABLE dbo.Посещаемость (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Посещаемость PRIMARY KEY,
    КодЗанятия int NOT NULL CONSTRAINT FK_Посещаемость_Занятия REFERENCES dbo.Занятия (Код),
    КодСтудента int NOT NULL CONSTRAINT FK_Посещаемость_Студенты REFERENCES dbo.Студенты (Код),
    Статус nvarchar(10) NOT NULL,
    Причина nvarchar(250) NULL,
    CONSTRAINT UQ_Посещаемость UNIQUE (КодЗанятия, КодСтудента),
    CONSTRAINT CK_Посещаемость_Статус CHECK (Статус IN (N'Present', N'Absent', N'Late', N'Excused'))
);

CREATE TABLE dbo.КонтрольныеМероприятия (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_КонтрольныеМероприятия PRIMARY KEY,
    КодДисциплины int NOT NULL CONSTRAINT FK_КонтрольныеМероприятия_Дисциплина REFERENCES dbo.Дисциплина (Код),
    КодФормыКонтроля int NOT NULL CONSTRAINT FK_КонтрольныеМероприятия_ФормыКонтроля REFERENCES dbo.ФормыКонтроля (Код),
    Название nvarchar(200) NOT NULL,
    Дата date NULL
);

-- Заполнено ровно одно: Оценка (2-5), Зачтено или Неявка. Пересдача - новая Попытка.
CREATE TABLE dbo.Оценки (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Оценки PRIMARY KEY,
    КодМероприятия int NOT NULL CONSTRAINT FK_Оценки_КонтрольныеМероприятия REFERENCES dbo.КонтрольныеМероприятия (Код),
    КодСтудента int NOT NULL CONSTRAINT FK_Оценки_Студенты REFERENCES dbo.Студенты (Код),
    Попытка tinyint NOT NULL CONSTRAINT DF_Оценки_Попытка DEFAULT 1,
    Оценка tinyint NULL,
    Зачтено bit NULL,
    Неявка bit NOT NULL CONSTRAINT DF_Оценки_Неявка DEFAULT 0,
    КодПреподавателя int NOT NULL CONSTRAINT FK_Оценки_Преподаватели REFERENCES dbo.Преподаватели (Код),
    ДатаВыставления date NOT NULL,
    CONSTRAINT UQ_Оценки UNIQUE (КодМероприятия, КодСтудента, Попытка),
    CONSTRAINT CK_Оценки_Попытка CHECK (Попытка >= 1),
    CONSTRAINT CK_Оценки_Оценка CHECK (Оценка BETWEEN 2 AND 5),
    CONSTRAINT CK_Оценки_Результат CHECK (
        IIF(Оценка IS NULL, 0, 1) + IIF(Зачтено IS NULL, 0, 1) + CAST(Неявка AS int) = 1)
);

CREATE TABLE dbo.СтатусыСтудентов (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_СтатусыСтудентов PRIMARY KEY,
    Название nvarchar(50) NOT NULL CONSTRAINT UQ_СтатусыСтудентов_Название UNIQUE
);

------------------------------------------------------------------------------
-- 5. Пользователи, роли, разрешения
------------------------------------------------------------------------------

CREATE TABLE dbo.Пользователи (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Пользователи PRIMARY KEY,
    Логин nvarchar(100) NOT NULL CONSTRAINT UQ_Пользователи_Логин UNIQUE,
    ХешПароля nvarchar(256) NOT NULL,
    ОтображаемоеИмя nvarchar(250) NOT NULL,
    КодСтудента int NULL CONSTRAINT FK_Пользователи_Студенты REFERENCES dbo.Студенты (Код),
    КодПреподавателя int NULL CONSTRAINT FK_Пользователи_Преподаватели REFERENCES dbo.Преподаватели (Код),
    Активен bit NOT NULL CONSTRAINT DF_Пользователи_Активен DEFAULT 1,
    НеудачныхВходов int NOT NULL CONSTRAINT DF_Пользователи_НеудачныхВходов DEFAULT 0,
    ЗаблокированДо datetime2(0) NULL,
    Создан datetime2(0) NOT NULL CONSTRAINT DF_Пользователи_Создан DEFAULT SYSUTCDATETIME()
);

-- Имя - код роли для программы, Название - для интерфейса
CREATE TABLE dbo.Роли (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Роли PRIMARY KEY,
    Имя nvarchar(50) NOT NULL CONSTRAINT UQ_Роли_Имя UNIQUE,
    Название nvarchar(100) NOT NULL,
    ТребуетФакультет bit NOT NULL CONSTRAINT DF_Роли_ТребуетФакультет DEFAULT 0
);

CREATE TABLE dbo.Разрешения (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Разрешения PRIMARY KEY,
    Имя nvarchar(100) NOT NULL CONSTRAINT UQ_Разрешения_Имя UNIQUE,
    Описание nvarchar(250) NOT NULL
);

-- Область: All - все записи, Faculty - свой факультет, Own - только свои
CREATE TABLE dbo.РолиРазрешения (
    КодРоли int NOT NULL CONSTRAINT FK_РолиРазрешения_Роли REFERENCES dbo.Роли (Код),
    КодРазрешения int NOT NULL CONSTRAINT FK_РолиРазрешения_Разрешения REFERENCES dbo.Разрешения (Код),
    Область nvarchar(10) NOT NULL,
    CONSTRAINT PK_РолиРазрешения PRIMARY KEY (КодРоли, КодРазрешения),
    CONSTRAINT CK_РолиРазрешения_Область CHECK (Область IN (N'All', N'Faculty', N'Own'))
);

-- Несколько ролей на пользователя; КодФакультета заполняется для ролей с ТребуетФакультет = 1
CREATE TABLE dbo.ПользователиРоли (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ПользователиРоли PRIMARY KEY,
    КодПользователя int NOT NULL CONSTRAINT FK_ПользователиРоли_Пользователи REFERENCES dbo.Пользователи (Код),
    КодРоли int NOT NULL CONSTRAINT FK_ПользователиРоли_Роли REFERENCES dbo.Роли (Код),
    КодФакультета int NULL CONSTRAINT FK_ПользователиРоли_Факультеты REFERENCES dbo.Факультеты (Код),
    CONSTRAINT UQ_ПользователиРоли UNIQUE (КодПользователя, КодРоли, КодФакультета)
);

CREATE TABLE dbo.ТокеныОбновления (
    Код int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ТокеныОбновления PRIMARY KEY,
    КодПользователя int NOT NULL CONSTRAINT FK_ТокеныОбновления_Пользователи REFERENCES dbo.Пользователи (Код),
    ХешТокена binary(32) NOT NULL CONSTRAINT UQ_ТокеныОбновления_Хеш UNIQUE,
    Создан datetime2(0) NOT NULL CONSTRAINT DF_ТокеныОбновления_Создан DEFAULT SYSUTCDATETIME(),
    Истекает datetime2(0) NOT NULL,
    Отозван datetime2(0) NULL,
    КодЗамены int NULL CONSTRAINT FK_ТокеныОбновления_Замена REFERENCES dbo.ТокеныОбновления (Код)
);

------------------------------------------------------------------------------
-- 6. Журнал изменений
------------------------------------------------------------------------------

CREATE TABLE dbo.ЖурналИзменений (
    Код bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_ЖурналИзменений PRIMARY KEY,
    Дата datetime2(3) NOT NULL CONSTRAINT DF_ЖурналИзменений_Дата DEFAULT SYSUTCDATETIME(),
    КодПользователя int NULL CONSTRAINT FK_ЖурналИзменений_Пользователи REFERENCES dbo.Пользователи (Код),
    Действие nvarchar(10) NOT NULL,
    Таблица nvarchar(128) NOT NULL,
    КодЗаписи nvarchar(100) NOT NULL,
    СтарыеЗначения nvarchar(max) NULL,
    НовыеЗначения nvarchar(max) NULL,
    CONSTRAINT CK_ЖурналИзменений_Действие CHECK (Действие IN (N'Insert', N'Update', N'Delete')),
    CONSTRAINT CK_ЖурналИзменений_Старые CHECK (ISJSON(СтарыеЗначения) = 1),
    CONSTRAINT CK_ЖурналИзменений_Новые CHECK (ISJSON(НовыеЗначения) = 1)
);

------------------------------------------------------------------------------
-- 7. Новые колонки в существующих таблицах
------------------------------------------------------------------------------

ALTER TABLE dbo.Специальности ADD КодКафедры int NOT NULL;
ALTER TABLE dbo.Преподаватели ADD КодКафедры int NOT NULL;
ALTER TABLE dbo.Аудитории ADD КодТипаАудитории int NOT NULL;
ALTER TABLE dbo.Дисциплина ADD КодСеместра int NOT NULL;   -- календарный; Семестр - номер по плану
ALTER TABLE dbo.РасписаниеЗанятий ADD Подгруппа tinyint NULL; -- NULL - вся группа
ALTER TABLE dbo.Студенты ADD КодСтатуса int NOT NULL;
ALTER TABLE dbo.ФормыКонтроля ADD ЗачетНезачет bit NOT NULL;
GO

IF @@TRANCOUNT = 0 SET NOEXEC ON; -- предыдущий блок упал: дальше ничего не выполнять

------------------------------------------------------------------------------
-- 8. Связи существующих таблиц
------------------------------------------------------------------------------

ALTER TABLE dbo.Специальности ADD
    CONSTRAINT FK_Специальности_Кафедры FOREIGN KEY (КодКафедры) REFERENCES dbo.Кафедры (Код);

ALTER TABLE dbo.Группы ADD
    CONSTRAINT FK_Группы_Специальности FOREIGN KEY (КодСпециальности) REFERENCES dbo.Специальности (Код);

ALTER TABLE dbo.Преподаватели ADD
    CONSTRAINT FK_Преподаватели_Кафедры FOREIGN KEY (КодКафедры) REFERENCES dbo.Кафедры (Код),
    CONSTRAINT FK_Преподаватели_Национальности FOREIGN KEY (КодНациональности) REFERENCES dbo.Национальности (Код);

ALTER TABLE dbo.Студенты ADD
    CONSTRAINT FK_Студенты_Национальности FOREIGN KEY (КодНациональности) REFERENCES dbo.Национальности (Код),
    CONSTRAINT FK_Студенты_Страны FOREIGN KEY (КодСтраныРождения) REFERENCES dbo.Страны (Код),
    CONSTRAINT FK_Студенты_СтатусыСтудентов FOREIGN KEY (КодСтатуса) REFERENCES dbo.СтатусыСтудентов (Код);

ALTER TABLE dbo.СтудентыГрупп ADD
    CONSTRAINT FK_СтудентыГрупп_Студенты FOREIGN KEY (КодСтудента) REFERENCES dbo.Студенты (Код),
    CONSTRAINT FK_СтудентыГрупп_Группы FOREIGN KEY (КодГруппы) REFERENCES dbo.Группы (Код);

ALTER TABLE dbo.РодителиСтудентов ADD
    CONSTRAINT FK_РодителиСтудентов_Студенты FOREIGN KEY (КодСтудента) REFERENCES dbo.Студенты (Код);

ALTER TABLE dbo.ДокументыСтудентов ADD
    CONSTRAINT FK_ДокументыСтудентов_Студенты FOREIGN KEY (КодСтудента) REFERENCES dbo.Студенты (Код),
    CONSTRAINT FK_ДокументыСтудентов_ВидыОбразования FOREIGN KEY (КодВидаОбразования) REFERENCES dbo.ВидыОбразования (Код);

ALTER TABLE dbo.ДокументыПреподавателей ADD
    CONSTRAINT FK_ДокументыПреподавателей_Преподаватели FOREIGN KEY (КодПреподавателя) REFERENCES dbo.Преподаватели (Код),
    CONSTRAINT FK_ДокументыПреподавателей_ВидыОбразования FOREIGN KEY (КодВидаОбразования) REFERENCES dbo.ВидыОбразования (Код);

ALTER TABLE dbo.Аудитории ADD
    CONSTRAINT FK_Аудитории_ТипыАудиторий FOREIGN KEY (КодТипаАудитории) REFERENCES dbo.ТипыАудиторий (Код);

ALTER TABLE dbo.Дисциплина ADD
    CONSTRAINT FK_Дисциплина_Предметы FOREIGN KEY (КодПредмета) REFERENCES dbo.Предметы (Код),
    CONSTRAINT FK_Дисциплина_Преподаватели FOREIGN KEY (КодПреподавателя) REFERENCES dbo.Преподаватели (Код),
    CONSTRAINT FK_Дисциплина_Группы FOREIGN KEY (КодГруппы) REFERENCES dbo.Группы (Код),
    CONSTRAINT FK_Дисциплина_Семестры FOREIGN KEY (КодСеместра) REFERENCES dbo.Семестры (Код);

ALTER TABLE dbo.РасписаниеЗанятий ADD
    CONSTRAINT FK_РасписаниеЗанятий_Группы FOREIGN KEY (КодГруппы) REFERENCES dbo.Группы (Код),
    CONSTRAINT FK_РасписаниеЗанятий_Преподаватели FOREIGN KEY (КодПреподавателя) REFERENCES dbo.Преподаватели (Код),
    CONSTRAINT FK_РасписаниеЗанятий_Дисциплина FOREIGN KEY (КодДисциплины) REFERENCES dbo.Дисциплина (Код),
    CONSTRAINT FK_РасписаниеЗанятий_Аудитории FOREIGN KEY (КодАудитории) REFERENCES dbo.Аудитории (Код),
    CONSTRAINT FK_РасписаниеЗанятий_ВидыЗанятий FOREIGN KEY (КодВидаЗанятия) REFERENCES dbo.ВидыЗанятий (Код);

------------------------------------------------------------------------------
-- 9. Ограничения
------------------------------------------------------------------------------

ALTER TABLE dbo.ВидыЗанятий ADD CONSTRAINT UQ_ВидыЗанятий_Название UNIQUE (Название);
ALTER TABLE dbo.ВидыОбразования ADD CONSTRAINT UQ_ВидыОбразования_Название UNIQUE (Название);
ALTER TABLE dbo.Национальности ADD CONSTRAINT UQ_Национальности_Название UNIQUE (Название);
ALTER TABLE dbo.Страны ADD CONSTRAINT UQ_Страны_Название UNIQUE (Название);
ALTER TABLE dbo.ТипыАудиторий ADD CONSTRAINT UQ_ТипыАудиторий_Название UNIQUE (Название);
ALTER TABLE dbo.ФормыКонтроля ADD CONSTRAINT UQ_ФормыКонтроля_Название UNIQUE (Название);
ALTER TABLE dbo.Специальности ADD CONSTRAINT UQ_Специальности_Название UNIQUE (Название);
ALTER TABLE dbo.Предметы ADD CONSTRAINT UQ_Предметы_Название UNIQUE (Название);
ALTER TABLE dbo.Группы ADD
    CONSTRAINT UQ_Группы_Название UNIQUE (Название),
    CONSTRAINT CK_Группы_Курс CHECK (Курс BETWEEN 1 AND 6);

ALTER TABLE dbo.Преподаватели ADD CONSTRAINT CK_Преподаватели_Дети CHECK (КоличествоДетей >= 0);
ALTER TABLE dbo.Студенты ADD CONSTRAINT CK_Студенты_Дети CHECK (КоличествоДетей >= 0);
ALTER TABLE dbo.СтудентыГрупп ADD CONSTRAINT CK_СтудентыГрупп_Даты CHECK (ДатаОтчисления >= ДатаЗачисления);

ALTER TABLE dbo.Дисциплина ADD
    CONSTRAINT UQ_Дисциплина UNIQUE (КодПредмета, КодГруппы, КодСеместра, КодПреподавателя),
    CONSTRAINT CK_Дисциплина_Семестр CHECK (Семестр BETWEEN 1 AND 12);

-- Накладки аудитории и преподавателя проверяет API: в потоке это несколько строк на одну пару
ALTER TABLE dbo.РасписаниеЗанятий ADD
    CONSTRAINT UQ_РасписаниеЗанятий_Группа UNIQUE (КодГруппы, Дата, Пара, Подгруппа),
    CONSTRAINT CK_РасписаниеЗанятий_Неделя CHECK (Неделя BETWEEN 1 AND 53),
    CONSTRAINT CK_РасписаниеЗанятий_Пара CHECK (Пара BETWEEN 1 AND 8),
    CONSTRAINT CK_РасписаниеЗанятий_Подгруппа CHECK (Подгруппа IN (1, 2));

------------------------------------------------------------------------------
-- 10. Индексы (колонки, не покрытые ключами и UNIQUE)
------------------------------------------------------------------------------

CREATE INDEX IX_Кафедры_КодФакультета ON dbo.Кафедры (КодФакультета);
CREATE INDEX IX_Специальности_КодКафедры ON dbo.Специальности (КодКафедры);
CREATE INDEX IX_Группы_КодСпециальности ON dbo.Группы (КодСпециальности);
CREATE INDEX IX_ПредметыПланов_КодПредмета ON dbo.ПредметыПланов (КодПредмета);
CREATE INDEX IX_ПредметыПланов_КодФормыКонтроля ON dbo.ПредметыПланов (КодФормыКонтроля);

CREATE INDEX IX_Преподаватели_КодКафедры ON dbo.Преподаватели (КодКафедры);
CREATE INDEX IX_Преподаватели_КодНациональности ON dbo.Преподаватели (КодНациональности);
CREATE INDEX IX_Преподаватели_ФИО ON dbo.Преподаватели (Фамилия, Имя);
CREATE INDEX IX_Студенты_КодНациональности ON dbo.Студенты (КодНациональности);
CREATE INDEX IX_Студенты_КодСтраныРождения ON dbo.Студенты (КодСтраныРождения);
CREATE INDEX IX_Студенты_КодСтатуса ON dbo.Студенты (КодСтатуса);
CREATE INDEX IX_Студенты_ФИО ON dbo.Студенты (Фамилия, Имя);
CREATE INDEX IX_СтудентыГрупп_КодСтудента ON dbo.СтудентыГрупп (КодСтудента);
CREATE INDEX IX_СтудентыГрупп_КодГруппы ON dbo.СтудентыГрупп (КодГруппы);
-- У студента не больше одной действующей группы
CREATE UNIQUE INDEX UX_СтудентыГрупп_Действующая ON dbo.СтудентыГрупп (КодСтудента) WHERE ДатаОтчисления IS NULL;
CREATE INDEX IX_РодителиСтудентов_КодСтудента ON dbo.РодителиСтудентов (КодСтудента);
CREATE INDEX IX_ДокументыСтудентов_КодСтудента ON dbo.ДокументыСтудентов (КодСтудента);
CREATE INDEX IX_ДокументыСтудентов_КодВидаОбразования ON dbo.ДокументыСтудентов (КодВидаОбразования);
CREATE INDEX IX_ДокументыПреподавателей_КодПреподавателя ON dbo.ДокументыПреподавателей (КодПреподавателя);
CREATE INDEX IX_ДокументыПреподавателей_КодВидаОбразования ON dbo.ДокументыПреподавателей (КодВидаОбразования);
CREATE INDEX IX_Аудитории_КодТипаАудитории ON dbo.Аудитории (КодТипаАудитории);

CREATE INDEX IX_Дисциплина_КодПреподавателя ON dbo.Дисциплина (КодПреподавателя);
CREATE INDEX IX_Дисциплина_КодГруппы ON dbo.Дисциплина (КодГруппы);
CREATE INDEX IX_Дисциплина_КодСеместра ON dbo.Дисциплина (КодСеместра);
CREATE INDEX IX_РасписаниеЗанятий_Аудитория ON dbo.РасписаниеЗанятий (КодАудитории, Дата, Пара);
CREATE INDEX IX_РасписаниеЗанятий_Преподаватель ON dbo.РасписаниеЗанятий (КодПреподавателя, Дата, Пара);
CREATE INDEX IX_РасписаниеЗанятий_Дата ON dbo.РасписаниеЗанятий (Дата, Пара);
CREATE INDEX IX_РасписаниеЗанятий_КодДисциплины ON dbo.РасписаниеЗанятий (КодДисциплины);
CREATE INDEX IX_РасписаниеЗанятий_КодВидаЗанятия ON dbo.РасписаниеЗанятий (КодВидаЗанятия);

CREATE INDEX IX_Занятия_КодПреподавателя ON dbo.Занятия (КодПреподавателя);
CREATE INDEX IX_Посещаемость_КодСтудента ON dbo.Посещаемость (КодСтудента);
CREATE INDEX IX_КонтрольныеМероприятия_КодДисциплины ON dbo.КонтрольныеМероприятия (КодДисциплины);
CREATE INDEX IX_КонтрольныеМероприятия_КодФормыКонтроля ON dbo.КонтрольныеМероприятия (КодФормыКонтроля);
CREATE INDEX IX_Оценки_КодСтудента ON dbo.Оценки (КодСтудента);
CREATE INDEX IX_Оценки_КодПреподавателя ON dbo.Оценки (КодПреподавателя);

-- Одна учётная запись на студента и на преподавателя
CREATE UNIQUE INDEX UX_Пользователи_КодСтудента ON dbo.Пользователи (КодСтудента) WHERE КодСтудента IS NOT NULL;
CREATE UNIQUE INDEX UX_Пользователи_КодПреподавателя ON dbo.Пользователи (КодПреподавателя) WHERE КодПреподавателя IS NOT NULL;
CREATE INDEX IX_РолиРазрешения_КодРазрешения ON dbo.РолиРазрешения (КодРазрешения);
CREATE INDEX IX_ПользователиРоли_КодРоли ON dbo.ПользователиРоли (КодРоли);
CREATE INDEX IX_ПользователиРоли_КодФакультета ON dbo.ПользователиРоли (КодФакультета);
CREATE INDEX IX_ТокеныОбновления_КодПользователя ON dbo.ТокеныОбновления (КодПользователя);
CREATE INDEX IX_ТокеныОбновления_КодЗамены ON dbo.ТокеныОбновления (КодЗамены);
CREATE INDEX IX_ЖурналИзменений_Запись ON dbo.ЖурналИзменений (Таблица, КодЗаписи);
CREATE INDEX IX_ЖурналИзменений_Пользователь ON dbo.ЖурналИзменений (КодПользователя, Дата);
CREATE INDEX IX_ЖурналИзменений_Дата ON dbo.ЖурналИзменений (Дата);

------------------------------------------------------------------------------
-- 11. Начальные данные (пользователей здесь нет: пароли в репозиторий не попадают)
------------------------------------------------------------------------------

INSERT INTO dbo.ФормыКонтроля (Название, ЗачетНезачет) VALUES
    (N'Экзамен', 0), (N'Зачёт', 1), (N'Дифференцированный зачёт', 0),
    (N'Контрольная работа', 0), (N'Курсовая работа', 0);

INSERT INTO dbo.ВидыЗанятий (Название) VALUES
    (N'Лекция'), (N'Практика'), (N'Семинар'), (N'Лабораторная'), (N'Консультация');

INSERT INTO dbo.ТипыАудиторий (Название) VALUES
    (N'Лекционная'), (N'Практическая'), (N'Компьютерный класс'), (N'Лаборатория');

INSERT INTO dbo.СтатусыСтудентов (Название) VALUES
    (N'Обучается'), (N'Академический отпуск'), (N'Отчислен'), (N'Выпускник');

INSERT INTO dbo.Роли (Имя, Название, ТребуетФакультет) VALUES
    (N'Admin', N'Администратор', 0),
    (N'DeanOffice', N'Деканат', 1),
    (N'Teacher', N'Преподаватель', 0),
    (N'AcademicOffice', N'Учебный отдел', 0),
    (N'Student', N'Студент', 0);

INSERT INTO dbo.Разрешения (Имя, Описание) VALUES
    (N'users.read', N'Просмотр пользователей'),
    (N'users.manage', N'Управление пользователями'),
    (N'roles.manage', N'Управление ролями и правами'),
    (N'audit.read', N'Просмотр журнала изменений'),
    (N'dictionaries.read', N'Просмотр справочников'),
    (N'dictionaries.manage', N'Изменение справочников'),
    (N'structure.read', N'Просмотр структуры университета'),
    (N'structure.manage', N'Изменение структуры университета'),
    (N'groups.read', N'Просмотр групп'),
    (N'groups.manage', N'Изменение групп'),
    (N'students.read', N'Просмотр студентов'),
    (N'students.manage', N'Изменение студентов'),
    (N'students.documents.read', N'Просмотр документов студентов'),
    (N'students.documents.manage', N'Изменение документов студентов'),
    (N'students.sensitive.read', N'Просмотр сведений о сиротстве и инвалидности'),
    (N'students.sensitive.manage', N'Изменение сведений о сиротстве и инвалидности'),
    (N'students.photo.read', N'Просмотр фото студентов'),
    (N'students.photo.manage', N'Изменение фото студентов'),
    (N'teachers.read', N'Просмотр преподавателей'),
    (N'teachers.manage', N'Изменение преподавателей'),
    (N'teachers.documents.read', N'Просмотр документов преподавателей'),
    (N'teachers.documents.manage', N'Изменение документов преподавателей'),
    (N'curricula.read', N'Просмотр учебных планов'),
    (N'curricula.manage', N'Изменение учебных планов'),
    (N'assignments.read', N'Просмотр нагрузки'),
    (N'assignments.manage', N'Распределение нагрузки'),
    (N'schedule.read', N'Просмотр расписания'),
    (N'schedule.manage', N'Составление расписания'),
    (N'lessons.read', N'Просмотр занятий'),
    (N'lessons.manage', N'Учёт занятий'),
    (N'attendance.read', N'Просмотр посещаемости'),
    (N'attendance.manage', N'Отметка посещаемости'),
    (N'grades.read', N'Просмотр оценок'),
    (N'grades.manage', N'Выставление оценок'),
    (N'reports.read', N'Просмотр отчётов');

INSERT INTO dbo.РолиРазрешения (КодРоли, КодРазрешения, Область)
SELECT r.Код, p.Код, N'All'
FROM dbo.Роли r CROSS JOIN dbo.Разрешения p
WHERE r.Имя = N'Admin';

DECLARE @Права TABLE (Роль nvarchar(50), Разрешение nvarchar(100), Область nvarchar(10));
INSERT INTO @Права VALUES
    (N'DeanOffice', N'dictionaries.read', N'All'),
    (N'DeanOffice', N'structure.read', N'All'),
    (N'DeanOffice', N'groups.read', N'Faculty'),
    (N'DeanOffice', N'groups.manage', N'Faculty'),
    (N'DeanOffice', N'students.read', N'Faculty'),
    (N'DeanOffice', N'students.manage', N'Faculty'),
    (N'DeanOffice', N'students.documents.read', N'Faculty'),
    (N'DeanOffice', N'students.documents.manage', N'Faculty'),
    (N'DeanOffice', N'students.sensitive.read', N'Faculty'),
    (N'DeanOffice', N'students.sensitive.manage', N'Faculty'),
    (N'DeanOffice', N'students.photo.read', N'Faculty'),
    (N'DeanOffice', N'students.photo.manage', N'Faculty'),
    (N'DeanOffice', N'teachers.read', N'All'),
    (N'DeanOffice', N'curricula.read', N'All'),
    (N'DeanOffice', N'assignments.read', N'Faculty'),
    (N'DeanOffice', N'schedule.read', N'All'),
    (N'DeanOffice', N'lessons.read', N'Faculty'),
    (N'DeanOffice', N'attendance.read', N'Faculty'),
    (N'DeanOffice', N'attendance.manage', N'Faculty'),
    (N'DeanOffice', N'grades.read', N'Faculty'),
    (N'DeanOffice', N'reports.read', N'Faculty'),

    (N'AcademicOffice', N'dictionaries.read', N'All'),
    (N'AcademicOffice', N'dictionaries.manage', N'All'),
    (N'AcademicOffice', N'structure.read', N'All'),
    (N'AcademicOffice', N'structure.manage', N'All'),
    (N'AcademicOffice', N'groups.read', N'All'),
    (N'AcademicOffice', N'teachers.read', N'All'),
    (N'AcademicOffice', N'curricula.read', N'All'),
    (N'AcademicOffice', N'curricula.manage', N'All'),
    (N'AcademicOffice', N'assignments.read', N'All'),
    (N'AcademicOffice', N'assignments.manage', N'All'),
    (N'AcademicOffice', N'schedule.read', N'All'),
    (N'AcademicOffice', N'schedule.manage', N'All'),
    (N'AcademicOffice', N'lessons.read', N'All'),
    (N'AcademicOffice', N'reports.read', N'All'),

    (N'Teacher', N'dictionaries.read', N'All'),
    (N'Teacher', N'structure.read', N'All'),
    (N'Teacher', N'groups.read', N'Own'),
    (N'Teacher', N'students.read', N'Own'),
    (N'Teacher', N'curricula.read', N'All'),
    (N'Teacher', N'assignments.read', N'Own'),
    (N'Teacher', N'schedule.read', N'All'),
    (N'Teacher', N'lessons.read', N'Own'),
    (N'Teacher', N'lessons.manage', N'Own'),
    (N'Teacher', N'attendance.read', N'Own'),
    (N'Teacher', N'attendance.manage', N'Own'),
    (N'Teacher', N'grades.read', N'Own'),
    (N'Teacher', N'grades.manage', N'Own'),
    (N'Teacher', N'reports.read', N'Own'),

    (N'Student', N'dictionaries.read', N'All'),
    (N'Student', N'students.read', N'Own'),
    (N'Student', N'students.photo.read', N'Own'),
    (N'Student', N'curricula.read', N'Own'),
    (N'Student', N'schedule.read', N'Own'),
    (N'Student', N'attendance.read', N'Own'),
    (N'Student', N'grades.read', N'Own');

INSERT INTO dbo.РолиРазрешения (КодРоли, КодРазрешения, Область)
SELECT r.Код, p.Код, m.Область
FROM @Права m
JOIN dbo.Роли r ON r.Имя = m.Роль
JOIN dbo.Разрешения p ON p.Имя = m.Разрешение;

-- Опечатка в имени роли или разрешения отбросила бы строку в JOIN
IF @@ROWCOUNT <> (SELECT COUNT(*) FROM @Права)
    THROW 50003, N'Не все права из списка сопоставились.', 1;

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
