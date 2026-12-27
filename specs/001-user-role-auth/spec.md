# Feature Specification: User Authentication and Role-Based Movie Access

**Feature Branch**: `main` (no feature-specific branch created)

**Created**: 2026-12-20

**Status**: Implemented

**Input**: User description: "Add registration, login, and logout with Admin and User roles; restrict movie changes to Admins; preserve movie viewing, data, and existing functionality; use Albanian error messages."

## Clarifications

### Session 2026-12-23

- Q: If two registration attempts use the same email at nearly the same time, what should the losing request show? → A: Show the existing Albanian duplicate-email message: “Ky email është përdorur tashmë.”

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Browse the Movie Catalog (Priority: P1)

Visitors, signed-in Users, and Admins can browse the existing movie list and open movie details. Keeping read-only browsing available preserves the current catalog experience.

**Why this priority**: Movie discovery is the application's existing core behavior and must remain usable while access control is added.

**Independent Test**: Open the movie list and a movie's details as a visitor and as a signed-in User; both can view the same existing catalog information without seeing movie-management controls.

**Acceptance Scenarios**:

1. **Given** movies exist, **When** a visitor opens the movie list, **Then** the current list is displayed.
2. **Given** a movie exists, **When** a visitor or signed-in User opens its details, **Then** the movie details are displayed.
3. **Given** no movies exist, **When** a visitor opens the movie list, **Then** an Albanian empty-state message is displayed without an error.

---

### User Story 2 - Manage Movies as an Admin (Priority: P1)

An Admin can create, view, edit, and delete movies, while the existing movie information remains intact unless the Admin deliberately changes or deletes a movie.

**Why this priority**: Authorized management must remain available while write access is restricted to Admins.

**Independent Test**: Sign in as an Admin and exercise each movie-management action; verify the list and details reflect successful changes.

**Acceptance Scenarios**:

1. **Given** an authenticated Admin, **When** they create a valid movie, **Then** it is added to the catalog and can be viewed.
2. **Given** an authenticated Admin and an existing movie, **When** they edit and save it, **Then** the updated details are displayed.
3. **Given** an authenticated Admin and an existing movie, **When** they confirm deletion, **Then** that movie is removed from the catalog.
4. **Given** an authenticated Admin, **When** they open the movie list or details, **Then** they can view the same catalog information available to other viewers.

---

### User Story 3 - Register and Use an Account (Priority: P2)

A visitor can register with an email address and password, sign in, and sign out. A successful public registration creates a regular User account without requiring role selection.

**Why this priority**: Users need a straightforward account flow, and automatic role assignment prevents self-granted administrative access.

**Independent Test**: Register a new account, verify it has the User role, sign in, sign out, and verify that the signed-out session no longer has authenticated access.

**Acceptance Scenarios**:

1. **Given** an unused valid email and a password meeting the displayed requirements, **When** a visitor registers, **Then** an account with the User role is created and a success message is shown in Albanian.
2. **Given** a registered account, **When** the user submits the correct email and password, **Then** the user is signed in and can browse movies.
3. **Given** a signed-in user, **When** they sign out, **Then** the authenticated session ends and the user returns to a public page.
4. **Given** an email already registered, **When** a visitor tries to register it again, **Then** no duplicate account is created and an Albanian validation message is shown.

---

### User Story 4 - Enforce Role and Sign-In Restrictions (Priority: P1)

Visitors and regular Users cannot perform Admin-only movie changes, including by navigating directly to a restricted operation.

**Why this priority**: Role restrictions must protect movie data, not merely hide management controls.

**Independent Test**: Attempt each restricted movie-changing action as a visitor and as a signed-in User; verify access is denied and the catalog is unchanged.

**Acceptance Scenarios**:

1. **Given** a visitor, **When** they request a restricted movie-changing operation, **Then** they are asked to sign in and no movie is changed.
2. **Given** a signed-in User, **When** they request a restricted movie-changing operation, **Then** access is denied with an Albanian message and no movie is changed.
3. **Given** a visitor or User, **When** they alter submitted data to claim the Admin role, **Then** their role remains unchanged and the restricted operation is denied.
4. **Given** a registered account, **When** the user submits an incorrect email or password, **Then** sign-in fails with the same generic Albanian message and does not reveal which credential was incorrect.

