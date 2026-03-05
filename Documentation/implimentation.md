A TUI based task manager application built with C# and SQL using MSSQL. This application will also be utalizing LINQ Queries, database automation, and comprehensive error handeling.

# Architecture
* User Interface:   Terminal (program.cs)
* Business Logic:   Repository encapsulates data access utalizing LINQ
* Database design:
    - Audit trail implementation
    - 3NF
    - Indexed columns for preformance
* Testing:
    - Unit tests via XUnit Framework (10 total)
    - Edge cases
    - Validation tests

## Indexes
* IX_Tasks_CategoryId:      Improves category filtering performance
* IX_Tasks_DueDate:         Optimizes due date sorting
* IX_Tasks_IsCompleted:     Speeds up completion status queries

## Project Structure
program.cs (Presentation layer) -> taskRepo.cs (Business logic layer) -> ado.net + MSSQL -> TaskManagerDB (Database layer)
* program.cs:           UI and main driver entry point
* task.cs:              Represents a task entity with properties
* category.cs:          Used to organize tasks into logical groups
* taskRepo.cs:          Centralized data access for all database operations
* appsettings:          Config
* TaskServiceTests.cs:  Unit tests
* schema.sql:           Database schema
* storedProcedure.sql:  Retrieve all tasks for a specific category
* trigger.sql:          Log task modifications in audit table
* Models/:              Organization of task and category

## Menu structure
0. Exit
1. View All Tasks
2. View Pending Tasks
3. View Overdue Tasks
4. Add New Task
5. Complete Task
6. Update Task
7. Delete Task
8. View Categories
9. View Tasks by Category (Stored Procedure)

# Error Handeling Strategy
* Levels of Error handeling
    ## Application Level
    * Try catch blocks around user operations
    * User readable warning/error messages
    * Fatal errors caught in main

    ## Repo Level
    * Context added to error messaging
    * sqlException handeling for database errors
    * Validation for inproper inputs (e.g. empty string)

    ## SQL Level
    * Constraint validation
    * Data integrity rules
    * Stored procedure parameter validation

# Testing methodology
Framework:      XUnit
Test Project:   TaskManager.Tests

## Input Validation Tests
* Null parameters throws ArgumentNullException
* Empty string throws ArgumentException
* Invalid connection string throws ArgumentException

## CRUD Operation Tests
* AddTask succeeds with valid data
* UpdateTask modifies existing record
* DeleteTask removes existing record

## Test Execution (ensure you're in the projects root directory)
    dotnet test TaskManager.Tests/TaskManager.Tests.csproj

# Workflows
## Add Task Workflow
1. User selects "Add New Task"
2. System prompts for title, description, category, due date
3. System validates inputs
4. TaskRepository.AddTask() called
5. Task inserted into database
6. Trigger logs operation to AuditLog
7. Success message displayed

## Complete Task Workflow
1. User selects "Complete Task"
2. System prompts for Task ID
3. System validates Task ID
4. TaskRepository.CompleteTask() called
5. Task updated with IsCompleted=1 and CompletedDate
6. Trigger logs completion to AuditLog
7. Success message displayed

### View Pending Tasks Workflow
1. User selects "View Pending Tasks"
2. TaskRepository.GetAllTasks() retrieves all tasks
3. LINQ filters incomplete tasks: .Where(t => !t.IsCompleted)
4. LINQ sorts by due date: .OrderBy(t => t.DueDate)
5. Results displayed to user with color coding

# Technical Decisions
## Why ADO.NET?
Made for data access with direct SQL control.

## Why go for a repository pattern?
Seperates data access from business logic making it easier to test on with centralized query logic.