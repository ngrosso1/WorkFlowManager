-- Create database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'WorkFlowManagerDB')
BEGIN
    CREATE DATABASE WorkFlowManagerDB;
END
GO

USE WorkFlowManagerDB;
GO

-- Store task categories
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
BEGIN
    CREATE TABLE Categories (
        CategoryId INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(500) NULL,
        CreatedDate DATETIME DEFAULT GETDATE()
    );
END
GO

-- Store task information
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks')
BEGIN
    CREATE TABLE Tasks (
        TaskId INT PRIMARY KEY IDENTITY(1,1),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(1000) NULL,
        CategoryId INT NOT NULL,
        DueDate DATETIME NOT NULL,
        IsCompleted BIT DEFAULT 0,
        CreatedDate DATETIME DEFAULT GETDATE(),
        CompletedDate DATETIME NULL,
        CONSTRAINT FK_Tasks_Categories FOREIGN KEY (CategoryId) 
            REFERENCES Categories(CategoryId)
            ON DELETE CASCADE
    );
END
GO

-- Track changes to tasks
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLog')
BEGIN
    CREATE TABLE AuditLog (
        AuditId INT PRIMARY KEY IDENTITY(1,1),
        TaskId INT NOT NULL,
        Action NVARCHAR(50) NOT NULL,
        ActionDate DATETIME DEFAULT GETDATE(),
        Details NVARCHAR(MAX) NULL
    );
END
GO

-- Inserting sample categories
IF NOT EXISTS (SELECT * FROM Categories)
BEGIN
    INSERT INTO Categories (Name, Description) VALUES
    ('Work', 'Work-related tasks'),
    ('Personal', 'Personal tasks and errands'),
    ('Health', 'Health and fitness tasks'),
    ('Education', 'Learning and education tasks'),
    ('Finance', 'Financial tasks and budgeting');
END
GO

-- Inserting sample tasks
IF NOT EXISTS (SELECT * FROM Tasks)
BEGIN
    INSERT INTO Tasks (Title, Description, CategoryId, DueDate, IsCompleted) VALUES
    ('Complete project proposal', 'Draft and submit the Q1 project proposal', 1, DATEADD(DAY, 5, GETDATE()), 0),
    ('Team meeting', 'Weekly team sync-up meeting', 1, DATEADD(DAY, 2, GETDATE()), 0),
    ('Grocery shopping', 'Buy groceries for the week', 2, DATEADD(DAY, 1, GETDATE()), 0),
    ('Gym workout', 'Complete chest and triceps workout', 3, GETDATE(), 0),
    ('Online course module', 'Complete Module 5 of C# Advanced course', 4, DATEADD(DAY, 7, GETDATE()), 0),
    ('Pay electricity bill', 'Monthly electricity bill payment', 5, DATEADD(DAY, 3, GETDATE()), 0);
END
GO

-- Creating indexes for preformance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Tasks_CategoryId')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tasks_CategoryId 
    ON Tasks(CategoryId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Tasks_DueDate')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tasks_DueDate 
    ON Tasks(DueDate);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Tasks_IsCompleted')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tasks_IsCompleted 
    ON Tasks(IsCompleted);
END
GO

PRINT 'Database schema created successfully!';