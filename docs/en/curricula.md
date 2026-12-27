# Curricula and teaching load

**English** | [Русский](../ru/curricula.md)

What students learn, for how many hours, who teaches it and in which semester. The schedule, the statements and the
load of teachers take their data from here.

## Main ideas

- **A curriculum** is the list of subjects for one intake: a specialty, a year of admission and a form of study.
- **A curriculum item** is a subject in one semester of the curriculum: the hours by kind of work, the control form and
  whether there is a coursework. A subject that lasts two semesters is there twice.
- **An academic year and a semester** are a calendar with dates. A year has two semesters.
- **An assignment** says who teaches a group one kind of hours of an item, such as the lectures.
- **A stream** is one lecture for several groups.
- **A subgroup** is half of a group, for classes where everybody would not fit, such as labs.

## How a group gets its curriculum

A group is not attached to a curriculum: the system finds the one with the same specialty, year of admission and form of
study. There can be only one such curriculum. So nobody can teach a group by a wrong one.

## How a semester of the curriculum gets its dates

In a curriculum the semesters go one after another: 1, 2, 3 and so on. The year of admission gives them dates: semesters
1 and 2 fall into the academic year that started in the year of admission, 3 and 4 into the next one.

| Semester of the curriculum | Course | Academic year for the intake of 2026 | Semester of the year |
|---|---|---|---|
| 1 | 1 | 2026/2027 | 1 |
| 2 | 1 | 2026/2027 | 2 |
| 3 | 2 | 2027/2028 | 1 |

Nobody has to count this: when a teacher is assigned, the system finds the semester itself. If it has not been entered
yet, the system says so.

Academic years do not overlap, a semester lies inside its year, and the first one ends before the second begins.
Otherwise one date could belong to two semesters.

## Assignments

It is not a subject that is assigned to a teacher but each kind of hours: one can give the lectures and another the
practice. The rules:

- the specialty, year and form of study of the group and the curriculum have to match;
- only hours that the curriculum has can be assigned;
- one kind of hours goes either to the whole group or to each subgroup once, so the same cannot be assigned twice;
- hours of self-study cannot be assigned: nobody teaches them.

### A stream

The groups of a stream listen to a lecture together, so they have one teacher and the same number of lecture hours. When
the teacher changes for one group, it changes for the whole stream. Only lectures have streams.

### Who is in which subgroup

The list of a subgroup belongs to the assignment: a group can be split one way for English and another way for labs. A
student is in only one of the two subgroups of the same classes.

- **Splitting in halves** takes one button: the first half by the alphabet goes to the first subgroup, the rest to the
  second. Those who are already placed are not moved.
- To move a student to the other subgroup, first remove them from the old one.
- While the list is empty, the journal shows the whole group.

The dean's office splits the group: it knows its students. The academic office only decides that there are subgroups.

## The load

The load is the sum of the hours a teacher is assigned to in an academic year or one semester. Hours of different years
are not added up, so the year is always given.

- A lecture to a stream counts once, however many groups listen: the teacher gives it once.
- Each subgroup counts separately: the class is given twice.
- This is the plan. How many classes were really held is shown by the [report on load](reports.md).

## What cannot be changed

Assignments stand on the curriculum, and the schedule and grades stand on assignments. So the lower records hold the
upper ones:

| What | When it cannot change | What still can |
|---|---|---|
| The specialty, year and form of a curriculum | Teachers are assigned to its items | The name |
| The subject and semester of an item | Teachers are assigned to it | The hours, but assigned ones not to zero |
| The control form, dropping the coursework | The subject already has a statement | |
| All of an assignment but the stream | There is a schedule, an assessment or a subgroup list | The teacher |
| The stream of an assignment | There is a schedule | |
| The year and number of a semester | There are assignments in it | The dates |
| The dates of a semester | Classes would fall outside it or change their week number | |

When the teacher changes, their future classes go to the new one. See the [schedule](schedule.md).

A curriculum is deleted together with its items, but only before teachers are assigned.

## Who may do what

This is what the role itself gives; one person can also get a [personal permission](access.md).

| Role | Curricula | Assignments and load | Subgroup lists |
|---|---|---|---|
| Administrator | Everything | Everything | Everything |
| Academic office | Manages | Manages | Reads |
| Dean's office | Reads all | Assignments of its faculty's groups, load of its teachers | Manages for its groups |
| Teacher | Reads all | Reads their own | Reads for their own classes |
| Student | Reads the one of their group | No access | No access |

Academic years and semesters are part of the dictionaries: everyone sees them, the administrator and the academic office
change them.

## How the code does it

All the code of the topic is in the `Curricula` folders.

| Where | What it does |
|---|---|
| `CurriculumService`, `CurriculumItemService` | Curricula and their items |
| `AcademicYearService`, `SemesterService` | The calendar |
| `TeachingAssignmentService` | Assignments |
| `TeachingAssignmentRules` | What an assignment has to match; finds the semester by the year of admission |
| `LectureStreams` | One teacher and equal hours for a stream |
| `SubgroupService` | Subgroup lists and splitting in halves |
| `TeachingLoadService`, `PlannedHours`, `TeachingLoadCalculator` | The load |
| `CurriculumScope` | Which curricula a permission opens |

The rules are checked by the tests in `UniversityManagement.Api.Tests/Curricula`, and subgroups by `SubgroupTests`.
