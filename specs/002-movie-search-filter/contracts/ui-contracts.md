# UI Contract: Movie Search and Filtering

## Movie List

- **Route**: Existing movie-list route (`/` or `/Movies/Index`).
- **Access**: Public; existing authenticated role behavior remains unchanged.
- **Submission**: GET with optional `Title`, `Genre`, and `WatchedStatus` query values.
- **Watched status values**: `all` (default), `watched`, and `unwatched`.
- **Matching**: Trimmed, partial, case-insensitive title and genre terms; all active
  criteria must match.
- **Ordering**: Keep the existing descending release-year order.

## Controls and Feedback

| Element | Albanian text/behavior |
|---|---|
| Title label | `Titulli` |
| Genre label | `Zhanri` |
| Watched-status label | `Statusi i shikimit` |
| All status option | `Të gjithë filmat` |
| Watched status option | `Të parë` |
| Unwatched status option | `Pa shikuar` |
| Submit action | `Kërko` |
| Reset action | `Pastro filtrat`; navigates to the unfiltered movie list |
| No matching results | `Nuk u gjet asnjë film me këto filtra.` |
| Invalid watched status | `Zgjidhni një status të vlefshëm të shikimit.` |
| Title too long | `Kërkimi i titullit nuk mund të jetë më i gjatë se 100 karaktere.` |
| Genre too long | `Kërkimi i zhanrit nuk mund të jetë më i gjatë se 50 karaktere.` |

When filters are active and return no movies, show the no-results feedback and a reset
action. When the collection is empty without filters, retain the existing Albanian
empty-collection state. Keep existing Admin-only create/edit/delete controls and
server-side restrictions intact.
