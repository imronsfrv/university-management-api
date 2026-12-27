# Attendance

**English** | [Русский](../ru/attendance.md)

Who came to a class, who was late and who missed it. The marks are put in the journal of a held class, and the system
counts the percentages.

## Main ideas

- **The journal of a class** is the list of students of one held class. Until a class is recorded as held it has no
  journal: only what took place can be marked. The [schedule](schedule.md) topic tells how a class is recorded.
- **A mark** is one of four:

| Mark | Means | Counts as attended |
|---|---|---|
| `Present` | Was there | Yes |
| `Late` | Came late | Yes |
| `Absent` | Was not there | No |
| `Excused` | Was not there for a good reason | No |

## Who is in the journal

- Those who studied in the group **on the day of the class**. A student who joined the group later does not appear in an
  old journal, and one who left stays in it.
- Those who were on academic leave that day are not listed: they do not have to come.
- When the class is for a subgroup, only the students of that subgroup. While its list is empty, the whole group is
  shown: otherwise there would be nobody to mark.
- Those who already have a mark. A mark must not disappear from view even if the student was transferred later.

## How marks are put

- There is no need to send the whole list: only the students named change, the others stay as they were.
- An empty mark removes the old one.
- `Excused` needs a reason: without it nobody knows why the absence is excused. `Late` and `Absent` may have one, and
  `Present` does not need it.
- A class with marks cannot be deleted. The marks are removed first, so that a journal does not vanish by accident.

A lecture to a stream has several journals, one for each group.

## How the percentage is counted

The percentage is the share of classes the student attended: `(present + late) / all marks × 100`.

- Only marked classes count. A class without marks lowers nobody's percentage: that is unfinished work of the teacher,
  not an absence.
- An excused absence does not count as attended, but it is shown separately.

The statistics can be seen by student, group and subject, for a semester or any dates. The [reports](reports.md) give
the same for a week, a month or a semester, and as a file.

## Who may do what

This is what the role itself gives; one person can also get a [personal permission](access.md).

| Role | What they see | What they change |
|---|---|---|
| Administrator | Everything | Any journal |
| Dean's office | The groups of its faculty | The journals of its faculty |
| Teacher | The classes they gave themselves | The journals of those classes |
| Student | Only their own marks and percentages | Nothing |
| Academic office | No access to the marks, only [reports](reports.md) | Nothing |

- The journal belongs to whoever **gave** the class. If a teacher was replaced, the substitute has the journal.
- The dean's office changes marks because that is where students bring their certificates.
- A student does not open a whole journal: it shows the absences of others. For the same reason the statistics by group
  are empty for them.

## How the code does it

All the code of the topic is in the `Attendances` folders.

| Where | What it does |
|---|---|
| `AttendanceSheetService` | The journal of one class: reading and marking it |
| `AttendanceRoster`, `ClassRoster` | Who has to be on the list |
| `AttendanceScope` | Whose marks and journals a permission opens |
| `AttendanceService` | The marks one by one, with filters |
| `AttendanceStatisticsService` | The percentages; the database counts them |
| `AttendanceTotalsDto` | The formula of the percentage itself |

The rules are checked by the tests in `UniversityManagement.Api.Tests/Attendances`.
