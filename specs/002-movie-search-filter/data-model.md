# Data Model: Movie Search and Filtering

Search criteria are request/view state only. They are not stored in SQLite and do not
change the existing `Movie` or Identity schemas.

## MovieSearchViewModel

The view model carries the filter controls and the resulting list for the existing movie
index page.

| Field | Type | Required | Constraints and behavior |
|---|---|---:|---|
| `Title` | optional string | No | Trim before matching; partial, case-insensitive match. Maximum 100 characters, corresponding to `Movie.Title` in the existing movie model. |
| `Genre` | optional string | No | Trim before matching; partial, case-insensitive match. Maximum 50 characters, corresponding to `Movie.Genre` in the existing movie model. |
| `WatchedStatus` | string | No | Allowed values are `all`, `watched`, and `unwatched`; default is `all`. Any other non-empty value is invalid and receives Albanian feedback. |
| `Movies` | read-only movie list | N/A | Contains only movies matching every active criterion. Retains the existing release-year-descending order. |

## Matching Rules

- Blank or whitespace-only text criteria are inactive.
- Title and genre terms match substrings without regard to case, including Albanian
  Unicode characters.
- `all` does not filter by `Movie.IsWatched`; `watched` matches `true`; `unwatched`
  matches `false`.
- Active criteria combine with AND semantics.
- Search terms do not create or update persisted entities.

## Existing Entity

`Movie` remains unchanged. Its existing `Title` and `Genre` maximum lengths define the
corresponding search-input bounds; its `IsWatched` value provides the watched-status
criterion. No EF Core migration is required.
