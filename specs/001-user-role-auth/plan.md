# Implementation Plan: User Authentication and Role-Based Movie Access

**Branch**: `001-user-role-auth` (planned; current checkout remains `main`) | **Date**: 2026-12-20 | **Spec**: [spec.md](./spec.md)

## Summary

Add ASP.NET Core Identity to the existing MVC application, storing accounts and the
Admin/User roles in the current SQLite database. Keep movie browsing public, restrict
every movie-changing action to Admins, and provide simple Albanian registration, login,
logout, validation, and access-denied views. Preserve the existing Movies schema and
records by adopting EF Core migrations through a verified baseline rather than dropping
or recreating the database. Add a focused xUnit test project for authentication,
authorization, migration safety, and existing movie behavior.

## Technical Context

**Language/Version**: C# with .NET 10 (`net10.0`).

**Primary Dependencies**: ASP.NET Core Identity with EF Core stores; EF Core SQLite
10.0.16, matching the existing provider; EF Core design-time tooling; existing Bootstrap
5.3.3; xUnit and ASP.NET Core test-host support for integration tests.

**Storage**: Existing `moviebox.db`. `MovieBoxContext` currently contains only `Movies`;
startup calls `EnsureCreated()` and adds sample movies only when the table is empty.
There are no existing EF migrations.

**Testing**: Add one `tests/MovieBox.Tests` xUnit project. Use SQLite-backed test databases
and a test web host for the most important MVC flows. No test project currently exists.

**Target Platform**: ASP.NET Core 10 MVC web application, preserving the existing local
SQLite workflow.

**Project Type**: Single-project MVC web application with a separate test project.

**Performance Goals**: No new numeric performance target is specified. Preserve the
existing catalog's normal interactive behavior and keep authentication requests
appropriate for a small university application.

**Constraints**: Preserve existing movie records and list/detail behavior; do not combine
`EnsureCreated()` with migrations; baseline the existing schema before applying Identity
tables; use server-side Admin authorization; never accept a role from public registration;
keep user-facing and validation text in Albanian and identifiers in English; do not add
external authentication, deployment work, or unnecessary architecture.

**Scale/Scope**: Two roles; registration, login, logout, Admin-only movie writes, public
movie reads, Albanian feedback, safe schema migration, and focused xUnit tests.

## Constitution Check

*Gate: evaluated before research and again after Phase 1 design.*

- **Standard MVC Architecture — PASS**: Keep the current MVC application. Add a small
  account controller and views; keep movie authorization on the existing controller.
- **Simple, Beginner-Friendly Code — PASS**: Use Identity's built-in user, sign-in, and
  role managers. Avoid custom password storage, repository layers, and a separate
  authentication service framework.
- **English Identifiers and Albanian Text — PASS**: New types and identifiers are
  English; account forms, validation, Identity errors, and access-denied text are
  Albanian.
- **Secure Access and Input Validation — PASS**: Assign User only during public
  registration; provision Admin out-of-band from protected configuration; enforce role
  checks on every write action; retain anti-forgery validation on state-changing forms.
- **Tests and Existing Functionality — PASS**: Add xUnit coverage and validate the
  migration against a disposable copy before touching the existing database.
- **Technology Constraints — PASS**: Use ASP.NET Core 10 MVC, EF Core 10, SQLite, and the
  existing Bootstrap styling.

**Gate result**: Pass. The existing database's `EnsureCreated()` history is a migration
adoption risk, not a reason to drop or recreate data. Phase 1 requires a verified backup
and baseline procedure before migration execution.

## Project Structure

### Documentation

```text
specs/001-user-role-auth/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── ui-contracts.md
├── checklists/
│   └── requirements.md
└── tasks.md                 # Created later by /speckit-tasks
```

### Source Code

```text
MovieBox.csproj
Program.cs
Controllers/
├── MoviesController.cs      # Existing; protect all write actions
└── AccountController.cs     # New registration, login, logout, access denied
Data/
├── MovieBoxContext.cs       # Extend to the Identity context, retain Movies
└── IdentityInitializer.cs   # New idempotent role/Admin bootstrap
Models/
├── Movie.cs                 # Existing; schema and validation remain unchanged
├── ApplicationUser.cs       # New Identity user type
└── Account/
    ├── RegisterViewModel.cs
    └── LoginViewModel.cs
Views/
├── Account/
│   ├── Register.cshtml
│   ├── Login.cshtml
│   └── AccessDenied.cshtml
├── Movies/                  # Existing catalog views; hide write controls by role
└── Shared/
    └── _Layout.cshtml       # Existing Bootstrap layout; add account links
Migrations/                  # New baseline and Identity migrations
tests/
└── MovieBox.Tests/
    ├── MovieBox.Tests.csproj
    ├── AuthenticationTests.cs
    ├── MovieAuthorizationTests.cs
    └── MovieMigrationTests.cs
```

**Structure Decision**: Extend the existing single MVC project and preserve its
Controllers, Data, Models, and Views folders. Use Identity managers directly in the
account controller and a small initializer for idempotent role/admin setup. Keep one
focused xUnit project; do not add a service/repository layer or separate application
project.

## Phase 1 Design Decisions

1. Use ASP.NET Core Identity with the existing SQLite-backed context; keep the existing
   Movie entity and table unchanged.
2. Keep the movie list and details anonymous-readable. Require the Admin role on both
   GET and POST movie create/edit/delete actions. Hide those controls from non-Admins as
   a usability measure, not as the security boundary.
3. Create the Admin and User roles idempotently. Public registration creates a User and
   exposes no role field. Create an initial Admin only when owner-supplied credentials
   are provided through local User Secrets or protected environment configuration; never
   commit credentials, and remove one-time bootstrap values after use.
4. Use small MVC account forms and the existing Bootstrap layout. Configure Identity's
   password length to the specification's 12-character minimum without imposing
   additional character classes; use lockout on failed sign-in and Albanian messages.
5. Replace `EnsureCreated()` with migration-based schema management. Baseline the
   existing Movies schema only after a backup and schema comparison, then apply an
   Identity-only migration. New databases apply both migrations and receive sample movies;
   existing empty catalogs remain empty on restart.
6. Test authorization and data preservation using disposable SQLite databases. Never run
   a migration test against the user's live `moviebox.db`.

## Constitution Check After Design

All gates still pass. The plan reuses the established MVC and SQLite stack, introduces no
unnecessary layers, specifies Albanian user-facing feedback, and includes server-side
authorization, xUnit checks, and an explicit data-preservation gate. The one-time
migration baseline is justified by the existing `EnsureCreated()` database and is
necessary to meet the preservation requirement.

## Complexity Tracking

No constitution violations. No additional complexity justification is required.
