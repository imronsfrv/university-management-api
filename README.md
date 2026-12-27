# University Management API

[![CI](https://github.com/imronsfrv/university-management-api/actions/workflows/ci.yml/badge.svg)](https://github.com/imronsfrv/university-management-api/actions/workflows/ci.yml)

**English** | [Русский](README.ru.md)

Backend of a university information system: students, teachers, curricula, schedule, attendance,
grades and reports. A REST API for a React frontend, built with ASP.NET Core and SQL Server.

## What it does

- **Students**: records, documents with scans, parents, orders on enrollment, transfer, academic leave,
  expulsion and graduation, with the history of groups.
- **Teachers**: records, documents, positions, teaching assignments and the load calculated from them.
- **Structure**: faculties, departments, specialties, groups, buildings, classrooms and dictionaries.
- **Curricula**: subjects by semester, hours by kind of classes, control forms, lecture streams and subgroups.
- **Schedule**: refuses clashes of teacher, classroom and group; replacements and held classes.
- **Attendance**: a journal for each class and statistics by student, group and subject.
- **Grades**: current marks, modules, exams and credits, statements with retakes, average marks, academic debts.
- **Reports**: results, attendance, teaching load, contingent and classroom load, exported to Excel, CSV and PDF.
- **Access**: several roles per user, personal permissions, limits to a faculty or to one's own records.
- **Audit log**: who changed what and when, with the old and new values.

## Stack

.NET 10, ASP.NET Core, Entity Framework Core (database-first), SQL Server 2025, JWT, FluentValidation,
Serilog, OpenAPI, EPPlus, QuestPDF. Tests: xUnit and Moq against a real SQL Server.

## Documentation

| Where | What is in it |
|---|---|
| [docs/](docs/README.md) | How the system works and why, topic by topic, in English and Russian |
| [Bruno collection](https://github.com/imronsfrv/university-management-bruno) | Every endpoint: who may call it, examples of real answers, errors |
| OpenAPI | A short list of endpoints: what they do and who may call them |
| [db/README.md](db/README.md) | Diagrams of the tables, in Russian |

## Quick start with Docker

You need Docker with the Compose plugin and about 2 GB of free memory for SQL Server.

```bash
git clone https://github.com/imronsfrv/university-management-api.git
cd university-management-api
cp .env.example .env    # then fill in the empty values
docker compose up -d --build
```

Compose starts SQL Server, applies the scripts from `db/` and then starts the API:

| What | Where |
|---|---|
| API | `http://localhost:5253/api/v1` |
| OpenAPI document | `http://localhost:5253/openapi/v1.json`, in Russian `/openapi/v1-ru.json` |
| SQL Server | `localhost,14330`, login `sa` |

The first administrator gets `ADMIN_LOGIN` and `ADMIN_PASSWORD` from `.env`:

```bash
curl http://localhost:5253/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"login": "admin", "password": "<ADMIN_PASSWORD>"}'
```

The database starts with roles, permissions and basic dictionaries, but no students or schedule. They can be
added as [test data](#test-data).

| Command | What it does |
|---|---|
| `./docker/smoke-test.sh` | Checks that the running API, database and PDF export work |
| `docker compose logs -f api` | Shows the log of the API |
| `docker compose up -d --build` | Rebuilds the API after a change and applies new scripts |
| `docker compose down` | Stops everything and keeps the data |
| `docker compose down -v` | Stops everything and **deletes the database** |

The passwords in `.env` are used when the database is created. To change them later, change them in the
database too, or start over with `docker compose down -v`.

## Running without Docker

You need the .NET 10 SDK and SQL Server. An empty server can be taken from Compose:
`docker compose up -d db-init` starts only the database and applies the scripts. On a server of your
own, create the `University` database and run the scripts from [`db/`](db/README.md) in order
(`sqlcmd` needs the `-I` option).

Settings are in `UniversityManagement.Api/appsettings.yaml`, secrets in .NET user secrets:

```bash
cd UniversityManagement.Api
dotnet user-secrets set ConnectionStrings:Default "Server=localhost,14330;Database=University;User Id=sa;Password=<password>;TrustServerCertificate=True"
dotnet user-secrets set Jwt:Key "$(openssl rand -hex 32)"
dotnet user-secrets set Admin:Login "admin"
dotnet user-secrets set Admin:Password "<password>"
dotnet run
```

The API listens on `http://localhost:5253`. Personal settings can go to `appsettings.Local.yaml`,
which Git ignores.

## Test data

If you ask for it, the API fills an empty database on startup with records like `Факультет1`, `Предмет1`,
`Студент1 Имя1 Отчество1`: 2 faculties, 7 groups, 75 students, 12 teachers, curricula, a schedule for the
4 weeks before and the 2 weeks after, attendance, grades, statements with retakes and academic debts.

- **With Docker**: set `TEST_DATA=true` and `TEST_DATA_PASSWORD` in `.env`, then run `docker compose up -d`.
- **Without Docker**, in the `UniversityManagement.Api` folder:

```bash
dotnet user-secrets set TestData:Password "<password>"
dotnet run -- --TestData:Enabled=true
```

Loading takes about a minute, and the API answers after it. The dates are counted from the day of loading. A
database that already has records of its own is not changed, so a second start adds nothing. If the loading was
interrupted, create the database again. All the test accounts have the same password:

| Login | Role |
|---|---|
| `admin1` | Administrator |
| `dean1`, `dean2` | Dean's office of `Факультет1` and of `Факультет2` |
| `office1` | Academic office |
| `teacher1`, `teacher2` | Teacher |
| `teacher3` | Teacher and dean's office of `Факультет1` |
| `student1`, `student2` | Student without debts and with debts |

This is for trying out and development only: do not turn it on where real data is kept.

## Tests

```bash
dotnet test
```

The tests take the server and password from the same user secrets. They **delete and recreate** a separate
`UniversityTest` database from `db/*.sql` and do not touch `University`. Most of them send real HTTP
requests to the API; one compares the entity mapping with the actual schema.

GitHub Actions runs the tests and checks the Docker Compose stack for every pull request and every push
to `main`.

## How the API works

- **Login.** `POST /auth/login` returns an access token for 15 minutes and a refresh token for 7 days;
  `POST /auth/refresh` exchanges the refresh token for a new pair.
- **Built for the frontend.** `GET /auth/me` returns the user's permissions and menu, and records say in
  `actions` what the user may do with them. The rules stay on the server.
- **Lists** take `page`, `pageSize` (up to 100), `search`, `sortBy` and `descending`, plus filters of their own.
- **Errors** are `ProblemDetails` with a stable `code` for programs and a message in Russian for people.
- **Deleting** hides a record instead of erasing it, and is refused while other records use it.

### Roles

| Role | Main rights |
|---|---|
| SuperAdmin | Everything, always |
| Admin | Everything, given through permissions |
| Dean office | Students, groups, attendance and results of its own faculty |
| Academic office | Structure, teachers, dictionaries, curricula, load, schedule, announcements |
| Teacher | Classes, attendance and grades of their own subjects |
| Student | Reading their own schedule, attendance and results |

Endpoints check permissions, not role names. Permissions are read from the database on every request, so
a change takes effect at once.

## Architecture

A monolith in layers. Services work with the `DbContext` directly, without repositories.

```mermaid
flowchart LR
    client[React frontend] --> controllers[Controllers<br/>permissions]
    controllers --> services[Services<br/>rules and validation]
    services --> context[AppDbContext<br/>soft delete, audit log]
    context --> sql[(SQL Server)]
```

```text
UniversityManagement.Api/        the API; folders by kind, then by topic
├── Controllers/                 thin endpoints
├── Services/                    business rules, reports and exports
├── Validators/  DTOs/           input rules and the contract of the API
├── Entities/  Data/             tables, their mapping, audit log and soft delete
├── Authorization/               permission checks
└── Resources/errors.yaml        messages shown to the user
UniversityManagement.Api.Tests/  tests
db/                              numbered SQL scripts and a description of the schema
docker/                          scripts for Docker Compose
```

Table and column names are in Russian, the code and API routes in English. The schema changes only
through numbered scripts, there are no EF migrations. Diagrams of the tables are in
[db/README.md](db/README.md) (in Russian).

## Licence

The code of this project is under the [MIT licence](LICENSE). Two of its libraries have terms of their own:
EPPlus is used under the Polyform Noncommercial licence: a commercial product needs a paid one.
QuestPDF is used under its Community licence.
