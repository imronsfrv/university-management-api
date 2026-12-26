# University Schedule API

[![CI](https://github.com/imronsfrv/university-schedule-api/actions/workflows/ci.yml/badge.svg)](https://github.com/imronsfrv/university-schedule-api/actions/workflows/ci.yml)

[English](README.md) | **Русский**

Серверная часть информационной системы «Университет»: студенты, преподаватели, учебные планы, расписание,
посещаемость, оценки и отчёты. REST API для фронтенда на React, написан на ASP.NET Core и SQL Server.

## Что умеет

- **Студенты**: карточки, документы со сканами, родители, приказы о зачислении, переводе, академическом
  отпуске, отчислении и выпуске, история групп.
- **Преподаватели**: карточки, документы, должности, закрепление дисциплин и расчёт нагрузки.
- **Структура**: факультеты, кафедры, специальности, группы, корпуса, аудитории и справочники.
- **Учебные планы**: предметы по семестрам, часы по видам занятий, формы контроля, потоки и подгруппы.
- **Расписание**: не допускает накладок преподавателя, аудитории и группы; замены и проведённые пары.
- **Посещаемость**: журнал каждой пары и статистика по студенту, группе и предмету.
- **Успеваемость**: текущие оценки, модули, экзамены и зачёты, ведомости с пересдачами, средний балл, долги.
- **Отчёты**: успеваемость, посещаемость, нагрузка, контингент и загрузка аудиторий, выгрузка в Excel, CSV и PDF.
- **Права**: несколько ролей у пользователя, личные разрешения, ограничение факультетом или своими записями.
- **Журнал изменений**: кто, что и когда изменил, со старыми и новыми значениями.

## Технологии

.NET 10, ASP.NET Core, Entity Framework Core (database-first), SQL Server 2025, JWT, FluentValidation,
Serilog, OpenAPI, EPPlus, QuestPDF. Тесты: xUnit и Moq на настоящем SQL Server.

## Быстрый запуск в Docker

Нужен Docker с плагином Compose и около 2 ГБ свободной памяти для SQL Server.

```bash
git clone https://github.com/imronsfrv/university-schedule-api.git
cd university-schedule-api
cp .env.example .env    # затем заполните пустые значения
docker compose up -d --build
```

Compose запускает SQL Server, применяет скрипты из `db/` и после этого запускает API:

| Что | Где |
|---|---|
| API | `http://localhost:5253/api/v1` |
| Описание OpenAPI | `http://localhost:5253/openapi/v1.json` |
| SQL Server | `localhost,14330`, логин `sa` |

Первый администратор получает `ADMIN_LOGIN` и `ADMIN_PASSWORD` из `.env`:

```bash
curl http://localhost:5253/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"login": "admin", "password": "<ADMIN_PASSWORD>"}'
```

В новой базе есть роли, разрешения и основные справочники, но нет студентов и расписания.

| Команда | Что делает |
|---|---|
| `./docker/smoke-test.sh` | Проверяет, что запущенные API, база и выгрузка в PDF работают |
| `docker compose logs -f api` | Показывает журнал API |
| `docker compose up -d --build` | Пересобирает API после изменений и применяет новые скрипты |
| `docker compose down` | Останавливает всё, данные остаются |
| `docker compose down -v` | Останавливает всё и **удаляет базу** |

Пароли из `.env` действуют при создании базы. Чтобы сменить их позже, смените их и в самой базе или
начните заново с `docker compose down -v`.

## Запуск без Docker

Нужны .NET 10 SDK и SQL Server. Пустой сервер можно взять из Compose: `docker compose up -d db-init`
запускает только базу и применяет скрипты. На своём сервере создайте базу `University` и выполните
скрипты из [`db/`](db/README.md) по порядку (для `sqlcmd` нужен ключ `-I`).

Настройки лежат в `university-schedule-api/appsettings.yaml`, секреты — в .NET user secrets:

```bash
cd university-schedule-api
dotnet user-secrets set ConnectionStrings:Default "Server=localhost,14330;Database=University;User Id=sa;Password=<пароль>;TrustServerCertificate=True"
dotnet user-secrets set Jwt:Key "$(openssl rand -hex 32)"
dotnet user-secrets set Admin:Login "admin"
dotnet user-secrets set Admin:Password "<пароль>"
dotnet run
```

API отвечает на `http://localhost:5253`. Личные настройки можно держать в `appsettings.Local.yaml`:
Git его не видит.

## Тесты

```bash
dotnet test
```

Тесты берут сервер и пароль из тех же user secrets. Они **удаляют и заново создают** отдельную базу
`UniversityTest` из `db/*.sql` и не трогают `University`. Большинство отправляет в API настоящие
HTTP-запросы; один сравнивает описание таблиц в коде с настоящей схемой.

GitHub Actions запускает тесты и проверяет Docker Compose для каждого pull request и каждого push в `main`.

## Как устроен API

- **Вход.** `POST /auth/login` выдаёт access-токен на 15 минут и refresh-токен на 7 дней;
  `POST /auth/refresh` меняет refresh-токен на новую пару.
- **Всё для фронтенда.** `GET /auth/me` возвращает разрешения и меню пользователя, а записи в поле
  `actions` сообщают, что с ними можно сделать. Правила остаются на сервере.
- **Списки** принимают `page`, `pageSize` (до 100), `search`, `sortBy`, `descending` и свои фильтры.
- **Ошибки** — это `ProblemDetails` с постоянным `code` для программы и сообщением на русском для человека.
- **Удаление** скрывает запись, а не стирает её, и запрещено, пока запись используется.

### Роли

| Роль | Основные права |
|---|---|
| СуперАдмин | Всегда всё |
| Администратор | Всё, через разрешения |
| Деканат | Студенты, группы, посещаемость и успеваемость своего факультета |
| Учебный отдел | Структура, преподаватели, справочники, учебные планы, нагрузка, расписание, объявления |
| Преподаватель | Занятия, посещаемость и оценки по своим предметам |
| Студент | Просмотр своего расписания, посещаемости и успеваемости |

Эндпоинты проверяют разрешения, а не названия ролей. Разрешения читаются из базы при каждом запросе,
поэтому изменения действуют сразу.

## Архитектура

Монолит, разделённый на слои. Сервисы работают с `DbContext` напрямую, без репозиториев.

```mermaid
flowchart LR
    client[Фронтенд на React] --> controllers[Controllers<br/>разрешения]
    controllers --> services[Services<br/>правила и проверки]
    services --> context[AppDbContext<br/>мягкое удаление, журнал изменений]
    context --> sql[(SQL Server)]
```

```text
university-schedule-api/         API; папки по виду кода, внутри по темам
├── Controllers/                 тонкие эндпоинты
├── Services/                    бизнес-правила, отчёты и выгрузка
├── Validators/  DTOs/           проверка ввода и контракт API
├── Entities/  Data/             таблицы, их описание, журнал изменений и мягкое удаление
├── Authorization/               проверка разрешений
└── Resources/errors.yaml        сообщения для пользователя
university-schedule-api.Tests/   тесты
db/                              пронумерованные SQL-скрипты и описание схемы
docker/                          скрипты для Docker Compose
```

Названия таблиц и колонок русские, код и адреса API английские. Схема меняется только пронумерованными
скриптами, миграций EF нет. Диаграммы таблиц — в [db/README.md](db/README.md).

## Лицензия

Код проекта распространяется по [лицензии MIT](LICENSE). У двух библиотек свои условия:
EPPlus используется по лицензии Polyform Noncommercial: для коммерческого продукта нужна платная.
QuestPDF используется по лицензии Community.
