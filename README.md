# IT3047C_FinalProject

## Technology

This project is an ASP.NET Core MVC web application targeting .NET 10. It uses Entity Framework Core 10 with SQL Server for database access. The development connection string uses SQL Server LocalDB and creates/uses the `team10finalproj` database.

## Prerequisites

- .NET 10 SDK
- SQL Server Express LocalDB (Windows)
- The `dotnet-ef` tool to create or apply EF Core migrations. Install it if needed:

  ```powershell
  dotnet tool install --global dotnet-ef
  ```

## How To Run

From the project root in terminal:
1. Restore dependencies:

   ```powershell
   dotnet restore
   ```

2. Apply the database migrations:

   ```powershell
   dotnet ef database update
   ```

3. Run the application:

   ```powershell
   dotnet run
   ```