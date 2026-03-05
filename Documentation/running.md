# Dependencies
* .NET 8.0 SDK
* SQL Server Management Studio (SSMS) and in turn Microsoft SQL Server

# Quick start
1. Open SSMS and connect with server name: localhost\SQLEXPRESS
2. New Query -> Run each query in this order: 
    * schema.sql
    * storedProcedure.sql
    * trigger.sql
3. Run the following while in the root directory :
    * dotnet restore
    * dotnet build
4. Executing:
    * dotnet run --project TaskManager/TaskManager.csproj
5. Cleaning
    * dotnet clean

# Troubleshooting
* Verify SQL Server is running
* Ensure you are using local connections in SQL Server
* Ensure dependencies are installed properly
* If there are build errors, then run
    - dotnet restore