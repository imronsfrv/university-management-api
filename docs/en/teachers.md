# Teachers

**English** | [Русский](../ru/teachers.md)

The card of a teacher, their personal data and documents. Which subjects they teach is described in
[curricula and load](curricula.md).

## The card

A card has two parts:

- **work**: name, department, position, rate, specialization, degree, title, phone and email. Those who make the
  schedule and curricula need it;
- **personal**: date of birth, address, marital status and the like. The teacher and those who keep the cards see it.

The list has only work cards for everyone. The field `access` says what of the personal part is open.

**The rate** says what part of a full-time job the person does: 1 is full-time, 0.5 is half. It cannot be above one and
a half. The system does not compare the rate with the load but shows them side by side for a person to decide.

A teacher belongs to one department, and through it to a faculty. They can teach groups of any faculty.

## Who may do what

This is what the role itself gives; one person can also get a [personal permission](access.md).

| Role | Work card | Personal data | Documents and scans |
|---|---|---|---|
| Administrator, academic office | Manage | Manage | Manage |
| Dean's office | Reads all | No | No |
| Teacher | Reads their own | Reads their own | Reads their own |
| Student | No access | No | No |

Teachers change nothing in their card: the academic office is responsible for it. A student sees the name of their
teacher in the schedule.

## Documents

The rules are the same as for [students](students.md): one scan for a document, the kind of a file is told by its
content, and a document cannot be moved to another person.

## Deleting

A teacher cannot be deleted while assignments, the schedule, held classes, grades or an account point to them. So only
a record entered by mistake is deleted, together with its documents. When a person leaves, their account is disabled
and their subjects go to somebody else.

## How the code does it

| Where | What it does |
|---|---|
| `TeacherService` | The list, the card, changing and deleting |
| `TeacherScope` | Which teachers a permission opens: all, a faculty, one's own |
| `TeacherDocumentService`, `TeacherDocumentCommandService` | Documents and scans |

The rules are checked by the tests in `UniversityManagement.Api.Tests/Teachers`.
