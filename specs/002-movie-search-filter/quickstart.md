# Quickstart: Validate Movie Search and Filtering

## Prerequisites

- .NET 10 SDK.
- The existing MovieBox SQLite configuration and xUnit test project.
- No migration or database update is required for this feature.

## Automated Validation

From the repository root, build the MVC app and run the complete xUnit suite:

```powershell
dotnet build .\MovieBox.csproj
dotnet test .\tests\MovieBox.Tests\MovieBox.Tests.csproj
```

The search integration tests use isolated SQLite test databases and should verify:

- Partial title and genre matching, whitespace trimming, and case-insensitive matching.
- All, watched, and unwatched status choices.
- AND behavior when filters are combined.
- Reset returning the complete list with filters cleared.
- Albanian validation and no-results feedback.
- Existing empty-collection behavior, year-descending order, and role-visible controls.

## Manual Browser Validation

1. Start the app using the existing local procedure:

   ```powershell
   dotnet run --project .\MovieBox.csproj
   ```

2. Open the public movie list and search by part of a title, then by part of a genre.
3. Select each watched-status option and combine it with a title or genre term.
4. Verify that every result meets all selected criteria and remains ordered by release
   year descending.
5. Search for a nonmatching term and verify the Albanian no-results message and reset
   action.
6. Clear the filters and verify the full list and default controls return.
7. Verify visitors and Users can search, and Admin-only movie controls remain visible
   only to Admins.
8. Confirm filtering does not change stored movie records or authentication state.

Do not deploy to Azure as part of this validation.

## Verified Result

On 2026-12-20, `dotnet build .\MovieBox.csproj` succeeded with 0 warnings and 0 errors.
`dotnet test .\tests\MovieBox.Tests\MovieBox.Tests.csproj` passed all 31 tests, including
the search scenarios above. No migration or Azure deployment was performed.

For SC-005, the user reports that a fluent Albanian speaker reviewed and confirmed the
understandability of search labels, filters, actions, and no-results messages, and
reviewed validation feedback and the distinction between an empty catalog and no matching
results. This manual report is separate from the automated results above.