### Edge Cases

- A registration uses a malformed email, a missing value, a duplicate email, or a password shorter than the displayed minimum; it is rejected with Albanian feedback and creates no account.
- Two registration attempts for the same email occur at nearly the same time; at most one account is created, and the rejected attempt receives the existing Albanian duplicate-email message.
- A visitor or User submits a direct request to create, edit, or delete a movie; the request is denied and causes no data change.
- A signed-in session has ended when the user requests an Admin-only action; the user is treated as unauthenticated.
- A movie detail is requested for an identifier that no longer exists; the user sees an appropriate Albanian not-found message and no unrelated data changes.
- An existing movie list is empty; the public list remains usable and shows an Albanian empty state.
- Existing movie records are present when authentication is introduced; they remain unchanged and viewable unless an Admin deliberately edits or deletes them.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST allow a visitor to register using a unique email address and a password that meets the displayed password requirements.
- **FR-002**: The system MUST validate required registration values, email format, duplicate email addresses, and password length, and MUST display validation feedback in Albanian.
- **FR-003**: The system MUST assign every account created through public registration the User role automatically. Registration MUST NOT allow a visitor to choose or grant themselves the Admin role.
- **FR-004**: The system MUST allow registered users to sign in with their email address and password.
- **FR-005**: When sign-in fails, the system MUST display the same generic Albanian message for an unknown email and an incorrect password: “Emaili ose fjalëkalimi është i pasaktë.”
- **FR-006**: The system MUST allow a signed-in user to sign out and MUST end that user's authenticated session.
- **FR-007**: Visitors, Users, and Admins MUST be able to view the movie list and movie details.
- **FR-008**: Admins MUST be able to create, view, edit, and delete movies.
- **FR-009**: Visitors and Users MUST NOT be able to create, edit, or delete movies, whether they use the interface or request a restricted operation directly.
- **FR-010**: A visitor requesting a restricted operation MUST be directed to sign in. A signed-in User requesting one MUST receive an Albanian access-denied message, such as “Nuk keni leje për këtë veprim.” Neither request may change movie data.
- **FR-011**: The system MUST keep the two roles distinct: Admin and User. Public registration MUST NOT grant Admin privileges, and changing submitted values MUST NOT bypass role restrictions.
- **FR-012**: The system MUST preserve all existing movie records and current list/detail behavior when this feature is introduced. Only an intentional Admin edit or deletion may change or remove an existing movie.
- **FR-013**: Authentication, validation, and access-denial messages presented to users MUST be in Albanian and MUST NOT disclose sensitive authentication details.

### Key Entities

- **Account**: A person who can register or sign in, identified by a unique email address and assigned one of the supported roles.
- **Role**: The access category assigned to an account: Admin, who can manage movies, or User, who can view movies.
- **Movie**: An existing catalog entry whose current details remain viewable to visitors, Users, and Admins.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% of successful public registrations receive the User role; no public registration can produce an Admin account.
- **SC-002**: Zero movie create, edit, or delete operations succeed in the defined visitor and User authorization scenarios.
- **SC-003**: 100% of movie records that existed before the feature remain unchanged and viewable after it is introduced, except for deliberate Admin edits or deletions.
- **SC-004**: 100% of defined authentication, validation, and access-denial messages are displayed in Albanian; failed sign-in does not distinguish an unknown email from an incorrect password.
- **SC-005**: At least 9 out of 10 first-time usability-test participants can complete registration, sign-in, and sign-out without assistance within five minutes.

## Assumptions

- Movie browsing remains available to visitors without signing in to preserve the existing public movie-list experience. Signed-in Users and Admins can also browse.
- Email is the account identifier. Registration requires an email address and password; the password must contain at least 12 characters, with no additional character-class requirement. The rule is shown before submission.
- The project owner provisions the initial Admin account through an owner-controlled process. Public registration cannot create Admin accounts, and in-app role administration is outside this feature.
- Password reset, email verification, social sign-in, and account deletion are outside this feature unless separately specified.
- The existing movie catalog is retained as-is during introduction of authentication; intentional Admin changes remain supported.
