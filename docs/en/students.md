# Students

**English** | [Русский](../ru/students.md)

The card of a student, their way from enrollment to graduation, parents, documents and photo.

## Orders: why a group cannot simply be changed

Only orders change the group and the status of a student. The card has no "group" and "status" to edit. So each change
has a number, a date and a reason, and the history shows where the student was on any day. The attendance journal and
the statements depend on it: they list those who were in the group on the day of the class.

A new student appears together with an enrollment order: there are no students without a group.

| Status | Possible order | Status after it |
|---|---|---|
| Studying | Transfer | Studying |
| | Academic leave | Academic leave |
| | Expulsion | Expelled |
| | Graduation | Graduated |
| Academic leave | Return from leave | Studying |
| | Transfer | Academic leave |
| | Expulsion | Expelled |
| Expelled | Reinstatement, into any group | Studying |
| Graduated | None | |

The rules of orders:

- **The date is not in the future.** An order works as soon as it is entered, so it cannot be entered ahead.
- **The date is not before the previous order.** Otherwise the history would not add up.
- **A group is named only for a transfer and a reinstatement.** In the other cases it is already known.
- **An order cannot be deleted.** Its number and reason, that is a typo, can be corrected. If the decision itself was
  wrong, the next order is entered.

The card of a student says which orders are possible now (`allowedMovements`), and the frontend shows only those.

## Moving to another faculty

A dean's office is responsible for the students of its faculty. Only someone who manages the other faculty too, such as
an administrator, can enroll or transfer a student there. Otherwise one dean's office could add students to another.

After an expulsion or a graduation a student stays with the faculty of their last group.

## Who sees what

A card has much personal data, so it is divided into parts. Each part has a permission of its own:

| Part | Administrator | Dean's office | Teacher | Student |
|---|---|---|---|---|
| Short card: name, group, status, phone, email | All | Its faculty | Students of their groups | Their own |
| Personal data, parents, orders | All | Its faculty | No | Their own |
| Photo | All | Its faculty | No | Their own |
| Documents and scans | All | Its faculty | No | No |
| Sensitive data: orphanhood, disability | All | Its faculty | No | No |

The administrator and the dean's office of the faculty change all of this. The academic office has no access to
students. One person can also get a [personal permission](access.md).

- The list of students has only short cards for everyone. Personal data comes when one student is opened.
- The field `access` says what exactly is open: the frontend decides by it which tabs to show.
- Sensitive data is not a part of the card and is read by a separate request, so it does not get on a screen by
  accident. An empty value means "not known", not "no".

## Documents and the photo

- A document can have one scan. It may also have none, and a scan can be removed separately.
- **The kind of a file is told by its content**, not by its name. A program renamed to `.pdf` does not pass.
- Scans are PDF, JPG or PNG, a photo is JPG or PNG. The size is limited.
- A document or a parent cannot be moved to another student: after a mistake the record is deleted and made again.

## Deleting

A student can be deleted only if entered by mistake, while there is just the enrollment order. Parents and documents
disappear too. With other orders, grades, attendance, a place in a subgroup or an account the student is expelled, not
deleted.

## How the code does it

| Where | What it does |
|---|---|
| `StudentService` | The list, the short card, personal data and `access` |
| `StudentCommandService` | Registering, changing, deleting |
| `StudentMovementRules` | The table of orders and statuses, the one shown above |
| `StudentMovementCommandService` | Enters an order and changes the group and status with it |
| `StudentScope` | Which students a permission opens: all, a faculty, one's own |
| `StudentParentService`, `StudentPhotoService`, `StudentSensitiveService` | The parts of the card |
| `StudentDocumentService`, `StudentDocumentCommandService` | Documents and scans |
| `ScanFileRules`, `StudentFileRules` | Which files may be uploaded |
| `ClassRoster` | Who was in a group on a given day; attendance and grades use it |

A place in a group is stored as a period: from which day and to which. The order, the period and the status are saved
together, so they cannot disagree. The current group is the last period.

The rules are checked by the tests in `UniversityManagement.Api.Tests/Students`.
