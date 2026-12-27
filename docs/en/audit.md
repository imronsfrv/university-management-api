# Audit log

**English** | [Русский](../ru/audit.md)

The log answers "who changed what, and when". It helps to settle a dispute about a grade, to find where a mistake came
from, or to notice that somebody else is using an account.

## What is recorded

Every save makes one record: who, when and from which IP address. Inside it are all the objects that changed together,
with the old and new value of each field. A stream lecture, for example, is added for three groups at once, and in the
log it is one record with three objects.

- An added object shows the new values, a deleted one the old values, a changed one only what is different.
- If nothing has changed, there is no record.
- Reading is not recorded, only changes.
- Signing in is seen too: it saves a refresh token. For a wrong password the record has no user, because nobody knows
  who typed it.

**Secrets do not get into the log.** A password hash, tokens, photos and scans are shown as asterisks: one can see that
the field has changed, but not what is in it. Otherwise the log itself would be a place to leak from, and the files
would bloat it.

## Why it can be trusted

- The log writes itself at every save. Whoever adds a new section need not remember it.
- The record and the change are one transaction. There is no change without a trace, and no trace without a change.
- No permission lets anyone change or delete the log through the API.

Whoever can write to the database directly, around the API, does not get into the log. That is why data is not
corrected with database queries.

## How to search

Filters add up: the more of them, the fewer records.

- **Who did it** (`userId`) and **whose account was changed** (`targetUserId`) are different questions. The second one
  finds changes of the profile, password, roles and personal permissions of a person.
- The filters about an object must all match one and the same object. The list shows only the matching objects, and
  opening a record shows the whole save.
- "Today" and "this week" are counted in the time zone of the university, and a week starts on Monday. The time in the
  answer is in UTC.

The names of objects and fields are the English ones of the code: the log shows the data as it is.

## Who may read it

An administrator: the log reveals data of all sections, so there is no partial access to it.

## How the code does it

| Where | What it does |
|---|---|
| `AuditInterceptor` | Works at every save and writes the log in the same transaction |
| `AuditEntryFactory` | Turns a changed object into a record: old and new values, asterisks |
| `AuditMasked`, `AuditIgnore` | Marks on fields: hide the value, or do not show the field |
| `AuditService` | The list and the filters |
| `AuditPeriodRange` | Turns "today" and "last month" into exact limits |

The old values come from the loaded object. So the code first reads a record and only then changes it, and does not use
the bulk commands that go around this (`ExecuteUpdate`, `ExecuteDelete`) for data: the log would not see them.

The rules are checked by the tests in `UniversityManagement.Api.Tests/Audit`.
