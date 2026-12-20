# Research: Movie Search and Filtering

## Decision 1: Reuse the existing MVC movie-list request

**Decision**: Add the optional filter values to the existing movie-list GET flow and
render results in the current `Views/Movies/Index.cshtml`.

**Rationale**: The collection is already publicly readable and the current list loads
movies to render both rows and collection counts. Keeping the feature in that flow
preserves the homepage, minimizes code paths, and permits ordinary GET-based search and
reset navigation.

**Alternatives considered**:

- A new search controller or API: rejected because the feature only changes the
  existing list and does not need another endpoint family.
- Client-only filtering: rejected because results and validation should be correct on
  the server and work without relying on client-side scripting.

## Decision 2: Use a view model and non-persisted criteria

**Decision**: Add a small `MovieSearchViewModel` for optional title, genre, watched
status, and the result list. Do not add search fields to the persisted `Movie` entity or
database schema.

**Rationale**: Search criteria describe a request, not stored movie data. A view model
keeps the form, validation state, and rendered results explicit without altering
Identity or SQLite migrations.

**Alternatives considered**:

- Add filter properties to `Movie`: rejected because they are not movie data and could
  be accidentally persisted.
- Add a separate search service: rejected because the existing controller directly
  queries the context and the behavior is small.

## Decision 3: Preserve Unicode-aware case-insensitive matching

**Decision**: Trim title and genre terms and apply `StringComparison.OrdinalIgnoreCase`
partial matching to the already-loaded catalog.

**Rationale**: The existing list materializes its movies for display and counts. Using
the .NET comparison gives consistent case-insensitive matching for Albanian characters
such as `Ë` without a SQLite collation extension or a database migration.

**Alternatives considered**:

- SQLite `LIKE` or `NOCASE`: rejected because built-in case folding does not provide
  complete Unicode case-insensitive behavior.
- Add normalized database columns or a custom SQLite collation: rejected as unnecessary
  schema/configuration complexity for the current catalog.

## Decision 4: Validate watched-status choices explicitly

**Decision**: Accept only `all`, `watched`, and `unwatched`, defaulting to `all`; show
Albanian validation feedback for any other value.

**Rationale**: A simple, explicit whitelist prevents manipulated query values from being
silently treated as a valid filter and maps directly to the three user-facing choices.

**Alternatives considered**:

- Accept arbitrary values and return all movies: rejected because invalid input would be
  silently ignored.
- Bind a nullable boolean directly: rejected because invalid query values can produce
  framework-default validation text rather than the required Albanian message.

## Decision 5: Keep the current sort and authorization boundaries

**Decision**: Preserve release-year descending ordering before filtering; keep list
access public and leave all existing Admin-only movie-write guards and UI visibility
rules unchanged.

**Rationale**: Both behaviors predate search and are explicit regression constraints.
Filtering is read-only and must not broaden access to movie management.

**Alternatives considered**:

- Add sorting options or change tie ordering: rejected because neither is requested.
- Restrict filters to authenticated users: rejected because the current movie list is
  public and the feature is a read-only enhancement.
