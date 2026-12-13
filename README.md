<<<<<<< HEAD
# Daymark Task Manager

Daymark is a same-origin ASP.NET Core web application with a responsive vanilla HTML/CSS/JavaScript client, JWT authentication, Entity Framework Core, and MySQL persistence. The API scopes every task and category query to the authenticated account. No demo tasks are seeded.

## Requirements

- .NET 8 SDK
- MySQL 8.0
- `dotnet-ef` 8.0.11 for applying the included EF migration
- SMTP credentials if password reset email is required

## Configure MySQL

Create a database and a restricted application user in MySQL:

```sql
CREATE DATABASE task_manager CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER 'task_manager'@'localhost' IDENTIFIED BY 'use-a-unique-password';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, INDEX, REFERENCES ON task_manager.* TO 'task_manager'@'localhost';
```

The initial migration creates `Users`, `Categories`, and `Tasks`, including unique indexes and foreign keys. A task may have no category; deleting a category preserves its tasks and clears their category reference. Deleting a user cascades to that user's data.

## Configure Secrets

`appsettings.json` contains examples only. Set a real MySQL password and a random JWT signing key of at least 32 bytes before starting the API. In PowerShell, from the project directory:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=task_manager;User=task_manager;Password=use-a-unique-password;"
$env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

For password recovery, configure SMTP. Without it, the forgot-password endpoint returns a clear `503` response and does not issue a reset link.

```powershell
$env:Smtp__Host = "smtp.example.com"
$env:Smtp__Port = "587"
$env:Smtp__Username = "your-smtp-user"
$env:Smtp__Password = "your-smtp-password"
$env:Smtp__FromEmail = "tasks@example.com"
$env:Smtp__FromName = "Daymark"
$env:Smtp__EnableSsl = "true"
```

Do not commit real credentials. Environment variables override the sample `appsettings.json` values.

## Run Locally

Run these commands in the same PowerShell session after setting the environment variables above:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
dotnet run
```

If `dotnet-ef` is already installed, update it with `dotnet tool update --global dotnet-ef --version 8.0.11`. The included launch profile serves the application at [http://localhost:5080](http://localhost:5080) and enables Swagger at [http://localhost:5080/swagger](http://localhost:5080/swagger). The ASP.NET Core host serves the frontend and API together, so no separate frontend server or CORS setup is needed.

## Authentication And Password Recovery

- Register at `/register.html`; passwords must be at least 10 characters and contain upper/lower case letters and a number.
- Sign in at `/login.html`. The browser stores the bearer token locally and sends it to protected API routes.
- Request a recovery email at `/forgot-password.html`. Reset tokens are random, hashed before storage, one-use, and expire after 30 minutes.
- Update the display name or email and change your password at `/profile.html`.

For production, serve the site over HTTPS, use a managed secret store, configure SMTP TLS, and rotate the JWT signing key. The local launch profile intentionally uses HTTP for development.

## API

Swagger is enabled in the Development environment. Use the `Authorize` control with a token returned from register or login to test protected endpoints.

| Method | Route | Access |
| --- | --- | --- |
| `POST` | `/api/auth/register` | Public |
| `POST` | `/api/auth/login` | Public |
| `POST` | `/api/auth/forgot-password` | Public |
| `POST` | `/api/auth/reset-password` | Public, one-time token required |
| `GET` | `/api/tasks` | Authenticated; search/status/priority/category/overdue/sort filters |
| `GET` | `/api/tasks/{id}` | Authenticated, own task only |
| `POST` | `/api/tasks` | Authenticated |
| `PUT` | `/api/tasks/{id}` | Authenticated, own task only |
| `DELETE` | `/api/tasks/{id}` | Authenticated, own task only |
| `GET`, `POST` | `/api/categories` | Authenticated |
| `PUT`, `DELETE` | `/api/categories/{id}` | Authenticated, own category only |
| `GET` | `/api/dashboard` | Authenticated |
| `GET`, `PUT` | `/api/profile` | Authenticated |

Task status values are `Pending`, `InProgress`, and `Completed`; priority values are `Low`, `Medium`, and `High`. Dates are ISO-8601 values.

## Project Layout

```text
Controllers/       REST API endpoints
Data/              EF Core context and relationships
DTOs/              Validated API request/response types
Migrations/        Initial MySQL schema migration and model snapshot
Models/             User, category, task, status, and priority
Services/           JWT signing and password-reset email delivery
wwwroot/            Dashboard, authentication/profile screens, CSS, and JavaScript
```

## Validation Notes

The frontend scripts are checked with `node --check`. Run `dotnet build` and `dotnet ef database update` after installing the .NET SDK and configuring MySQL. Then use Swagger and the browser UI to test registration/login, task and category CRUD, filtering, and password recovery. A live API/database integration test requires the local .NET SDK, MySQL server, and SMTP settings described above.
=======
# task-to-do-manager
A modern Task and To-Do Manager built using C#, ASP.NET Core Web API, and MySQL. This application helps users organize daily tasks, set priorities, manage deadlines, track progress, and improve productivity through a clean and user-friendly interface. 🚀
>>>>>>> f0961e535b5cb9f1f06a20c168ae4060772b157a
