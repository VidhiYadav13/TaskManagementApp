# TaskFlow — Task Management App

An industry-standard full-stack Task Management web application built with **ASP.NET Core MVC & Web API (.NET 10)**, **C#**, **Entity Framework Core**, **MS SQL Server (LocalDB + Stored Procedures)**, **Bootstrap 5**, **Razor Views**, and **Swagger/OpenAPI**, structured around **Clean Architecture** and **Role-Based Access Control (RBAC)**.

## Architecture

- **`TaskManagementApp.Domain`**: Core entities (`TaskItem`, `AppUser`, `TaskActivity`), enums (`UserRole`, `TaskItemStatus`, `TaskPriority`, `TaskCategory`), domain exceptions, and repository interfaces.
- **`TaskManagementApp.Application`**: DTOs, custom validation (`NotInPastDateAttribute` with server + client unobtrusive support), and business services (`TaskService`, `AuthService`, `UserService`, `DashboardService`).
- **`TaskManagementApp.Infrastructure`**: `AppDbContext` (EF Core + SQL Server), fluent entity configurations, PBKDF2 password hashing, database seeding, and MS SQL Server Stored Procedure integration (`sp_GetTasksFiltered`, `sp_GetDashboardStats`, `sp_UpdateTaskStatus`, `sp_DeleteTask`).
- **`TaskManagementApp.Web`**: ASP.NET Core MVC Controllers, RESTful Web API Controllers, Cookie Authentication + RBAC policies, Swagger UI (`/swagger`), and animated Bootstrap 5 Razor Views (Kanban drag-and-drop board, List view, Dashboard KPIs, Dark/Light theme).
- **`TaskManagementApp.Tests`**: xUnit test suite covering validation, duplicate task checking, RBAC rules, and password hashing.

## Demo Accounts (1-Click Sign In Available on `/Account/Login`)

| Role | Email | Password | Permissions |
| --- | --- | --- | --- |
| **Admin** | `admin@taskflow.io` | `Admin@123` | Full workspace access, delete any task, manage Users & RBAC roles |
| **Manager** | `manager@taskflow.io` | `Manager@123` | View all tasks, create & assign to any user, edit & delete tasks |
| **Member** | `member@taskflow.io` | `Member@123` | View & manage own/assigned tasks, update status, post comments |

## Running Locally

```bash
dotnet restore
dotnet test
dotnet run --project src/TaskManagementApp.Web
```

Then open:
- **Web App**: `http://localhost:5150`
- **Swagger UI**: `http://localhost:5150/swagger`

## Author

**Vidhi Yadav**

