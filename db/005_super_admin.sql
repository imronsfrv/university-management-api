-- Этап 3: роль СуперАдмин.
-- Строк в РолиРазрешения у неё нет: API разрешает этой роли всё ещё до проверки разрешений.
-- Применяется один раз поверх 004_user_permissions.sql.
-- При запуске через sqlcmd нужен ключ -I.

USE University;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM dbo.Роли WHERE Имя = N'SuperAdmin' AND Удален = 0)
    THROW 50007, N'Скрипт 005 уже применён.', 1;

INSERT INTO dbo.Роли (Имя, Название, ТребуетФакультет) VALUES (N'SuperAdmin', N'СуперАдмин', 0);
GO
