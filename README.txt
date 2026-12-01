# EDMDataModelApp — Laboratory Work 3

A Windows Presentation Foundation (WPF) application developed in C# to demonstrate interaction with an Entity Data Model (EDM) using Entity Framework 6 Code First.

The application manages employees and their positions (roles), demonstrating database access, entity relationships, and basic CRUD operations.

## Project information

| Item | Details |
|---|---|
| Laboratory work | Laboratory Work 3 — Developing applications that interact with the EDM data model |
| Project | `EDMDataModelApp` |
| Framework | .NET Framework 4.8 |
| UI technology | WPF |
| Language | C# |
| ORM | Entity Framework 6.4.4 (Code First) |
| Database | SQL Server Express LocalDB |
| Database name | `EDMDataModelAppDB` |

## Main functionality

The application works with two related entities:

- **Role** — represents an employee position and contains `Id` and `NameRole`.
- **Person** — represents an employee and contains `Id`, `RoleId`, `FirstName`, `LastName`, and `Birthday`. Each person is associated with a `Role`.

The `Role` entity also exposes a collection of related persons. The relationship is configured through Entity Framework.

The application provides operations to:

- View, add, edit, and delete employee roles.
- View, add, edit, and delete employees.
- Associate an employee with an existing role.
- Retrieve related role information when displaying employees.

Database access is managed by the `CompanyEntities` class, which inherits from `DbContext` and exposes `DbSet<Role>` and `DbSet<Person>`.

## Requirements

Before running the project, make sure the following are installed:

- Visual Studio 2022 with the **.NET desktop development** workload.
- .NET Framework 4.8 Developer Pack.
- SQL Server Express LocalDB.
- NuGet package restore enabled.

> **Important:** This project uses Entity Framework 6 (`System.Data.Entity`), not Entity Framework Core.

## Open and run

1. Download or clone this repository.
2. If you downloaded a ZIP archive, extract it to a folder.
3. Open `EDMDataModelApp.sln` or `EDMDataModelApp.csproj` in Visual Studio 2022.
4. If Visual Studio asks to restore NuGet packages, allow it. The project lists Entity Framework 6.4.4 in `packages.config`.
5. If packages are not restored automatically, right-click the solution in Solution Explorer and select **Restore NuGet Packages**.
6. Build the project using **Build → Build Solution**.
7. Press **F5** to run the application.

## First run and database setup

The application is configured to use SQL Server Express LocalDB and the database `EDMDataModelAppDB`.

On the first successful run, Entity Framework Code First creates the database and the required tables according to the configured model and database initialization strategy.

If the application cannot connect to LocalDB, verify that SQL Server Express LocalDB is installed and available on your computer. You can install it through the Visual Studio Installer or the SQL Server Express installation options.

## Suggested usage

1. Launch the application.
2. Open the **Roles** tab and add one or more employee positions.
3. Open the **Employees** tab.
4. Add employees and select an existing role for each employee.
5. Try editing and deleting records to verify the CRUD functionality.

Create roles before employees so that a role is available when assigning an employee's position.

## Project structure

The project is organized around the WPF interface, entity classes, and Entity Framework data context. The main model components are:

- `Role` — employee role entity.
- `Person` — employee entity.
- `CompanyEntities` — Entity Framework database context.
- WPF windows and controls — provide the user interface for managing roles and employees.

Refer to the source files for the exact implementation and configuration.

## Notes

- The database is local to the development environment; it is not hosted remotely.
- The database is created on first successful application startup, subject to the configured Entity Framework initializer.
- Do not commit local database files, build output folders (`bin` and `obj`), or user-specific Visual Studio settings to the repository.
- The project is intended to be opened as a complete Visual Studio project. Do not copy its files over an unrelated or empty WPF project.

## Author

**ELHARFA AYOUB**  
Visual Programming — 5th Semester
