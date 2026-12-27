# Research: Identity and Existing SQLite Adoption

## 1. Authentication and Role Management

**Decision**: Use ASP.NET Core Identity with its EF Core stores for account creation,
password hashing, sign-in cookies, lockout, and role membership. Enable the two exact
roles `Admin` and `User`. Use Identity's managers rather than implementing credential
storage or password verification.

**Rationale**: Identity is the supported ASP.NET Core account and role system and
integrates with EF Core persistence. Its role services support declarative authorization
on MVC controllers and actions. This avoids custom security code and fits the existing
ASP.NET Core 10 application.

**Alternatives considered**: A custom user/password table and custom cookie logic were
rejected because they duplicate security-sensitive framework behavior. External sign-in
providers were rejected because they are outside the feature scope.

**Sources**:

- [Introduction to Identity on ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0)
- [Role-based authorization in ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/security/authorization/roles?view=aspnetcore-10.0)

## 2. MVC UI and Authorization Boundary

**Decision**: Keep the existing MVC and Bootstrap UI. Add a small MVC account controller
and Albanian views that use Identity's user and sign-in managers. Keep movie list and
details public, and require `Admin` authorization on every GET and POST action that
creates, edits, or deletes a movie. Hide write links from non-Admins, but rely on
server-side authorization to reject direct requests.

**Rationale**: This preserves the current public catalog and standard MVC structure while
keeping the account flow small and consistent with the project. MVC role authorization
supports controller- or action-level restrictions. The existing write POST actions
already use anti-forgery validation, which must remain in place.

**Alternatives considered**: Scaffolding all Identity UI pages is supported, but would
add a separate Razor Pages UI surface and more generated files than this MVC application
needs. Hiding buttons without server-side authorization was rejected as insecure.

**Sources**:

- [Create an MVC app with Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0)
- [Role-based authorization in ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/security/authorization/roles?view=aspnetcore-10.0)

## 3. Role Initialization and Credential Safety

**Decision**: Ensure `Admin` and `User` roles exist through an idempotent initializer.
Public registration assigns `User` after successful account creation and does not accept
role input. Provision the initial Admin only from owner-controlled credentials supplied
through User Secrets during local setup or protected environment configuration; do not
store credentials in source control. Enable failed-attempt lockout when calling the
Identity sign-in manager and retain Identity's standard lockout settings unless later
requirements justify a change.

**Rationale**: Registration must never become an elevation path. Identity exposes role
services and configurable password, lockout, and cookie settings. The documentation
notes that failed sign-ins are not counted toward lockout unless the sign-in operation
enables it.

**Alternatives considered**: Hard-coded default Admin credentials and a public
administrator-registration option were rejected. A user-facing role-management screen
was excluded because the specification only defines initial Admin provisioning and
automatic User assignment.

**Sources**:

- [Configure ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0)
- [Role-based authorization in ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/security/authorization/roles?view=aspnetcore-10.0)

## 4. Migration from `EnsureCreated()` Without Movie Loss

**Decision**: Do not drop or recreate `moviebox.db`, and do not call `EnsureCreated()`
alongside migrations. Back up the current SQLite file and verify its `Movies` schema.
Create a baseline migration representing the current movie schema. For an existing
database created by `EnsureCreated()`, mark that baseline as already applied only after
the schema comparison succeeds; then apply a separate migration that adds Identity
tables. A new database applies the baseline and Identity migrations in order. Verify this
process on a disposable copy before using the actual database.

**Rationale**: Before implementation, the repository called `EnsureCreated()` and had no migrations.
EF Core documents that `EnsureCreated()` and migrations do not work well together and
that moving from one to the other is not seamless. Dropping and recreating is the
simplest generic transition, but is expressly incompatible with preserving the user's
movie data. SQLite also does not support EF Core's generated idempotent migration
scripts, so migration execution must use a known database state.

**Alternatives considered**: Dropping and recreating the database was rejected because it
would lose movie data. Blindly running the first generated migration against the existing
file was rejected because the `Movies` table already exists and migration history does
not. Conditional, hand-written table creation was rejected as harder to verify than an
explicit baseline.

**Sources**:

- [EF Core Create and Drop APIs](https://learn.microsoft.com/en-us/ef/core/managing-schemas/ensure-created)
- [Applying EF Core migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)

## 5. Albanian Validation and Authentication Messages

**Decision**: Keep account forms in the existing Albanian UI. Provide Albanian
validation messages for registration and login, map Identity validation errors to
Albanian descriptions, and use the specification's generic Albanian invalid-credentials
message for all failed sign-ins. Configure the specified 12-character password minimum
without adding character-class requirements. Use the existing Bootstrap 5.3.3 styles
rather than adding another UI framework.

**Rationale**: The constitution requires Albanian UI and validation text. Identity allows
password and lockout options to be configured, while ASP.NET Core supports localized
application content and validation. The specification intentionally uses one language,
so a small set of explicit Albanian messages is simpler than introducing a multilingual
resource system.

**Alternatives considered**: Showing framework-default English errors was rejected.
Adding multi-language localization infrastructure was rejected because no additional
language is in scope.

**Sources**:

- [Configure ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0)
- [Globalization and localization in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/localization?view=aspnetcore-10.0)

## 6. xUnit Test Strategy

**Decision**: Add one xUnit test project using the ASP.NET Core test host for a small set
of high-value end-to-end MVC checks and SQLite test databases. Cover registration role
assignment, sign-in/out, Admin-only writes, visitor/User denial without data changes,
public catalog reads, and migration preservation on a disposable pre-Identity database.

**Rationale**: Microsoft documents `WebApplicationFactory` and the test host for
integration tests and recommends limiting integration coverage to important
infrastructure scenarios. This tests the real cookie, role, MVC, and relational behavior
without adding a separate test framework.

**Alternatives considered**: Testing only controller methods was rejected because it
would not verify middleware authorization or cookies. A large test matrix for every
movie field and every route permutation was rejected in favor of focused scenarios.

**Sources**:

- [Integration tests in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0)
- [Unit testing in .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/)
