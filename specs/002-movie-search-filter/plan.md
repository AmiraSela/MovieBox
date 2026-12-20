# Implementation Plan: Movie Search and Filtering

**Branch**: `002-movie-search-filter` | **Date**: 2026-12-20 | **Spec**: [spec.md](./spec.md)

## Summary

Add title, genre, and watched-status filters to the existing public movie list, with
combined filtering, a reset action, and Albanian validation/no-results feedback. Keep
the current descending-year ordering and the existing authentication and Admin-only
write rules. Use the existing MVC, SQLite, Bootstrap, and xUnit projects; no database
schema change or new dependency is required.

## Technical Context

**Language/Version**: C# with .NET 10 (`net10.0`).

**Primary Dependencies**: Existing ASP.NET Core MVC, EF Core SQLite 10.0.16, Bootstrap
5.3.3, xUnit, and ASP.NET Core test-host support. No new package is planned.

**Storage**: Existing SQLite `moviebox.db` and `MovieBoxContext`; search criteria are
request/view state only and are not persisted.

**Testing**: Extend `tests/MovieBox.Tests` with focused MVC integration tests using its
isolated SQLite test databases and test authentication handler.

**Target Platform**: Existing ASP.NET Core 10 MVC application.

**Project Type**: Single-project MVC web application with a separate xUnit project.

**Performance Goals**: Maintain the current interactive movie-list behavior for the
existing small catalog. No separate latency target is specified.

**Constraints**: Do not add migrations or alter stored movie data. Keep search public,
retain Admin-only movie writes, preserve year-descending ordering, use English
identifiers, and provide Albanian UI and validation messages. Trim input and enforce
search-term lengths consistent with the existing Movie fields.

**Scale/Scope**: One movie-list page with three filters, combined criteria, reset, and
empty-result feedback. No pagination, saved searches, or additional filtering criteria.

## Constitution Check

*Gate: evaluated before research and again after Phase 1 design.*

- **Standard MVC Architecture — PASS**: Keep filter state in a small view model, apply
  list behavior in `MoviesController`, and render the controls in the existing movie
  list view.
- **Simple, Beginner-Friendly Code — PASS**: Reuse the current list flow, direct EF
  access, and existing test factory; add no service/repository layer or package.
- **English Identifiers and Albanian Text — PASS**: New types/properties are English;
  labels, options, validation, and no-results text are Albanian.
- **Secure Access and Input Validation — PASS**: Keep `Index` public and all existing
  Admin write authorization unchanged; validate search lengths and watched-status
  choices on the server.
- **Tests and Existing Functionality — PASS**: Add integration coverage for filters,
  reset, empty states, sorting, and role-visible controls; do not change authentication
  or stored movie data.
- **Technology Constraints — PASS**: Reuse ASP.NET Core 10 MVC, EF Core 10 SQLite,
  Bootstrap, and xUnit.

**Gate result**: Pass. The feature is confined to the public list and adds no schema or
dependency changes.

## Design Decisions

1. Bind title, genre, and watched-status criteria from the movie-list GET request so
   filtering and reset remain ordinary, bookmarkable list navigation.
2. Use a `MovieSearchViewModel` to carry optional filter values, the matching movies,
   and localized validation state. The model is not persisted.
3. Keep the existing list's materialized movie collection and apply trimmed,
   `OrdinalIgnoreCase` partial matching to title and genre. This preserves Albanian
   Unicode case behavior without introducing database-specific collation setup; the
   current list already loads the catalog for display and counts.
4. Represent watched status with the allowed values `all`, `watched`, and `unwatched`.
   Validate unknown values on the server and show an Albanian message; do not silently
   reinterpret an invalid selection.
5. Apply all active criteria together, retain the existing descending-year order, and
   show a distinct Albanian no-results state only when active filters return no movies.
   Keep the existing empty-catalog message for an unfiltered empty database.
6. Preserve current public browsing and Admin-only create/edit/delete controls and
   controller guards. Filtering is read-only and does not change account or movie data.

## Project Structure

### Documentation

```text
specs/002-movie-search-filter/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── ui-contracts.md
├── checklists/
│   └── requirements.md
└── tasks.md
```

### Source Code

```text
Controllers/
└── MoviesController.cs          # Bind and apply public list filters; preserve role guards
Models/
└── MovieSearchViewModel.cs      # Filter inputs and result list; not persisted
Views/
└── Movies/
    └── Index.cshtml             # Albanian filters, reset, feedback, and existing list
tests/
└── MovieBox.Tests/
    └── MovieSearchTests.cs      # Filter, reset, empty-state, order, and access coverage
```

**Structure Decision**: Extend the existing single MVC project and its xUnit test
project. Add one list view model and one focused integration-test file. No new
application layer, endpoint family, database migration, or dependency is needed.

## Constitution Check After Design

All gates still pass. The design keeps the current MVC/SQLite architecture, uses Albanian
feedback, validates untrusted filter values, preserves authorization and sorting, and
adds focused tests without modifying the schema or saved movie records.
