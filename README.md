# User Management API

This project is an ASP.NET Core Web API created for TechHive Solutions. It allows HR and IT departments to manage user records using CRUD operations.

## Grading Checklist

This project includes all required assignment items:

- GitHub-ready project structure
- CRUD endpoints for managing users
- Copilot debugging summary
- Validation for user data
- Middleware for error handling, token authentication, and request/response logging

## Features

- Get all users
- Get a user by ID
- Create a new user
- Update an existing user
- Delete a user
- Validate user input
- Reject invalid email addresses
- Prevent duplicate emails
- Return 404 Not Found for non-existent users
- Return 409 Conflict for duplicate email conflicts
- Handle errors with centralized middleware
- Authenticate API requests using a bearer token
- Log incoming requests and outgoing responses

## Project Structure

```text
UserManagementAPI
├── Controllers
│   └── UsersController.cs
├── DTOs
│   ├── CreateUserRequest.cs
│   └── UpdateUserRequest.cs
├── Middlewares
│   ├── ErrorHandlingMiddleware.cs
│   ├── TokenAuthenticationMiddleware.cs
│   └── RequestResponseLoggingMiddleware.cs
├── Models
│   └── User.cs
├── Properties
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── UserManagementAPI.csproj
└── README.md
```

## Technologies Used

- C#
- ASP.NET Core Web API
- Swagger / OpenAPI
- Middleware
- DataAnnotations validation

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get a user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/{id}` | Update an existing user |
| DELETE | `/api/users/{id}` | Delete a user |
| GET | `/api/users/test-error` | Test the error-handling middleware |

## Authentication

The API uses simple token-based authentication for this course project.

Use this header when testing protected endpoints:

```text
Authorization: Bearer techhive-secret-token
```

The token is stored in `appsettings.json`:

```json
{
  "ApiToken": "techhive-secret-token"
}
```

## How to Run the Project

Open a terminal in the project folder and run:

```bash
dotnet restore
dotnet run
```

Then open Swagger:

```text
https://localhost:7000/swagger
```

or:

```text
http://localhost:5182/swagger
```

## Example Requests

### Get all users

```http
GET /api/users
Authorization: Bearer techhive-secret-token
```

### Get user by ID

```http
GET /api/users/1
Authorization: Bearer techhive-secret-token
```

### Create user

```http
POST /api/users
Authorization: Bearer techhive-secret-token
Content-Type: application/json
```

Body:

```json
{
  "firstName": "Marie",
  "lastName": "Randria",
  "email": "marie.randria@example.com",
  "department": "Finance"
}
```

### Update user

```http
PUT /api/users/1
Authorization: Bearer techhive-secret-token
Content-Type: application/json
```

Body:

```json
{
  "firstName": "Alice",
  "lastName": "Rakoto Updated",
  "email": "alice.updated@example.com",
  "department": "IT"
}
```

### Delete user

```http
DELETE /api/users/1
Authorization: Bearer techhive-secret-token
```

## Validation

The project uses DTOs and DataAnnotations to validate user input.

Validation examples:

- `FirstName` is required
- `LastName` is required
- `Email` is required
- `Email` must be a valid email address
- `FirstName` and `LastName` cannot exceed 50 characters
- `Department` cannot exceed 100 characters
- Duplicate emails are rejected with `409 Conflict`

## Middleware

The project includes three middleware components.

### 1. ErrorHandlingMiddleware

This middleware catches unhandled exceptions and returns a consistent JSON response:

```json
{
  "error": "Internal server error."
}
```

### 2. TokenAuthenticationMiddleware

This middleware validates the `Authorization` header. Requests without a valid bearer token receive:

```json
{
  "error": "Unauthorized",
  "message": "Missing or invalid Authorization header."
}
```

or:

```json
{
  "error": "Unauthorized",
  "message": "Invalid token."
}
```

### 3. RequestResponseLoggingMiddleware

This middleware logs:

- HTTP method
- Request path
- Response status code

Example terminal log:

```text
Incoming request: GET /api/users
Outgoing response: GET /api/users responded with status code 200
```

## Middleware Pipeline Order

The middleware pipeline is configured in `Program.cs` in the order required by the activity:

```csharp
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();
```

## Copilot Debugging Summary

Microsoft Copilot helped identify and fix issues in the initial API code. It suggested adding validation for user input, handling non-existent users with proper `404 Not Found` responses, preventing duplicate emails, and improving the API response structure.

Copilot also helped improve the lookup logic by using a `Dictionary<int, User>` instead of a `List<User>` for faster user retrieval by ID. In addition, Copilot assisted with implementing middleware for logging, token-based authentication, and standardized error handling.

## Testing Summary

The API was tested using Swagger or Postman with these cases:

- Valid GET request
- GET request with a non-existent ID
- POST request with valid user data
- POST request with invalid email
- POST request with duplicate email
- PUT request for an existing user
- DELETE request for an existing user
- Request without token
- Request with invalid token
- Request with valid token
- Request to `/api/users/test-error` to verify standardized error handling

## Deploying to GitHub

Create a new GitHub repository named `UserManagementAPI`, then run these commands from the project folder:

```bash
git init
git add .
git commit -m "Add User Management API project"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/UserManagementAPI.git
git push -u origin main
```

Submit your GitHub repository link for review.

Example:

```text
https://github.com/YOUR_USERNAME/UserManagementAPI
```
