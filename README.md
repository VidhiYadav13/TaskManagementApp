# TaskFlow — Task Management App

A full-stack task management portal built using **ASP.NET Core MVC & Web API (.NET 10)**, **C#**, **Entity Framework Core**, **MS SQL Server (LocalDB + Stored Procedures)**, and **Bootstrap 5**, following **Clean Architecture** and **Role-Based Access Control (RBAC)**.

## Key Highlights

- **Clean Architecture & OOP**: Separated into `Domain`, `Application`, `Infrastructure`, `Web`, and `Tests` layers for long-term maintainability and testability.
- **EF Core + MS SQL Server Stored Procedures**: Combines Entity Framework Core with parameterized T-SQL stored procedures (`dbo.sp_GetTasksFiltered`, `dbo.sp_GetDashboardStats`, `dbo.sp_UpdateTaskStatus`, `dbo.sp_DeleteTask`) for optimized and secure query execution (`database/StoredProcedures.sql`).
- **Role-Based Access Control (RBAC)**: Cookie authentication with `Admin`, `Manager`, and `Member` roles enforced across MVC controllers and REST APIs.
- **Web APIs Tested via Postman & Swagger**: RESTful endpoints (`/api/auth`, `/api/tasks`, `/api/dashboard`, `/api/users`) using Model Binding, Data Annotations validation, and semantic HTTP status codes (`200`, `201`, `204`, `400`, `401`, `403`, `404`, `409`). Includes a ready-to-import Postman collection in `postman/TaskFlow.postman_collection.json`.
- **Responsive Bootstrap Razor Views (DRY)**: Built with Bootstrap 5, reusable partial views (`_SidebarPartial`, `_TaskCardPartial`, `_TaskFormFieldsPartial`, `_DeleteTaskModalPartial`, `_ValidationScriptsPartial`), shared `_Layout.cshtml`, Kanban drag-and-drop board, List view, and Light/Dark themes.
- **Client & Server Validations**: Required fields, min/max lengths, email format regex, custom non-past due date validation (`NotInPastDateAttribute` with client unobtrusive support), and case-insensitive duplicate task title checks.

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
- **Postman Collection**: Import `postman/TaskFlow.postman_collection.json`

## Author

**Vidhi Yadav**
