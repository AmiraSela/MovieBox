# UI Contracts: User Authentication and Role-Based Movie Access

The application exposes server-rendered MVC pages, not a new public JSON API. Existing
movie routes remain available to visitors. Authorization is enforced on the server for
every movie-changing route; hiding a link is not an authorization check.

## Page and Action Contract

| Route / action | Visitor | Signed-in User | Admin | Expected behavior |
|---|---|---|---|---|
| `GET /` or `GET /Movies` | Read | Read | Read | Show the existing movie list. |
| `GET /Movies/Details/{id}` | Read | Read | Read | Show the selected movie; an unknown movie returns an Albanian not-found response. |
| `GET /Account/Register` | Read | Redirect or show sign-in link | Redirect or show sign-in link | Show Albanian registration form. |
| `POST /Account/Register` | Submit | Not applicable | Not applicable | Validate email/password, create a `User`, and show Albanian success or validation feedback. |
| `GET /Account/Login` | Read | Redirect or show signed-in state | Redirect or show signed-in state | Show Albanian sign-in form. |
| `POST /Account/Login` | Submit | Submit | Submit | Sign in only with valid credentials; all failures use the same generic Albanian message. |
| `POST /Account/Logout` | Denied | Submit | Submit | Require an authenticated session and anti-forgery validation; end the session. |
| `GET /Movies/Create` and `POST /Movies/Create` | Sign-in required | Access denied | Allowed | Create a movie only for an Admin; validate values in Albanian. |
| `GET /Movies/Edit/{id}` and `POST /Movies/Edit/{id}` | Sign-in required | Access denied | Allowed | Edit an existing movie only for an Admin. |
| `GET /Movies/Delete/{id}` and `POST /Movies/Delete/{id}` | Sign-in required | Access denied | Allowed | Confirm and delete an existing movie only for an Admin. |
| `GET /Account/AccessDenied` | Read | Read | Read | Show an Albanian access-denied message without changing data. |

The route names follow the existing conventional MVC route pattern. Account pages may be
implemented with the same MVC conventions and Bootstrap layout; no Identity UI area or
external API is required.

## Authorization Outcomes

- An unauthenticated visitor requesting a movie-changing operation is sent to sign-in;
  no movie data changes.
- An authenticated User requesting a movie-changing operation is sent to the Albanian
  access-denied page; no movie data changes.
- An Admin may perform the operation only after server-side role authorization succeeds.
- Register, login, and logout forms use anti-forgery protection for state-changing POST
  requests. Existing movie POST anti-forgery protection remains enabled.
- The navigation and movie list show create/edit/delete controls only to Admins. Public
  visitors and Users continue to see the movie list and detail links.

## User-Facing Messages

All account validation, sign-in, and authorization feedback is in Albanian. At minimum:

- Invalid credentials: “Emaili ose fjalëkalimi është i pasaktë.”
- Access denied: “Nuk keni leje për këtë veprim.”
- Registration errors identify invalid, missing, duplicate-email, and password-length
  inputs without exposing passwords or internal error details.

## Out of Scope

No public role assignment, in-app role administration, password reset, email
verification, external sign-in, or new API contract is introduced.
