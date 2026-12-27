# University structure and dictionaries

**English** | [Русский](../ru/structure.md)

This is the base that the other sections stand on: whose group it is, where classes are held, which words the dropdowns
are made of.

## How it is connected

```text
Faculty → Department → Specialty → Group → Students
                     ↘ Teachers
Building → Classroom
```

Each record knows only what is right above it. A group has its specialty, and the faculty is found along the chain. So
when a department moves to another faculty, its specialties, groups and teachers move with it, and the old faculty is
not left anywhere.

The same chain decides what a dean's office sees: the groups of its faculty and everything about them.

Classrooms are not tied to faculties: everyone uses them.

## A group and its curriculum

A group has three marks by which the system finds the [curriculum](curricula.md): the specialty, the year of admission
and the form of study. The curriculum itself is not chosen for a group, so it cannot be a wrong one.

Once teachers are assigned to the group, these three cannot change: the group would move to another curriculum, and the
assignments would stay from the old one. The name and the course can change.

The course does not grow by itself. In a new academic year it is changed by hand.

## What cannot be repeated

| Record | What has to be the only one |
|---|---|
| Faculty, department, building, group | The name in the whole university |
| Specialty | Both the name and the code |
| Classroom | The number within a building: each may have a 101 |
| Record of a dictionary | The name in that dictionary |

The number of seats and the equipment help people to choose a classroom. The system forbids nothing because of them.

## Dictionaries

A dictionary is a list of words to choose from: countries, nationalities, positions, subjects, types of classrooms,
levels of education. Other records keep a link to it, not the text. A typo corrected in the dictionary is corrected
everywhere.

Three dictionaries are special, because the program relies on them:

- **Student statuses** can only be read. [Orders](students.md) change them, and the rules of orders are written for
  these four statuses.
- **Lesson types.** The types used to make the schedule are linked to hours of the curriculum. They can be renamed but
  not deleted. A type that somebody adds has no such link, and no classes can be scheduled with it.
- **Control forms.** Each one says what is given: a mark or a pass. Once a form is in use this does not change, or the
  grades already given would lose their meaning.

## Deleting

Only what nobody uses can be deleted: first the lower records, then the upper ones. For a classroom past classes count
too, and for a group its former students: their history has to stay understandable. The common rules of deleting are in
[How the system works](how-it-works.md).

## Who may do what

This is what the role itself gives; one person can also get a [personal permission](access.md).

| Role | Structure | Groups | Dictionaries |
|---|---|---|---|
| Administrator | Everything | All | Everything |
| Academic office | Manages | Reads all | Manages |
| Dean's office | Reads | Manages the groups of its faculty | Reads |
| Teacher | Reads | Reads the groups they teach | Reads |
| Student | Reads | No access | Reads |

A dean's office cannot create a group at another faculty or move its own there.

The structure is faculties, departments, specialties, buildings and classrooms. They are not divided into one's own and
others': the permission is given for the whole university.

## How the code does it

The code is in the folders `Structure` and `Dictionaries`.

| Where | What it does |
|---|---|
| `NamedItemService` | All that a record with nothing but a name needs |
| `DictionaryService` | A plain dictionary: one class for all of them |
| `ControlFormService`, `LessonTypeService`, `StudentStatusService` | The three special dictionaries |
| `GroupService` | Groups, filters, and which groups are visible to whom |
| The other services of the folder `Structure` | One for each kind of record |

A new plain dictionary needs no code in a service: a table, an entity and a controller of a few lines are enough.

Equal names are refused by unique indexes of the database, not by a check in the code: two requests at the same moment
would both pass the check.

The rules are checked by the tests in the folders `Structure` and `Dictionaries` of `UniversityManagement.Api.Tests`.
