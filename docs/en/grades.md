# Grades, statements and debts

**English** | [Русский](../ru/grades.md)

How grades are given during the semester and at an exam, how a statement is closed, how retakes work and where debts
come from.

## Main ideas

- **An assessment** is what grades are given for. There are four kinds:

| Kind | What it is | Has a statement |
|---|---|---|
| `Current` | A mark for work during the semester | No |
| `Module` | A module, a check in the middle of the semester | No |
| `Final` | The exam or credit from the curriculum | Yes |
| `Coursework` | A coursework | Yes |

- **A statement** is the list of a group with the final results. It is filled in, closed and printed.
- **An attempt** is the first time and up to two retakes, three in all.
- **A debt** is a subject of the curriculum that a student had to pass but has not.

## What a result can be

One of these: a mark from 2 to 5, a pass or a fail, an absence. Whether it is a mark or a pass is decided by the control
form. A subject is passed with 3 or more, or with a pass.

An exam or a credit takes its control form from the [curriculum](curricula.md), and no other can be given. A coursework
can be added only if the curriculum has it. So a statement cannot disagree with the curriculum.

## When grades can be given

- Current marks and modules only on days of the semester. Exams and retakes may also come after it.
- Not before the day of the assessment: it has not taken place yet.
- Only the students named change, the others stay as they were. An empty result removes the old one.
- Once there are grades, only the name of the assessment can change: its date and control form belong to them.

## Who is on the list

- For current marks and modules, those who attend these classes on that day: the group or the subgroup.
- In a statement, the whole group except those who have already passed the subject. So only those who failed are on the
  list of a retake, and a student who passed a subject before a transfer to another group does not take it again.
- Those who are on academic leave that day are not listed.

Next to a name the statement shows the marks of the semester and their average. This is a hint for the examiner, who
decides on the final result.

## The way of a statement

1. The teacher creates an exam. A subject of a group has only one statement for each attempt.
2. The teacher gives the results. While the statement is open they can be corrected.
3. The teacher closes it. For this everybody must have a result, at least an absence: a closed statement has no empty
   rows.
4. The statement is printed. An open one can be printed too, as a blank.
5. If somebody has not passed, the teacher creates a retake. Only those students are on its list.

A closed statement cannot be changed: it is a signed document. A mistake is corrected this way: the administrator opens
the statement again, the teacher changes the result and closes it. Only the administrator can open it, so that it is not
done quietly.

A retake can be created only after a closed statement, not earlier than the date of the last attempt, and at most twice.
Once a student has a result of a retake, the attempt before it cannot become a pass: there would have been nothing to
retake.

## Debts

Nobody writes debts down: the system finds them each time. It takes the subjects of the curriculum of the group the
student is in now and looks for what has not been passed.

| Reason | When |
|---|---|
| `Failed` | The last attempt is a 2 or a fail |
| `Absent` | The student did not come to the last attempt |
| `NotGraded` | The semester is over and there is no result |

- A debt disappears by itself as soon as the subject is passed.
- Semesters before the student came are not a debt when they have no result: the student was not there yet.
- For a student on academic leave an empty result is not a debt, but a failed attempt is.
- The number of attempts left is shown. When it is zero, the system does nothing by itself: the dean's office decides.

## Statistics

Only the last attempt of each subject counts: a retake with a 4 means a 4. Current marks and modules are not included.

| Figure | What it means |
|---|---|
| Average | The average of the marks from 2 to 5. Credits are not in it |
| Success | The share of passes among all results. An absence is not a pass |
| Quality | The share of 4 and 5 among the marks |

## Who may do what

This is what the role itself gives; one person can also get a [personal permission](access.md).

| Role | What they see | What they change |
|---|---|---|
| Administrator | Everything | Everything, and opens closed statements |
| Teacher | Their own assessments, results and the debts in them | Assessments and results |
| Dean's office | The results and debts of its faculty | Nothing |
| Student | Only their own grades and debts | Nothing |
| Academic office | No access to grades, only [reports](reports.md) | Nothing |

- Current marks and modules are seen and given by whoever teaches those classes. An exam, a credit and a coursework
  belong to everyone who teaches the subject to the group: the lecturer and the teacher of the practice often hold them
  together.
- The dean's office watches the results but gives no grades: the teacher answers for them.
- If a student was transferred from another faculty, the new dean's office also sees their earlier grades.
- A result shows who gave it. When the administrator did, the teacher of the subject is written.

## How the code does it

All the code of the topic is in the `Grading` folders.

| Where | What it does |
|---|---|
| `AssessmentService`, `AssessmentRules` | Assessments and their agreement with the curriculum |
| `GradeSheetService` | The list of one assessment: reading and grading it |
| `StatementService` | Closing, opening again, retaking, printing |
| `AssessmentRoster` | Who is on the list |
| `AssessmentScope` | What a permission opens |
| `CourseResults` | What counts as passed and which attempt is the last |
| `AcademicDebtService` | Debts |
| `GradeStatisticsService`, `GradeTotalsDto` | The statistics and their formulas |
| `GradingLock` | Keeps a grade from changing while its statement is being closed |

The rules are checked by the tests in `UniversityManagement.Api.Tests/Grading`.
