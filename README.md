# User Management API

A C# ASP.NET Core Web API providing CRUD operations for user records (ID, name, email), validation, and custom request logging middleware. Created as a standalone course project because the previous activity source was not supplied.

## Getting started

Install the .NET 10 SDK. Open the folder containing UserManagementAPI.csproj in Visual Studio Code, then run:

```bash
dotnet restore
dotnet build
dotnet run
```

The launch profile uses http://localhost:5160. Open / for a list of available routes, or use Postman or the included UserManagementAPI.http file (REST Client extension is optional).

## Available endpoints

| Method | Endpoint | Successful response |
|---|---|---|
| GET | /api/users | 200 OK, all users |
| GET | /api/users/{id} | 200 OK, selected user |
| POST | /api/users | 201 Created, Location header and created user |
| PUT | /api/users/{id} | 200 OK, updated user |
| DELETE | /api/users/{id} | 204 No Content |

Example POST or PUT body:

```json
{
  "name": "Sample User",
  "email": "sample@example.test"
}
```

## Validation and middleware

- Required name and email fields; values are trimmed; names are 2–80 characters and email addresses must pass the built-in email validator (maximum 120 characters).
- [ApiController] automatically rejects invalid request models with 400 Bad Request.
- Duplicate emails are rejected with 409 Conflict using case-insensitive comparison.
- Unknown IDs return 404 Not Found. Non-numeric route IDs do not match a controller endpoint.
- Custom RequestLoggingMiddleware records method, route pattern, status code, elapsed time and trace ID using ILogger. It does not record request bodies or query parameters.
- Exception handling and status code middleware supply consistent error responses.
- A lock covers mutations and duplicate checks. A dictionary indexes IDs and another indexes emails to avoid repeated full-list scans. Records are immutable.

## Files

- Controllers/UsersController.cs: CRUD routes and HTTP status handling.
- Models/User.cs, Models/UserRequest.cs: data model and validated request DTO.
- Services/UserStore.cs: in-memory, thread-safe data store.
- Middleware/RequestLoggingMiddleware.cs: request logging.
- Program.cs: startup and middleware pipeline.
- UserManagementAPI.http: example API requests.
- tests/smoke_test.py: automated endpoint checks (Python standard library).
- COPILOT_LOG.md: prompts and worksheet for recording real Copilot debugging assistance.

## Test the project

Start the API in one terminal. In another terminal in the project folder run:

```bash
python tests/smoke_test.py
```

Expected checks: CRUD success responses, ID lookup, missing fields and malformed email, trimmed-name length validation, duplicate emails, duplicate-update rejection, missing IDs, and unmatched routes. Review the API terminal for logging messages. The test script removes the records it creates.

Verification status: source structure and test script syntax were checked, but the .NET SDK was unavailable in the preparation environment. Compilation and actual API execution must be verified locally. The supplied project was generated with ChatGPT; complete the Copilot worksheet after performing genuine Copilot debugging.

## Scope and limitations

This is a local learning API using an in-memory data store. Records are lost when the API restarts. No database, passwords, authentication or authorization is implemented. Use only fictional user records; do not expose the API publicly as a production service. Publishing the source repository is separate from deploying the running API.

## Submit via GitHub

1. Create a public repository named UserManagementAPI.
2. Extract the ZIP and upload the contents of the project folder, including subfolders and README.md.
3. Commit with the message Initial commit.
4. Copy the real repository URL: https://github.com/YOUR-USERNAME/UserManagementAPI.
5. Submit that URL to Coursera. GitHub Pages is not required for this source-code assignment.
