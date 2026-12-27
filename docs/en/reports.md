# Reports

**English** | [Русский](../ru/reports.md)

Ready summaries for the dean's office, the academic office and the management. Each can be seen on the screen and
downloaded as a file.

## Which reports there are

| Report | What it shows |
|---|---|
| Results of groups | The results of a semester for all groups side by side |
| Table of a group | Students by subjects for one semester |
| Attendance of groups | The attendance of each group in percent for a period |
| Attendance of the students of a group | The same by student of one group |
| Teaching load | The planned hours and those really given |
| Contingent | How many students there are today, by faculty, course and form of study |
| Classroom load | Which share of the time classrooms are in use |
| Record book | Everything a student has passed, as in the paper one |
| Grade card | All attempts of a student, the averages and the debts |

Reports store nothing: they are counted from the current data each time. When a grade is corrected, the report changes
too. The rules are the same as in the topics themselves, so the figures agree with [attendance](attendance.md) and
[grades](grades.md).

## For which period

Attendance and classroom load are counted for a period. It is chosen in one of three ways:

1. a week, a month or a semester around any day; without a day, around today;
2. a certain semester;
3. two dates, both inclusive.

If several are given, the first one on this list counts. A week lasts from Monday to Sunday.

## How it is counted

**Results.** The last attempt of each subject is taken. The table of a group lists those who were in the group at the
end of the semester and those who got a result in it before they left. An empty cell means there is no result yet.

**Teaching load.** The hours of the [assignments](curricula.md) stand next to the hours of held classes. One class is
two academic hours. A lecture to a stream counts once. If a substitute gave a class, the hours are theirs: they did the
work.

**Contingent.** Those who are in a group now are counted, both studying and on academic leave, and the latter are also
shown separately. Expelled students and graduates are not in it.

**Classroom load.** The pairs in use are compared with all possible ones: five a day, six days a week. Several groups in
one classroom at the same time are one pair in use. The system knows no holidays, so they count as working days and
lower the percentage a little.

**Record book and grade card.** The book has only what is passed. The card shows everything: fails, absences and debts.

The settings say how many pairs a day has, how many days are working ones and how many hours a pair is.

## Files

- **Excel** is for further calculations: numbers and dates stay numbers and dates.
- **CSV** is for loading into another program: only the table itself, without the heading and the totals.
- **PDF** is for printing and signing.

The system names the file after the report. The statement of an exam is downloaded the same way.

In a CSV a text that looks like a formula is made harmless: otherwise somebody's record could run when the table is
opened.

## Who may do what

This is what the role itself gives; one person can also get a [personal permission](access.md).

| Role | What they see |
|---|---|
| Administrator, academic office | All reports for the whole university |
| Dean's office | All reports for its faculty |
| Teacher | Results in their subjects, attendance of their classes and their own load |
| Student | Only their own record book and grade card |

- The grades and attendance themselves are closed to the academic office, but it needs the reports on them for its work.
- A teacher does not see the contingent and the classroom load: these have no part of "their own".
- The dean's office sees the load of all classrooms: they are shared and belong to no faculty.
- The record book of a student does not open for a teacher: it has the grades of other subjects too.

The system gives the list of reports itself, only those the user may open. The frontend does not need to know roles.

## How the code does it

| Where | What it does |
|---|---|
| `Services/Reports` | One class for each report |
| `ReportCatalog` | Which reports the user may open |
| `ReportPeriods` | Turns the chosen period into two dates |
| `StudentCourses` | What the record book and the grade card share |
| `HeldHours` | The hours of held classes |
| `Services/Reports/Printing` | How a report looks on paper: columns and headings |
| `Services/Exports` | Writing Excel, CSV and PDF |
| `ReportOptions` | Settings: the name of the university, pairs, working days |

A report first becomes a common description of a document, with a heading, columns and rows, and whatever writes the
file knows nothing about reports. So a new report has all three formats at once, and a new format has all the reports.

The rules are checked by the tests in `UniversityManagement.Api.Tests/Reports`.
