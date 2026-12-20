# Data Model: User Authentication and Role-Based Movie Access

## Account

Represents a person who can register and sign in. Persisted through ASP.NET Core Identity
in the existing SQLite database.

| Attribute | Rules |
|---|---|
| `Account.Id` | Generated and managed by Identity. |
| `Account.Email` | Required, valid, unique, and used as the login identifier. |
| `Account.UserName` | Uses the email address; no separate display name is in scope. |
| `Account.Password` | Accepted only at registration/sign-in; stored as an Identity-managed password hash, never as plain text. |
| `Account.RoleMembership` | Exactly one application role: `User` or `Admin`. Public registration always assigns `User`. |
| `Account.LockoutState` | Managed by Identity after repeated failed sign-in attempts. |

### Account State and Transitions

- **Visitor → User account**: successful public registration creates the account with
  the `User` role; the visitor cannot submit or select an Admin role.
- **User account → authenticated User**: successful sign-in with valid credentials.
- **Authenticated User → signed-out User**: logout ends the current authenticated
  session.
- **Owner-provisioned Admin**: the initial Admin account is created only through
  owner-controlled configuration, not public registration.

Identity's role tables store role membership. The application policy permits one of the
two roles per account even though the framework's membership model can represent multiple
roles.

## Role

The role determines movie permissions.

| Field | Rules |
|---|---|
| `Role.Name` | Exactly `Admin` or `User`. |
| `Role.Permissions` | Admin can view and manage movies; User can view movies and details only. |

Unauthenticated visitors may also view movies to preserve the existing public catalog.
There is no public role-selection or in-app role-management flow in this feature.

## Movie

Existing entity and SQLite table. No account relationship or schema change is required.

| Attribute | Existing rule to preserve |
|---|---|
| `Id` | Generated primary key. |
| `Title` | Required; maximum 100 characters. |
| `Genre` | Required; maximum 50 characters. |
| `Year` | Required; from 1900 through 2026. |
| `IsWatched` | Boolean; defaults to false. |
| `Notes` | Optional; maximum 300 characters. |

An Admin's intentional create, edit, or delete action may change movie data. Introducing
Identity and applying migrations must not otherwise change existing movie rows or the
public list/detail behavior.

## Persistence and Migration Boundary

The existing `MovieBoxContext` currently maps `Movies` and initializes the SQLite
database using `EnsureCreated()`. The planned context will also expose Identity's user
and role data while retaining the existing movie mapping. Use a baseline matching the
current Movies schema, then a separate additive Identity migration. Existing databases
must be backed up and schema-checked before the baseline is recorded; fresh databases
apply both migrations normally.
