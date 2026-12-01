EDMDataModelApp - Laboratory Work 3
===================================

Project target: WPF App (.NET Framework 4.8), C#, Entity Framework 6 Code First.
Entities: Role and Person. DbContext: CompanyEntities.
Database: SQL Server LocalDB, database name EDMDataModelAppDB.

OPEN AND RUN
1. Extract the ZIP file.
2. Open EDMDataModelApp.csproj in Visual Studio 2022.
3. If prompted, allow NuGet package restore. EntityFramework 6.4.4 is listed in packages.config.
   If restore does not start: right-click the solution > Restore NuGet Packages.
4. Build > Build Solution.
5. Press F5.
6. On first run, EF Code First creates the database and tables automatically.
7. Add one or more positions in the Roles tab first, then add employees in the Employees tab.

IMPORTANT
- This is a ready-to-open project. It is not intended to be copied over your existing empty MainWindow.
- The project uses Entity Framework 6 (System.Data.Entity), not Entity Framework Core.
- Requires .NET Framework 4.8 Developer Pack and SQL Server Express LocalDB.
- The database is created on first successful run. If LocalDB is missing, install SQL Server Express LocalDB using Visual Studio Installer.
- For the lab, the main entities and relationship follow the supplied handout: Role has Id, NameRole and Persons; Person has Id, RoleId, FirstName, LastName, Birthday and Role; CompanyEntities exposes DbSet<Role> and DbSet<Person>.
