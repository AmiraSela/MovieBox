<!--
Sync Impact Report
Version change: uninitialized → 1.0.0
Modified principles: none (initial ratification)
Added principles: Standard MVC Architecture; Simple, Beginner-Friendly Code; English Identifiers and Albanian Text; Secure Access and Input Validation; Tests and Existing Functionality
Added sections: Technology Constraints; Development Workflow and Compliance
Removed sections: none
Follow-up TODOs: none
-->

# MovieBox Constitution

## Core Principles

### I. Standard MVC Architecture
Organize application code using standard ASP.NET Core MVC responsibilities. Controllers
coordinate requests, models represent application data and validation, and views render
the interface. Keep boundaries clear and use the established project structure.

### II. Simple, Beginner-Friendly Code
Prefer the smallest clear solution that meets the specified behavior. Avoid unnecessary
abstractions, dependencies, layers, and clever constructs. New code must be readable and
consistent with the existing project so a beginner can follow its purpose and flow.

### III. English Identifiers and Albanian Text
Use English for code identifiers, including classes, properties, methods, and variables.
Write all user-facing interface text, validation messages, and code comments in Albanian.
Keep these language rules consistent in new and changed code.

### IV. Secure Access and Input Validation
Every endpoint must have an explicit access policy. Public access must be intentional;
protected operations must require authentication, and role-restricted operations must
enforce authorization on the server. Validate untrusted input on the server; client-side
validation may improve usability but must not replace server-side checks. Present
validation messages in Albanian.

### V. Tests and Existing Functionality
Add focused xUnit tests for new or changed behavior and run the relevant tests before
considering the change complete. Preserve existing functionality by default. Changes to
existing behavior must be intentional, specified, and covered by appropriate regression
tests.

## Technology Constraints

- Use C# with ASP.NET Core 10 MVC.
- Use Entity Framework Core 10 with SQLite for application data access.
- Use Bootstrap for responsive interface styling.
- Keep the standard MVC structure and existing project conventions. A change to this
  stack or structure requires an explicit, reviewed rationale.

## Development Workflow and Compliance

- Keep changes limited to the requested behavior; do not combine unrelated refactoring
  with feature work.
- Review each change for MVC boundaries, security and authorization, server-side
  validation, Albanian user-facing text, xUnit coverage, and regressions to existing
  behavior.
- Run the relevant build and test checks before considering work complete. Report
  failures explicitly; do not treat an unverified result as success.
- If a requirement conflicts with this constitution, resolve the conflict through a
  documented amendment or an explicitly approved exception before implementation.

## Governance

This constitution governs project development and is reviewed alongside specifications,
plans, code changes, and tests. Amendments require a documented rationale and approval by
the project owner. Update the version according to semantic versioning: MAJOR for
incompatible governance changes, MINOR for new principles or materially expanded rules,
and PATCH for clarifications that do not change governance intent. Review compliance
during feature planning and code review; document and approve any exception.

**Version**: 1.0.0 | **Ratified**: 2026-12-20 | **Last Amended**: 2026-12-20
