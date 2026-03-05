USE TaskManagerDB;
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTasksByCategory')
BEGIN
    DROP PROCEDURE sp_GetTasksByCategory;
END
GO

CREATE PROCEDURE sp_GetTasksByCategory
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Validating input parameter
    IF @CategoryId IS NULL
    BEGIN
        RAISERROR('CategoryId cannot be NULL', 16, 1);
        RETURN;
    END
    
    -- Checking if category exists
    IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryId = @CategoryId)
    BEGIN
        RAISERROR('Category does not exist', 16, 1);
        RETURN;
    END
    
    -- Returning tasks for the specific category
    SELECT 
        TaskId,
        Title,
        Description,
        CategoryId,
        DueDate,
        IsCompleted,
        CreatedDate,
        CompletedDate
    FROM Tasks
    WHERE CategoryId = @CategoryId
    ORDER BY -- Pending tasks first followed by due date
        CASE WHEN IsCompleted = 0 THEN 0 ELSE 1 END,
        DueDate ASC; 
END
GO

-- Testing the stored procedure
PRINT 'Testing sp_GetTasksByCategory with CategoryId = 1:';
EXEC sp_GetTasksByCategory @CategoryId = 1;
GO

PRINT 'Stored procedure created successfully!';