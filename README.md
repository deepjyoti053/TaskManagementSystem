# Task Management System

A role-based project management tool built with ASP.NET Core MVC 10.0 and Entity Framework Core.

## Quick Start

1. **Database Setup**
   Update the connection string in `appsettings.json` if you aren't using LocalDB:
   `"TaskMgmentDb": "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;..."`

2. **Run Migrations**
   The project is configured to apply migrations automatically on startup. Just run the app:
   ```bash
   dotnet run
   ```

3. **Default Admin**
   - **Email:** admin@tasksystem.com
   - **Password:** Admin@123

## Role Permissions

- **Admin:** Manage users, teams, and roles. Can assign tasks to anyone and view system-wide progress.
- **Manager:** Manage team tasks. Can only assign tasks to users within their assigned team.
- **User:** View personal task board and update status (To Do -> In Progress -> Completed).

## Tech Stack
- .NET 10.0 (Core MVC)
- Entity Framework Core 10
- SQL Server
- ASP.NET Identity (Role-based)
- Bootstrap 5
