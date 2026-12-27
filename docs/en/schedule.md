# Schedule and held classes

**English** | [Русский](../ru/schedule.md)

The system keeps what class is given, when, where and by whom, does not let two classes take the same place, and
remembers which classes have really been held.

## Main ideas

- **A class in the schedule** is one lesson of one group on a certain date. It is not an "every Monday" template:
  each date has a record of its own, so one day can be moved or replaced without touching the others.
- **A teaching assignment** says who gives one kind of classes of a subject to a group, for example the lectures.
  Assignments are made together with the teaching load, before the schedule.
- **A stream** is several groups that listen to one lecture together.
- **A subgroup** is half of a group. Two subgroups can have classes at the same time in different classrooms.
- **A held class** is a mark that the class took place, with its topic. Without it there is no attendance journal.
- **Bells** are the start and end of each pair (the numbered slots of the day), the same for the whole
  university.

## Adding a class

The academic office chooses an assignment, a date, a pair number and a classroom. The rest comes from the
assignment: the group, the subgroup, the kind of class and the teacher. This keeps the schedule in line with the
curriculum: a group cannot get a subject it does not have. A load with no matching lesson type (such as
"Rating") is not put into the schedule.

The date has to be inside the semester of the assignment. The number of the study week is calculated: the first
week is the one in which the semester starts.

The time of a class is not stored, it is taken from the bells each time. When the bells are moved, the time
changes in the whole schedule at once. When a bell is deleted, the class keeps its number but has no time.

## Clashes

At one time, none of these can be taken twice:

| What | When it is not a clash |
|---|---|
| A classroom | It is the same stream lecture |
| A teacher | It is the same stream lecture |
| A group | These are different subgroups |

A clash is a refusal, not a warning: the class is not saved. The answer lists everything that is taken and by
whom, so that a person can fix it all in one go instead of finding clashes one by one.

The capacity of the classroom is not checked.

## A stream lecture

There is one lecture but several groups, so it has a row in the schedule for each group. This way the schedule,
attendance and reports of a group work the same for a stream and for an ordinary class.

To keep the rows from drifting apart, everything is done to them together: a lecture added for one group appears
for all of them, and moving or removing it changes all of them. So does recording it as held.

## Moving and replacing

To move a class, or to replace its teacher or classroom, the record itself is changed. The schedule has no
"replaced" mark and no former value; who changed what can be seen in the audit log.

- When the request names no teacher, the class keeps the current one. So moving it to another day does not undo a
  replacement.
- The subject or the group of a class cannot be changed: that is a different class. Remove the old one and add a
  new one.
- A held class can be neither changed nor removed: attendance and hours are already counted from it.

**When a subject is handed to another teacher**, the classes go to the new one by themselves, but not all of them:

- classes before today and those already held stay with the former teacher: that is history;
- classes that already have a replacement do not change: somebody else gives them;
- if the new teacher is busy during even one of these classes, the whole handover is cancelled, and the answer
  shows where they are busy.

## Held classes

The teacher records that the class took place and writes its topic. The rules:

- only a class of today or of the past can be recorded; there is no deadline after which it is too late;
- the class counts for whoever was in the schedule, so for a replacement it is the one who replaced. Another
  teacher cannot be named;
- afterwards only the topic can be corrected;
- the record cannot be removed while the class has attendance marks: those are removed first.

## Who may do what

This is what the role itself gives; one person can also get a [personal permission](access.md).

| Role | Schedule | Held classes |
|---|---|---|
| Administrator | Everything | Everything |
| Academic office | Makes it | Reads all |
| Dean's office | Reads all of it | Reads those of the groups of its faculty |
| Teacher | Reads all of it | Records and reads the ones they gave |
| Student | Reads that of their own group, both subgroups | No access |

Any signed-in user reads the bells; whoever makes the schedule changes them.

A record of somebody else looks as if it did not exist. Otherwise the answer would tell that it does.

## What the schedule keeps from changing

- The dates of a semester, if classes would end up outside it or their week numbers would change.
- The group, subject, kind of classes, subgroup or stream of an assignment that already has classes.
- The kinds of classes used to make the schedule cannot be deleted at all.

## How the code does it

All the code of this topic is in the `Schedule` folders inside `Controllers`, `Services`, `DTOs`, `Validators` and
`Entities`.

The way of the request "add a class":

1. `ScheduleEntriesController` checks the permission and passes the request to the service. It has no logic.
2. `ScheduleEntryRequestValidator` checks what needs no database: the pair number is valid, a classroom is given.
3. `ScheduleLock` makes the others wait: only one change of the schedule happens at a time. Without it two
   requests of the same moment would both find the classroom free and both take it.
4. `ScheduleRules` fills in what follows from the assignment and checks the semester.
5. `LectureRows` finds the rows of the same lecture for the other groups of the stream, and
   `ScheduleEntryService` adds the missing ones.
6. `ScheduleConflicts` looks for clashes of all the rows at once.
7. Everything is saved in one transaction: the rows appear for all the groups or for none.

The rest:

| Where | What it does |
|---|---|
| `ScheduleEntryService` | The list, filters, adding, moving and removing classes; who sees which classes |
| `ScheduleHandover` | Hands future classes to a new teacher when the assignment changes |
| `LessonService` | Held classes |
| `BellService` | Bells; keeps the pairs in order and without overlaps |
| `StudyWeeks` | Counts the number of the study week |

The common order "check, save, return the record" is written once in `CrudService`; the services of this topic
only add their own rules to it. The frontend shows the edit and delete buttons by the `actions` field: for a held
class it forbids both.

The rules are checked by the tests in `UniversityManagement.Api.Tests/Schedule`: their names read as a list of rules.
