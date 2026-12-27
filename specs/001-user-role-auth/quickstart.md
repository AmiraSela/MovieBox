# Quickstart: Authentication and Role-Based Movie Access

This guide covers local validation and setup. It does not deploy to Azure or create cloud
resources.

## Prerequisites

- .NET 10 SDK.
- The feature implementation and the `tests/MovieBox.Tests` xUnit project.
- A disposable SQLite database for migration verification.
- Owner-controlled local credentials if manually testing the initial Admin account.

## Safe Migration Validation

An existing pre-Identity `moviebox.db` may predate EF migrations. The first migration,
`20261220191923_InitialMovieCatalog`, represents the current Movies table; the
`20261220192053_AddIdentitySchema` migration adds Identity tables. Never run the baseline
as a table-creation migration against an existing, unstamped `moviebox.db`.

For an existing database:

1. Stop the application and make a timestamped backup of `moviebox.db`.
2. Copy the database to a disposable file and verify that `Movies` has the same columns,
   types, nullability, primary key, and rows expected by the baseline migration.
3. On the disposable copy only, create `__EFMigrationsHistory` and record the baseline
   as applied:

   ```sql
   CREATE TABLE "__EFMigrationsHistory" (
       "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
       "ProductVersion" TEXT NOT NULL
   );
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261220191923_InitialMovieCatalog', '10.0.16');
   ```

4. Point `ConnectionStrings__MovieBoxConnection` at the disposable copy and run
   `dotnet ef database update --project .\MovieBox.csproj`. This must apply only the
   additive Identity migration.
5. Compare movie counts, IDs, and every field value before and after. Keep the original
   database untouched if the schema comparison or data comparison fails.
6. Only after verifying the disposable procedure, back up and schema-check the retained
   local database before recording the same baseline row there. The application startup
   then applies the additive Identity migration.

For a new empty database, run the migrations in order without manually recording a
baseline. Never drop or recreate a retained database.

### Verified Migration Result

The migration procedure was tested on a disposable copy of the existing SQLite
database. Its Movies schema matched the baseline; all 3 records (IDs 1, 2, and 5) and
their field values were unchanged after the Identity migration. The copy recorded the
baseline and Identity migrations and contained 7 Identity tables. The verification did
not modify the retained database.

To list migrations:

```powershell
dotnet ef migrations list --project .\MovieBox.csproj
```

Do not use EF Core's idempotent migration-script option for SQLite. Review generated
migrations and validate them on a disposable database before applying them to a retained
database.

## Automated Validation

From the repository root, restore, build, and run the xUnit suite:

```powershell
dotnet restore
dotnet build .\MovieBox.csproj
dotnet test .\tests\MovieBox.Tests\MovieBox.Tests.csproj
```

Expected results:

- Registration creates a `User` account, supports valid emails containing apostrophes,
  rejects invalid/duplicate inputs in Albanian, and never accepts a submitted Admin role.
  A simulated role-assignment exception rolls back the new account.
- Login, generic invalid-credential feedback, logout, and lockout behavior match the
  documented account flow.
- Visitors and Users can view the catalog; only Admins can create, edit, or delete.
- Unauthorized direct requests make no movie changes.
- Migration tests preserve all movie values in a disposable copy.

## Manual Browser Validation

1. Initialize local User Secrets and set a unique Admin email/password. Never place
   credentials in source control:

   ```powershell
   dotnet user-secrets init --project .\MovieBox.csproj
   dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project .\MovieBox.csproj
   dotnet user-secrets set "BootstrapAdmin:Password" "<unique-password-of-at-least-12-characters>" --project .\MovieBox.csproj
   ```

   Configure both values together. The startup initializer creates the Admin only when
   both are present; public registration always assigns the `User` role.
2. Start the app locally with `dotnet run --project .\MovieBox.csproj`.
3. As a visitor, verify that the existing movie list and details remain accessible and
   that write controls are absent.
4. Register an account; verify it is a User, sign in, browse, and sign out.
5. As that User, attempt a direct create/edit/delete request; verify Albanian denial and
   no data change.
6. Sign in as the provisioned Admin; verify movie CRUD and existing movie data.
7. Verify account, validation, sign-in, and access-denied messages are Albanian.

Remove any one-time bootstrap secret from local configuration after the Admin account is
created. No Azure deployment or resource is part of this validation.

### User-Reported Usability Result

For SC-005, the user reports that all 10 first-time participants completed registration,
sign-in, and sign-out without assistance within five minutes. Individual times were not
recorded. This manual report is not an automated test result; see
[usability-test-template.md](./usability-test-template.md).
