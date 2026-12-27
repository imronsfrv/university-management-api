# How the system works

**English** | [Русский](../ru/how-it-works.md)

The common rules of every section. This is a good file to start with: the others describe only what is their own.

## What it is

This is a server: it keeps the data of a university and gives it out over HTTP as JSON. The screens are drawn by a
separate React application. All the rules are on the server, because a request can be sent around the screens. The
frontend only shows what it was told: which menu items to open, which buttons work, what to say about an error.

## The way of a request

1. **Signing in.** The token tells who the user is, and their rights are read from the database. See
   [access](access.md).
2. **The right to act.** Without it the request goes no further.
3. **The controller** takes the request and passes it straight to a service. Controllers have no rules.
4. **Checking the fields.** A validator looks at the request itself: is what is required there, is the text not too
   long.
5. **The rules.** The service checks what depends on other records: is the classroom free, is the statement open.
6. **Saving.** Usually the check and the save are one transaction: either everything is saved or nothing.
7. **The answer.** It is not a row of a table but an object of its own (a DTO). So a password hash cannot get out by
   accident, and a table can change without breaking the frontend.

## Where things are

Folders are named by the kind of code, and inside them by topic. Everything about the schedule, for example, is in
the `Schedule` folders.

| Folder | What is in it |
|---|---|
| `Controllers` | The addresses of the API and the rights they need |
| `Services` | The rules: the answer to "why did the system decide so" is here |
| `Validators` | Checks of the fields of a request |
| `DTOs` | What comes in a request and goes out in an answer |
| `Entities`, `Data/Configurations` | The tables and how they match the Russian names in the database |
| `Data/Lifecycle`, `Data/Audit` | Soft delete and the [audit log](audit.md) |
| `Authorization` | Checks of the rights |
| `Resources` | Texts of the errors and descriptions for OpenAPI |

Reading, adding, changing and deleting are the same almost everywhere, so their order is written once:
`ReadService` can read, `CrudService` adds writing, and `ResourceService` the rights to single records. The service of
a section has only its own part: which fields to show, what to search by, which rules to check. To understand a
section it is enough to read its service.

## Lists

Every list is given out in pages, and the size of a page is limited. Otherwise one request could pull out the whole
database. A dropdown with many records needs the search, not everything loaded at once.

A list can be sorted only by the fields its service allows. When values are equal, the number of the record decides:
without that the same row could get onto two pages.

## Which buttons to show

A record in an answer has `actions`: what this very user may do with it. The rules need not be repeated in the
frontend. It is a hint, not protection: the server checks everything again when the action is made.

## Errors

All errors look the same. Each has:

- `code`, a constant code for programs: the frontend decides by it what to do;
- `detail`, a text in Russian that can be shown to a person;
- `errors`, what to fix in each field, when the fields are the reason.

The texts are in `Resources/errors.yaml` and can be corrected without touching the code. About an internal error the
user is told only that it happened, and the details go to the log of the server: they may hold what others should
not see.

## Deleting

A deleted record is not erased. It is marked and disappears from every list. Old data and the audit log may point to
it, and they have to stay understandable.

- A record used by others cannot be deleted. A subject that is in a curriculum, for example.
- A deleted record cannot be linked to again.
- The name of a deleted record is free: a new one can take it.

`EntityLifecycleInterceptor` and `ReferenceGuard` see to it. They work at every save, so a new section gets these
rules by itself.

## Changes at the same moment

When a rule says "only if it is free", two requests of the same second could both find it free. In the schedule and
grades such changes go one after another: the second request waits for the first to finish (`TransactionLock`).
Against equal records, such as two groups of the same name, there are unique indexes in the database.

Deleting works the same way: while one request deletes a faculty, another cannot add a department to it, and the other
way round (`ReferenceLocks`). Otherwise the department would be left without its faculty. Those who only refer to the
same record do not wait for each other.

## Dates and time

Moments are stored and sent in UTC, and the frontend turns them into local time. The dates of classes are plain dates
without a time zone, always as YYYY-MM-DD: the server refuses anything else, so as not to mix up the day and the month.
"Today" is counted in the time zone of the university, which is in the settings: otherwise it would still be yesterday
during the local night.

## The database

Tables and columns have Russian names, the code is in English. Only the numbered scripts in `db/` change the
structure: they can be read in full, and every server ends up with the same database. The mapping of the code to the
tables is written by hand, and the test `SchemaTests` compares it with a real database.

## Tests

Most tests send real HTTP requests and work with a real SQL Server, in a database of their own. This checks the whole
way of a request together with the rights. The names of the tests are written as rules: when it is not clear how the
system should behave, they can be read as a list.
