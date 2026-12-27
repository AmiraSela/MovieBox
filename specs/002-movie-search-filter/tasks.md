---
description: "Implementation tasks for Movie Search and Filtering"
---

# Tasks: Movie Search and Filtering

**Input**: Design documents in `specs/002-movie-search-filter/`

**Prerequisites**: `spec.md`, `plan.md`, `research.md`, `data-model.md`, `contracts/ui-contracts.md`, and `quickstart.md`.

**Tests**: xUnit integration tests are required by the user request. Write each story's tests before its implementation.

**Organization**: Tasks are grouped by user story and ordered by dependency.

## Phase 1: Setup

**Purpose**: Reuse the existing ASP.NET Core MVC and xUnit projects. No new packages, database schema, or setup changes are required.

## Phase 2: Foundational

**Purpose**: Reuse the existing movie context, authentication setup, test application factory, and movie fixtures. There are no blocking foundation changes for this feature.

---

## Phase 3: User Story 1 - Find Movies by Title or Genre (Priority: P1)

**Goal**: Let public visitors and signed-in users narrow the existing list with partial title and genre terms.

**Independent Test**: Search by partial title and genre separately, including different casing and surrounding spaces; verify that only matching movies appear and existing ordering remains.

### Tests for User Story 1

- [X] T001 [US1] Add xUnit integration tests for partial title/genre matching, trimming, case-insensitive Albanian text, and overlength validation in `tests/MovieBox.Tests/MovieSearchTests.cs`.

### Implementation for User Story 1

- [X] T002 [US1] Create `Models/MovieSearchViewModel.cs` with optional title and genre criteria, an ordered movie-result collection, and Albanian validation; define `MovieSearchViewModel.Title` and `MovieSearchViewModel.Genre` and their maximum lengths according to their respective field definitions in `data-model.md#moviesearchviewmodel`.
- [X] T003 [P] [US1] Bind title/genre criteria in the public `Index` action, trim and partially match them case-insensitively, and retain descending-year ordering in `Controllers/MoviesController.cs`.
- [X] T004 [P] [US1] Add Albanian title/genre search controls and validation feedback to `Views/Movies/Index.cshtml`, retaining existing movie content and role-based management controls.

**Checkpoint**: Title and genre searches work for visitors, Users, and Admins without changing existing list ordering or management permissions.

---

## Phase 4: User Story 2 - Filter by Watched Status (Priority: P1)

**Goal**: Filter the same public list to all, watched, or unwatched movies with a safe default.

**Independent Test**: Choose each watched-status option and verify that the results contain the correct status; submit an invalid value and verify Albanian feedback.

### Tests for User Story 2

- [X] T005 [US2] Add xUnit integration tests for all/watched/unwatched results, default selection, and invalid watched-status feedback in `tests/MovieBox.Tests/MovieSearchTests.cs`.

### Implementation for User Story 2

- [X] T006 [US2] Add the `all`, `watched`, and `unwatched` selection to `MovieSearchViewModel.WatchedStatus`, default it to all, and validate allowed values with Albanian feedback, following that field's definition in `data-model.md#moviesearchviewmodel` in `Models/MovieSearchViewModel.cs`.
- [X] T007 [P] [US2] Apply the validated watched-status choice to the existing filter results without changing the existing sort in `Controllers/MoviesController.cs`.
- [X] T008 [P] [US2] Add the Albanian watched-status select and option labels to `Views/Movies/Index.cshtml`, retaining current filter values when displaying validation feedback.

**Checkpoint**: Each supported watched-status choice filters correctly; invalid values are reported in Albanian and do not modify data.

---

## Phase 5: User Story 3 - Combine and Reset Filters (Priority: P1)

**Goal**: Combine all criteria, reset them to the complete list, and distinguish no matches from an empty collection.

**Independent Test**: Apply title, genre, and status criteria together, verify AND behavior and order, reset, and check both filtered no-results and unfiltered empty-catalog states.

### Tests for User Story 3

- [X] T009 [US3] Add xUnit integration tests for combined AND filtering, reset, no-results versus empty-catalog feedback, result ordering, public access, and unchanged Admin controls in `tests/MovieBox.Tests/MovieSearchTests.cs`.

### Implementation for User Story 3

