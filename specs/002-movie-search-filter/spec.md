# Feature Specification: Movie Search and Filtering

**Feature Branch**: `[002-movie-search-filter]`

**Created**: 2026-12-20

**Status**: Implemented

**Input**: User description: "Implement search by title, genre and watched status filters, reset filters and Albanian messages. Preserve authentication and sorting."

## Clarifications

### Session 2026-12-23

- Q: How should we manually check whether the movie-search labels and feedback are understandable in Albanian, without changing the existing success criterion? → A: A fluent Albanian speaker reviews the rendered filter labels, choices, actions, validation, and distinct empty/no-results messages; no usability result is implied.

## User Scenarios & Testing

### User Story 1 - Find Movies by Title or Genre (Priority: P1)

As a visitor or signed-in user, I want to narrow the movie list by title or genre so I can quickly find films in the collection.

**Why this priority**: Finding a particular movie is the main value of this feature.

**Independent Test**: Search for a partial title and a partial genre separately and verify that each result matches the selected term.

**Acceptance Scenarios**:

1. **Given** a collection with several movies, **When** a visitor enters part of a title and searches, **Then** only movies whose titles contain that term are shown.
2. **Given** a collection with several genres, **When** a visitor enters part of a genre and searches, **Then** only movies whose genres contain that term are shown.
3. **Given** a title or genre term with different letter casing or surrounding spaces, **When** the visitor searches, **Then** matching is case-insensitive and ignores surrounding spaces.

### User Story 2 - Filter by Watched Status (Priority: P1)

As a visitor or signed-in user, I want to show watched movies, unwatched movies, or all movies so I can focus on the films relevant to me.

**Why this priority**: Watched status is a key attribute of the existing movie collection and supports a common browsing task.

**Independent Test**: Choose each watched-status option and verify that the list contains only the matching movies, or all movies for the default option.

**Acceptance Scenarios**:

1. **Given** movies with both watched and unwatched statuses, **When** the visitor selects watched, **Then** only watched movies are shown.
2. **Given** movies with both watched and unwatched statuses, **When** the visitor selects unwatched, **Then** only unwatched movies are shown.
3. **Given** any collection, **When** the visitor chooses all movies or leaves the status filter at its default, **Then** watched status does not restrict results.

### User Story 3 - Combine and Reset Filters (Priority: P1)

As a visitor or signed-in user, I want to combine filters and clear them easily so I can refine or restart my search without losing access to the full collection.

**Why this priority**: Combined filters make searches useful for larger collections, while reset makes the feature easy to recover from.

**Independent Test**: Apply title, genre, and watched-status criteria together, verify that every result satisfies all active criteria, then reset and verify the full sorted collection returns.

**Acceptance Scenarios**:

1. **Given** multiple active filters, **When** the visitor searches, **Then** only movies satisfying every active filter are shown.
2. **Given** active filters, **When** the visitor resets them, **Then** all movies return and the filter controls show their default values.
3. **Given** active filters that match no movies, **When** the visitor searches, **Then** an Albanian no-results message appears and the visitor can reset the filters.
4. **Given** an empty collection with no active filters, **When** the visitor opens the list, **Then** the existing Albanian empty-collection message remains distinct from the filtered no-results message.

### Edge Cases

- Blank or whitespace-only title and genre terms behave as if those filters were not set.
- Matching is case-insensitive and uses partial terms; an empty search does not hide any movies.
- Title and genre terms longer than the corresponding movie field limit receive Albanian validation feedback instead of being silently truncated.
- An unrecognized watched-status choice receives Albanian validation feedback and does not change movie or account data.
- When filters are combined, all active criteria must match the same movie.
- Search results remain ordered by release year descending, including when filters are cleared.
- Visitors, Users, and Admins can browse filtered results; existing Admin-only movie-management controls and server-side authorization remain unchanged.
- Filtering never changes movie data, account roles, or authentication state.
- No matching results and an empty unfiltered collection display separate Albanian messages.

## Requirements

### Functional Requirements

- **FR-001**: The movie list MUST provide a title search and a genre search.
- **FR-002**: Title and genre searches MUST match partial terms without regard to letter casing and MUST ignore leading and trailing spaces.
- **FR-003**: The movie list MUST provide watched, unwatched, and all-movies status choices, with all movies selected by default.
- **FR-004**: When more than one filter is active, a movie MUST be included only when it satisfies every active filter.
- **FR-005**: The visitor MUST be able to clear all active filters and return to the complete movie list.
- **FR-006**: Filtered and unfiltered movie lists MUST retain the existing release-year-descending order.
- **FR-007**: When active filters match no movies, the list MUST display an Albanian no-results message and offer a way to clear the filters.
- **FR-008**: When the collection itself is empty and no filters are active, the existing Albanian empty-collection message MUST remain visible.
- **FR-009**: Filter labels, actions, choices, and search feedback MUST be in Albanian.
- **FR-010**: Search and filtering MUST be available to visitors and signed-in Users and Admins without changing existing sign-in, role checks, or Admin-only movie-management permissions.
- **FR-011**: Applying or clearing filters MUST NOT create, edit, or delete movies or alter account data.
- **FR-012**: Title and genre search terms MUST respect the existing maximum lengths for their corresponding movie fields and show Albanian validation feedback when a term is too long.
- **FR-013**: An unrecognized watched-status value MUST show Albanian validation feedback and MUST NOT silently be treated as a different selected status.

### Key Entities

- **Movie**: A movie in the existing collection, with a title, genre, release year, and watched status used to match the requested criteria.
- **Search criteria**: Optional title and genre terms and a watched-status choice used to narrow the visible collection; criteria do not change stored movie data.

## Success Criteria

### Measurable Outcomes

- **SC-001**: In all tested title and genre searches, every displayed movie matches the entered term and no nonmatching movie is displayed.
- **SC-002**: Each watched-status choice displays exactly the movies matching that choice.
- **SC-003**: Combined filters display only movies satisfying all active criteria, and clearing filters restores the complete collection.
- **SC-004**: Filtered and reset results retain the existing release-year-descending order.
- **SC-005**: All filter controls and no-results feedback are understandable in Albanian, while the existing empty-collection state remains distinct.
- **SC-006**: Visitors, Users, and Admins retain their existing browse and movie-management access after search is added.

## Assumptions

- Title and genre filters use partial, case-insensitive matching after trimming surrounding whitespace.
- Watched status has three choices: all movies, watched, and unwatched; the default is all movies.
- Multiple active filters are combined so that every criterion must match.
- Search terms use the existing maximum lengths of their corresponding movie fields.
- Search and filtering apply only to the existing movie collection and do not add or modify movie records.
- Existing movie sorting and authentication behavior are the source of truth and remain unchanged.
