USE TaskManagerDB;
GO

-- Logging creation in audit table
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_Tasks_AuditInsert')
BEGIN
    DROP TRIGGER trg_Tasks_AuditInsert;
END
GO

CREATE TRIGGER trg_Tasks_AuditInsert
ON Tasks
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLog (TaskId, Action, Details)
    SELECT 
        i.TaskId,
        'INSERT',
        CONCAT('Task created: ', i.Title, ' | Due: ', CONVERT(NVARCHAR, i.DueDate, 120))
    FROM inserted i;
END
GO

-- Logging updates in audit table
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_Tasks_AuditUpdate')
BEGIN
    DROP TRIGGER trg_Tasks_AuditUpdate;
END
GO

CREATE TRIGGER trg_Tasks_AuditUpdate
ON Tasks
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLog (TaskId, Action, Details)
    SELECT 
        i.TaskId,
        CASE 
            WHEN i.IsCompleted = 1 AND d.IsCompleted = 0 THEN 'COMPLETE'
            ELSE 'UPDATE'
        END,
        CONCAT(
            'Task updated: ', i.Title,
            CASE WHEN i.Title != d.Title THEN ' | Title changed' ELSE '' END,
            CASE WHEN i.DueDate != d.DueDate THEN ' | Due date changed' ELSE '' END,
            CASE WHEN i.IsCompleted = 1 AND d.IsCompleted = 0 THEN ' | Marked complete' ELSE '' END
        )
    FROM inserted i
    INNER JOIN deleted d ON i.TaskId = d.TaskId;
END
GO

-- Logging deletion in audit table
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_Tasks_AuditDelete')
BEGIN
    DROP TRIGGER trg_Tasks_AuditDelete;
END
GO

CREATE TRIGGER trg_Tasks_AuditDelete
ON Tasks
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLog (TaskId, Action, Details)
    SELECT 
        d.TaskId,
        'DELETE',
        CONCAT('Task deleted: ', d.Title)
    FROM deleted d;
END
GO

-- Ensuring data integrity
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'trg_Tasks_ValidateCompletion')
BEGIN
    DROP TRIGGER trg_Tasks_ValidateCompletion;
END
GO

CREATE TRIGGER trg_Tasks_ValidateCompletion
ON Tasks
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Edge case check if already completed
    IF EXISTS (
        SELECT 1 
        FROM inserted 
        WHERE CompletedDate IS NOT NULL AND IsCompleted = 0
    )
    BEGIN
        RAISERROR('Cannot set CompletedDate when task is not marked as completed', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- Edge case check if marked completed without CompletedDate
    IF EXISTS (
        SELECT 1 
        FROM inserted 
        WHERE IsCompleted = 1 AND CompletedDate IS NULL
    )
    BEGIN
        -- Set up CompletedDate if not found
        UPDATE Tasks
        SET CompletedDate = GETDATE()
        FROM Tasks t
        INNER JOIN inserted i ON t.TaskId = i.TaskId
        WHERE i.IsCompleted = 1 AND i.CompletedDate IS NULL;
    END
END
GO

PRINT 'All triggers created successfully!';

-- Testing section
PRINT 'Testing triggers...';

DELETE FROM AuditLog;

-- Insert trigger test
INSERT INTO Tasks (Title, Description, CategoryId, DueDate, IsCompleted)
VALUES ('Test Task for Trigger', 'This is a test', 1, DATEADD(DAY, 1, GETDATE()), 0);

-- Update trigger test
UPDATE Tasks 
SET Title = 'Updated Test Task'
WHERE Title = 'Test Task for Trigger';

-- Complete action test
UPDATE Tasks
SET IsCompleted = 1, CompletedDate = GETDATE()
WHERE Title = 'Updated Test Task';

-- Delete trigger test
DELETE FROM Tasks WHERE Title = 'Updated Test Task';

PRINT 'Audit Log Contents:';
SELECT * FROM AuditLog ORDER BY ActionDate DESC;
GO