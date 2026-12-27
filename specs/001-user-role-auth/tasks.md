---
description: "Implementation task list for MovieBox authentication and role-based movie access"
---

# Tasks: User Authentication and Role-Based Movie Access

**Input**: Design documents in `specs/001-user-role-auth/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md), [data-model.md](./data-model.md), [contracts/](./contracts/), and [quickstart.md](./quickstart.md)

**Tests**: xUnit tests are required by the specification and constitution. Add focused tests before the corresponding implementation tasks.

**Organization**: Tasks are grouped by user story and ordered by priority. US2 follows US4 so Admin CRUD is verified after server-side role restrictions are in place.

## Format

Every task uses `- [ ] T### [P?] [US#?] Description with file path`.

- **[P]** means the task can run in parallel with another task in the same phase because it edits a different file and has no unfinished dependency.
- **[US#]** maps a task to the matching user story in `spec.md`.
- Setup, foundational, and polish tasks do not carry a user-story label.

## Phase 1: Setup

**Purpose**: Add the planned Identity and xUnit project dependencies.

- [X] T001 [P] Add ASP.NET Core Identity EF stores and EF Core design-time package references in `MovieBox.csproj`, matching the existing EF Core SQLite 10.0.16 version.
- [X] T002 [P] Create `tests/MovieBox.Tests/MovieBox.Tests.csproj` with xUnit, the test SDK, ASP.NET Core MVC test-host support, and a project reference to `MovieBox.csproj`.

---

## Phase 2: Foundational

**Purpose**: Establish a safe migration path and shared Identity infrastructure before story work begins.

**Critical**: Do not drop, recreate, or migrate the user's live `moviebox.db` during these tasks. Validate schema adoption on a disposable copy.

- [X] T003 Add the design-time factory in `Data/MovieBoxContextFactory.cs` and create the pre-Identity baseline migration under `Migrations/` from the current `MovieBoxContext`; use `data-model.md#movie` as the canonical definition for `Movie.Id`, `Movie.Title`, `Movie.Genre`, `Movie.Year`, `Movie.IsWatched`, and `Movie.Notes`, and do not apply it to `moviebox.db`.
- [X] T004 Add `Models/ApplicationUser.cs` and extend `Data/MovieBoxContext.cs` to use the Identity context while retaining `DbSet<Movie>`; follow `data-model.md#account` for `Account.Id`, `Account.Email`, and `Account.UserName`.
- [X] T005 Generate a separate Identity-schema migration under `Migrations/` from the updated context and verify that it adds Identity tables without changing the existing Movies schema.
- [X] T006 [P] Add xUnit tests for disposable-database migration adoption in `tests/MovieBox.Tests/MovieMigrationTests.cs`; verify both a fresh database and an existing pre-Identity schema preserve `Movie.Id`, `Movie.Title`, `Movie.Genre`, `Movie.Year`, `Movie.IsWatched`, and `Movie.Notes` as defined in `data-model.md#movie`.
- [X] T007 [P] Add xUnit tests for idempotent role and Admin initialization in `tests/MovieBox.Tests/IdentityInitializerTests.cs`, covering `Account.RoleMembership` in `data-model.md#account` and `Role.Name` and `Role.Permissions` in `data-model.md#role`.
- [X] T008 Implement idempotent role and optional Admin initialization in `Data/IdentityInitializer.cs`; create only the `Admin` and `User` roles, assign memberships according to `data-model.md#account` (`Account.Email`, `Account.Password`, and `Account.RoleMembership`) and `data-model.md#role` (`Role.Name` and `Role.Permissions`), and read bootstrap credentials only from protected configuration.
- [X] T009 Configure Identity, cookie authentication, authorization middleware, migration application, and sample-movie seeding for new databases in `Program.cs`; replace `EnsureCreated()`, apply migrations before seeding roles or movies, preserve existing empty catalogs, and configure `Account.Password` and `Account.LockoutState` per `data-model.md#account`.

**Checkpoint**: A fresh disposable database can be initialized, an existing schema can be baselined safely, and shared Identity services are ready. No user story may bypass the migration-preservation checks.

---

## Phase 3: User Story 1 - Browse the Movie Catalog (Priority: P1)

**Goal**: Preserve public movie list and detail access, including the empty-catalog experience, while showing write controls only to Admins.

**Independent Test**: As a visitor, User, and Admin, open the movie list and a movie's details. Verify all can read the catalog, visitors and Users see no write controls, and an empty catalog displays Albanian text.

### Tests for User Story 1

- [X] T010 [P] [US1] Add integration tests for visitor, User, and Admin access to the movie list and details in `tests/MovieBox.Tests/MovieReadAccessTests.cs`.
- [X] T011 [P] [US1] Add an empty-catalog test that verifies the public list remains usable and displays its Albanian empty state in `tests/MovieBox.Tests/MovieEmptyCatalogTests.cs`.

### Implementation for User Story 1

- [X] T012 [P] [US1] Explicitly retain anonymous access to the movie list and detail actions in `Controllers/MoviesController.cs` without changing current ordering or detail behavior.
- [X] T013 [P] [US1] Show create, edit, and delete controls only to Admins while preserving public list/details and the Albanian empty state in `Views/Movies/Index.cshtml`, `Views/Movies/Details.cshtml`, and `Views/Shared/_Layout.cshtml`.

**Checkpoint**: Visitors, Users, and Admins can read the catalog; only Admins see management controls.

---

## Phase 4: User Story 4 - Enforce Role and Sign-In Restrictions (Priority: P1)

**Goal**: Reject unauthenticated and User-role attempts to perform movie-changing operations, including direct requests and role-tampering attempts.

**Independent Test**: Submit direct GET and POST requests for every create/edit/delete operation as a visitor and as a User. Verify sign-in or Albanian denial behavior and confirm no movie data changes.

### Tests for User Story 4

- [X] T014 [P] [US4] Add tests for unauthenticated direct requests to all movie create/edit/delete GET and POST actions, asserting sign-in redirects and no database changes in `tests/MovieBox.Tests/MovieAuthorizationTests.cs`.
- [X] T015 [P] [US4] Add tests for User-role direct requests and submitted role-tampering attempts, asserting Albanian denial, unchanged role membership, and no movie changes in `tests/MovieBox.Tests/MovieRoleTamperingTests.cs`.

### Implementation for User Story 4

- [X] T016 [P] [US4] Require the Admin role on both GET and POST create/edit/delete actions in `Controllers/MoviesController.cs`, preserving anti-forgery checks and leaving list/details public.
- [X] T017 [P] [US4] Add the public access-denied action in `Controllers/AccountController.cs` and its Albanian Bootstrap view in `Views/Account/AccessDenied.cshtml`.

**Checkpoint**: Direct requests cannot bypass server-side authorization; denied operations leave the catalog unchanged.

---

## Phase 5: User Story 2 - Manage Movies as an Admin (Priority: P1)

**Goal**: Confirm that Admins retain all existing movie CRUD behavior and validation after role restrictions are enabled.

**Independent Test**: As an Admin, create, view, edit, and delete a movie. Confirm successful changes appear in the list/details and existing movie validation remains intact.

### Tests for User Story 2

- [X] T018 [P] [US2] Add integration coverage for Admin create, view, edit, and delete flows in `tests/MovieBox.Tests/MovieManagementTests.cs`.
- [X] T019 [P] [US2] Add regression tests for existing movie-field behavior in `tests/MovieBox.Tests/MovieValidationTests.cs`, using `data-model.md#movie` as the canonical definition for `Movie.Id`, `Movie.Title`, `Movie.Genre`, `Movie.Year`, `Movie.IsWatched`, and `Movie.Notes`.

**Checkpoint**: Admin CRUD succeeds after the US4 access rules are applied; existing Movie validation and schema remain unchanged.

---

## Phase 6: User Story 3 - Register and Use an Account (Priority: P2)

**Goal**: Let visitors register as Users, sign in with email/password, receive generic Albanian failures, and sign out.

**Independent Test**: Register a new account, verify its User role, sign in, verify failed credentials use the same Albanian message, and sign out so the authenticated session ends.

### Tests for User Story 3

- [X] T020 [P] [US3] Add registration tests for unique email, automatic User assignment, invalid inputs, and the absence of public Admin selection in `tests/MovieBox.Tests/RegistrationTests.cs`; use `data-model.md#account` for `Account.Email`, `Account.UserName`, `Account.Password`, and `Account.RoleMembership`.
- [X] T021 [P] [US3] Add sign-in, generic invalid-credential, lockout, and logout-session tests in `tests/MovieBox.Tests/SignInTests.cs`; use `data-model.md#account` for `Account.Email`, `Account.Password`, and `Account.LockoutState`.

### Implementation for User Story 3

- [X] T022 [US3] Create `Models/Account/RegisterViewModel.cs` and `Models/Account/LoginViewModel.cs` with Albanian validation and no role-selection field, following `data-model.md#account` for `Account.Email`, `Account.UserName`, `Account.Password`, and `Account.RoleMembership`.
- [X] T023 [P] [US3] Implement registration, login, and logout actions in `Controllers/AccountController.cs` using Identity managers; assign `User` only after successful registration, use the generic Albanian login error, enable lockout on failed sign-in, and protect state-changing POSTs with anti-forgery validation.
- [X] T024 [P] [US3] Add Bootstrap registration and login forms with Albanian labels, validation feedback, and no role selector in `Views/Account/Register.cshtml` and `Views/Account/Login.cshtml`.
- [X] T025 [US3] Add registration, login, and authenticated logout links/forms to `Views/Shared/_Layout.cshtml`; submit logout as an anti-forgery-protected POST.

**Checkpoint**: A public registration creates only a User account; sign-in/out and all account feedback match the specification.

---

## Phase 7: Polish and Cross-Cutting Concerns

**Purpose**: Validate the complete feature, migration safety, and constitution compliance.

- [X] T026 [P] Update `specs/001-user-role-auth/quickstart.md` with the verified migration-baseline procedure, local Admin bootstrap steps, and test/run commands; explicitly keep the live database and Azure deployment out of automated validation.
- [X] T027 [P] Run `dotnet build .\MovieBox.csproj` and `dotnet test .\tests\MovieBox.Tests\MovieBox.Tests.csproj`; resolve failures without weakening authorization or data-preservation tests.
- [X] T028 Review changed controllers, view models, views, and initialization code for English identifiers, Albanian UI/validation/comments, role enforcement on every write action, and absence of committed credentials in `Controllers/`, `Data/`, `Models/Account/`, and `Views/`.
- [X] T029 Validate the baseline and Identity migrations against a disposable SQLite copy, compare existing movie counts/IDs/values before and after, and record the result in `specs/001-user-role-auth/quickstart.md`; do not run this verification against the live `moviebox.db`.

---

## Dependencies and Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No prerequisites. T001 and T002 can run in parallel.
- **Foundational (Phase 2)**: Requires T001 and T002; blocks every user story. T003 must
  capture the current Movie schema before T004 changes the context. T005 follows T004.
  T006 and T007 can run in parallel after T005; T008 follows T006, and T009 follows T008.
- **User Story 1 (Phase 3, P1)**: Requires Phase 2. Its controller and view changes can
  run in parallel after the two read tests are written.
- **User Story 4 (Phase 4, P1)**: Requires Phase 2 and US1, because it applies write
  restrictions to the same MVC controller whose public actions US1 preserves.
- **User Story 2 (Phase 5, P1)**: Requires Phase 2 and US4; its Admin CRUD tests prove
  authorized writes still work after access restrictions are active.
- **User Story 3 (Phase 6, P2)**: Requires Phase 2 and the US4 access-denied route; it
  follows US4 to avoid conflicts in `AccountController.cs` and the shared layout.
- **Polish (Phase 7)**: Requires all four user stories.

### User Story Dependencies

- **US1 (P1)**: No dependency on another story after Phase 2.
- **US4 (P1)**: Depends on US1's explicit public read behavior.
- **US2 (P1)**: Depends on US4's Admin-only write guards; tests confirm Admins remain able
  to manage movies.
- **US3 (P2)**: Depends on the shared Identity foundation and US4's access-denied route.

### Parallel Opportunities

- T001 and T002 can run in parallel.
- After T005, T006 and T007 can be authored in parallel. T008 and T009 are sequential
  because Program startup invokes the initializer.
- Within US1, T010/T011 and then T012/T013 are independent file groups.
- Within US4, T014/T015 and then T016/T017 are independent file groups.
- Within US2, T018 and T019 are separate test files.
- Within US3, T020/T021 are separate test files; after T022, T023 and T024 can run in
  parallel.
- In Polish, T026 and T027 can run in parallel; final review and migration acceptance
  follow them.

## Parallel Execution Examples

### User Story 1

```text
Task T010: Add public movie list/details integration tests in tests/MovieBox.Tests/MovieReadAccessTests.cs
Task T011: Add empty-catalog integration test in tests/MovieBox.Tests/MovieEmptyCatalogTests.cs
```

After both tests are ready:

```text
Task T012: Preserve explicit public access in Controllers/MoviesController.cs
Task T013: Update role-aware movie controls in Views/Movies/Index.cshtml, Views/Movies/Details.cshtml, and Views/Shared/_Layout.cshtml
```

### User Story 4

```text
Task T014: Add visitor authorization tests in tests/MovieBox.Tests/MovieAuthorizationTests.cs
Task T015: Add User role-tampering tests in tests/MovieBox.Tests/MovieRoleTamperingTests.cs
```

After both tests are ready:

```text
Task T016: Guard movie write actions in Controllers/MoviesController.cs
Task T017: Add the access-denied action and view in Controllers/AccountController.cs and Views/Account/AccessDenied.cshtml
```

### User Story 2

```text
Task T018: Add Admin CRUD tests in tests/MovieBox.Tests/MovieManagementTests.cs
Task T019: Add Movie validation regression tests in tests/MovieBox.Tests/MovieValidationTests.cs
```

### User Story 3

```text
Task T020: Add registration tests in tests/MovieBox.Tests/RegistrationTests.cs
Task T021: Add sign-in/logout tests in tests/MovieBox.Tests/SignInTests.cs
```

After the view models are complete:

```text
Task T023: Implement account actions in Controllers/AccountController.cs
Task T024: Add registration/login views in Views/Account/Register.cshtml and Views/Account/Login.cshtml
```

## Implementation Strategy

### MVP First

Complete Setup and Foundational tasks, then deliver the P1 catalog and authorization
stories (US1, US4, and US2). US1 alone only preserves current browsing behavior; a usable
authentication release also requires US3 registration/login/logout, so complete US3 before
considering the feature ready for users.

### Incremental Delivery

1. Complete Phase 1 and Phase 2; verify fresh and existing-schema migration paths on
   disposable databases.
2. Complete US1 and US4; public browsing remains available while unauthorized writes
   are denied.
3. Complete US2; verify Admin CRUD and existing movie validation still work.
4. Complete US3; verify registration, login, logout, and Albanian feedback.
5. Complete Polish checks and the quickstart validation; do not deploy as part of this
   task plan.

## Notes

- Every task uses the required checkbox, sequential ID, optional `[P]`, story label only
  for story tasks, and an explicit file path.
- `data-model.md` is the canonical source for all constrained Account, Role, and Movie
  fields; implementing tasks cite each applicable `Entity.field`.
- No Azure resource or deployment task is included.
- The checked tasks have been implemented; later convergence fixes preserve their intent.
- SC-005 manual verification: the user reports 10 of 10 first-time participants completed registration, sign-in, and sign-out without assistance within five minutes; individual times were not recorded. See `usability-test-template.md`.

## Phase 8: Convergence

- [X] T030 Accept valid email addresses rejected by Identity username validation in `Controllers/AccountController.cs` and `Program.cs`, preserving existing accounts and adding regression coverage in `tests/MovieBox.Tests/RegistrationTests.cs` per FR-001 (partial).
- [X] T031 Make account creation and User-role assignment atomic, including when role assignment throws, and add an isolated-database failure regression in `Controllers/AccountController.cs` and `tests/MovieBox.Tests/RegistrationTests.cs` per FR-003 and `data-model.md#account` (partial).
