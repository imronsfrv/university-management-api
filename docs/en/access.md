# Signing in, roles and rights

**English** | [Русский](../ru/access.md)

The system knows a user by login and password, and decides what they may do by their permissions. The name of a role
opens nothing by itself: a role is a ready set of permissions.

## Signing in and tokens

After signing in the frontend gets two tokens:

- **the access token** goes with every request and lives for a short time;
- **the refresh token** gets a new pair when the first one has expired. It lives longer, so the password need not be
  typed again.

The server does not store the access token and cannot take it back. That is why it is short-lived and says only who
the user is. The rights are not in the token, they are read from the database on every request. When a person is
disabled or loses a permission, it works at once.

**A refresh token works once.** After the exchange it is dead, and a new one replaces it. If the old one comes again,
somebody has a copy of it. The system cannot tell which of the two is the real user, so it ends all their sessions and
they sign in again. Hence a rule for the frontend: never refresh with two requests at the same time.

There is one exception. The answer to an exchange may be lost: the page was closed or the connection broke. So the old
token is taken once more within ten seconds (`Auth:RefreshRetrySeconds`), and the pair that did not arrive stops
working. If somebody does use that pair, all the sessions end, as after a theft.

The database holds a hash of the token, not the token: a stolen copy of the database lets nobody in.

## Passwords

- Only a BCrypt hash is stored, and the password cannot be restored from it. A forgotten password is not reminded, a
  new one is set.
- After several wrong attempts signing in is closed for a while, even with the right password. So a password cannot be
  guessed by trying them all. An administrator can lift the lock earlier.
- A wrong password and an unknown login get the same answer in the same time. Otherwise one could find out which logins
  exist.
- That an account is disabled is said only to someone who gave the right password.
- Changing the password ends all the other sessions: if it was stolen, the thief loses access.

The lifetimes of the tokens, the number of attempts and the time of the lock are settings in `appsettings.yaml`,
sections `Jwt` and `Auth`.

## Permissions

A permission allows an action, such as "read students" or "change students". It has a scope:

| Scope | What is available |
|---|---|
| `All` | All records |
| `Faculty` | The records of one faculty |
| `Own` | One's own records |

Each section decides what "own" means. For this an account is linked to the card of a teacher or a student: for a
teacher it is their classes and subjects, for a student their group and grades.

Some permissions can only be given for everything, such as managing dictionaries: a country has no faculty.

A record outside the scope looks as if it did not exist: the answer is "not found", not "forbidden". So nobody learns
that it is there.

## Roles

| Role | What it is for |
|---|---|
| SuperAdmin | May do everything, always |
| Administrator | All sections, users and the audit log |
| Dean's office | Students, groups, attendance and results of its own faculty |
| Academic office | Structure, teachers, curricula, load, schedule, announcements |
| Teacher | Their own classes, attendance and grades |
| Student | Reads their own |

- A user can have several roles, and their permissions add up. So a teacher can be a dean too.
- The role of the dean's office is given for a faculty, and gives nothing without one. It can be given twice, for two
  faculties.
- The permissions of a role are set by the database scripts. The API only shows and assigns roles: otherwise one
  mistake in a role would change the rights of all its users at once.
- One person can get a **personal permission** on top of the roles. These only add: they cannot take away what a role
  gives.

The request "List roles" shows the exact permissions of each role.

## SuperAdmin

An ordinary administrator has all the permissions listed, while a SuperAdmin is checked before the permissions. So a
SuperAdmin cannot lose access even if the list of permissions is broken, and gets every new permission by itself.

The first SuperAdmin is created on startup when the database has no active one. The login and password come from the
secrets `Admin:Login` and `Admin:Password`.

## Managing users

**Nobody may manage a user who has rights they lack, or give out such rights.** Without this rule an employee trusted
with accounts could change the password of an administrator and sign in as them. So only a SuperAdmin manages a
SuperAdmin.

**With their own account nobody may** delete it, disable it, or change its roles, personal permissions or link to a
card. So the last administrator does not lock themselves out, and nobody adds rights to themselves. One's own password
is changed in the profile, where the current one is asked for.

- **Disabling**: the person can no longer sign in, but the account stays and can be enabled again.
- **Deleting**: the roles and permissions are taken away, the login becomes free, and there is no way back. A deleted
  user can still be read, so that the audit log shows who it was.

In both cases access is gone at once.

## The menu

After signing in the frontend gets the list of menu items. They are grouped by what a person comes to do: studies,
journal, planning, information, management and dictionaries.

An item is shown when the person has something to do there, not merely when they may read it:

- the structure of the university, the bells and the dictionaries are offered only to those who change them. Everyone
  else sees this data inside forms and filters;
- there is no section for a single record of one's own: a student's or a teacher's own card opens in the profile;
- a student is not offered the assessments: their own results are among the grades, and this list is always empty for
  them;
- announcements and documents are seen by any signed-in user.

A hidden item is a convenience, not protection: every address checks the rights itself.

## How the code does it

| Where | What it does |
|---|---|
| `AuthService` | Signing in, exchanging a token, signing out, changing the password, counting wrong attempts |
| `TokenService`, `PasswordService` | Make tokens and hashes |
| `AuthExtensions` | Checks the token and loads the rights on every request |
| `UserAccessProvider` | Collects the rights from the roles and personal permissions |
| `UserAccess` | Says whether there is a permission and for which records |
| `UserPolicy` | Who may manage whom |
| `Menu` | The menu items and the permissions they need |
| `AdminBootstrapper` | Creates the first SuperAdmin |

The permission an address needs is written above the method of the controller, `[RequirePermission]`, or for the common
methods above the class, `[ResourcePermissions]`. If it is forgotten, the API does not start
(`ResourcePermissionsConvention`), so an address cannot be left open by mistake. `Scoped = true` means that the service
can limit the records. Without it a permission for a faculty or for one's own is not enough: refusing is better than
showing too much.

The line "who may call it" in OpenAPI comes from the same attributes.

The rules are checked by the tests in `UniversityManagement.Api.Tests/Access`.