- [X] T010 [P] [US3] Compose all valid criteria and return the matching, descending-year-ordered `MovieSearchViewModel.Movies` per its definition in `data-model.md#moviesearchviewmodel`, with the correct result/validation state for combined and unmatched searches in `Controllers/MoviesController.cs`.
- [X] T011 [P] [US3] Add an Albanian reset action that returns to the unfiltered list, a distinct filtered no-results message, and the existing empty-catalog state in `Views/Movies/Index.cshtml`.

**Checkpoint**: Combined filters require every active criterion to match; reset returns the entire sorted list and all role behavior remains unchanged.

---

## Phase 6: Polish and Cross-Cutting Validation

**Purpose**: Verify documentation, security, sorting, and the complete feature.

- [X] T012 [P] Update `specs/002-movie-search-filter/quickstart.md` with the final runnable test scenarios and observed outcomes; confirm no migration or Azure deployment is needed.
- [X] T013 Run `dotnet build .\MovieBox.csproj` and `dotnet test .\tests\MovieBox.Tests\MovieBox.Tests.csproj`; fix failures without weakening the feature or existing authorization tests.
- [X] T014 Review `Controllers/MoviesController.cs`, `Models/MovieSearchViewModel.cs`, and `Views/Movies/Index.cshtml` for server-side validation, Albanian feedback, public read access, Admin-only write guards, and unchanged sorting.

---

## Dependencies and Execution Order

### Phase Dependencies

- **Setup and Foundational**: No code changes are required; the existing MVC, SQLite, authentication, and xUnit infrastructure is used.
- **User Story 1**: Independent feature base; write T001 before implementing T002-T004.
- **User Story 2**: Depends on the shared filter form and model introduced by User Story 1; write T005 before T006-T008.
- **User Story 3**: Depends on title, genre, and watched filters from the first two stories; write T009 before T010-T011.
- **Polish**: Requires all three stories.

### User Story Dependencies

- **US1 (P1)**: No dependency on another feature story.
- **US2 (P1)**: Extends the shared filter view model, controller action, and view from US1.
- **US3 (P1)**: Verifies the combined behavior and reset of US1 and US2.

### Parallel Opportunities

- After T002, T003 and T004 can run in parallel because they edit the controller and view separately.
- After T006, T007 and T008 can run in parallel because they edit the controller and view separately.
- After T009, T010 and T011 can run in parallel because they edit the controller and view separately.
- T012 documentation can be updated independently of the code review after feature behavior is complete.

## Parallel Execution Examples

After the shared search model is ready:

```text
Task T003: Apply title and genre filtering in Controllers/MoviesController.cs
Task T004: Add title and genre controls in Views/Movies/Index.cshtml
```

After watched-status validation is ready:

```text
Task T007: Apply watched-status filtering in Controllers/MoviesController.cs
Task T008: Add watched-status control in Views/Movies/Index.cshtml
```

After combined-filter tests are written:

```text
Task T010: Handle combined result and validation state in Controllers/MoviesController.cs
Task T011: Add reset and no-results UI in Views/Movies/Index.cshtml
```

## Implementation Strategy

### MVP

Complete User Story 1 first to deliver useful title and genre search. Then complete User
Story 2 and User Story 3 before considering the full feature ready.

### Incremental Delivery

1. Add and fail title/genre tests, then implement the model, public list filtering, and
   Albanian controls.
2. Add and fail watched-status tests, then implement the allowed status choices.
3. Add and fail combination/reset tests, then complete reset, no-results, and empty
   collection handling.
4. Run the full build and xUnit suite, review preserved authorization and sorting, and
   validate the quickstart.

## Notes

- Every task uses the checkbox, sequential ID, optional parallel marker, story label, and explicit repository file path.
- `data-model.md` is canonical for the constrained `MovieSearchViewModel.Title`, `MovieSearchViewModel.Genre`, and `MovieSearchViewModel.WatchedStatus` properties; implementing tasks cite each constrained field explicitly.
- No migration, new dependency, Azure resource, deployment, or authentication change is included.
- SC-005 manual verification: the user reports that a fluent Albanian speaker reviewed and confirmed search labels, filters, actions, and no-results messages as understandable, and reviewed validation feedback and the empty-catalog/no-results distinction.
