# Announcements, documents and bells

**English** | [Русский](../ru/public-page.md)

The page that everyone sees: news, the rules of the university and the times of classes. It needs only signing in, there
is no separate permission.

## Announcements

An announcement is a title and a text. Once saved, everyone sees it. There are no drafts, no dates of showing and no
addressees.

New ones come first. The date of creation decides the place in the list, so a corrected typo does not lift an old
announcement to the top.

## Normative documents

A document is a title, a description and one file: a regulation, an order, a sample application.

- **A document cannot be created without a file.** A change may come without one, and then the current file stays.
- **The list has no files**, only their names and sizes. Otherwise the page with the list would download all of them.
- **Only ordinary documents and pictures can be uploaded**, and their size is limited. Programs and web pages are not
  accepted: many people will download the file, and it must do no harm.
- **The server tells the kind of a file by its extension and compares it with the first bytes.** It does not trust what
  the browser sent, and a program renamed to PDF does not pass. A downloaded file is saved to disk instead of being
  opened inside the site.

The files are in the database with the rest of the data. So one backup has everything, and there is never a document
whose file is lost.

## Bells

The times of classes are the same for the whole university. There are at most five pairs a day. Their rules are described in the [schedule](schedule.md),
where they are used.

## Who may do what

| Who | Announcements and documents | Bells |
|---|---|---|
| Any signed-in user | Reads and downloads | Reads |
| Administrator, academic office | Publish, change, delete | Change |

Announcements and documents share one permission, because the same people look after them. The bells are changed by
those who make the schedule.

## How the code does it

| Where | What it does |
|---|---|
| `AnnouncementService` | Announcements |
| `NormativeDocumentService` | The list of documents and downloading |
| `NormativeDocumentCommandService` | Uploading, changing, deleting |
| `DocumentFileRules` | Which files may be uploaded |

Documents come as a form with a file, not as JSON, so their controller is written apart from the common one.

The rules are checked by the tests in `UniversityManagement.Api.Tests/Information`.
