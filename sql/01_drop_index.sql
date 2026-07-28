IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Requests_Assignee_Status_DueDate')
    DROP INDEX IX_Requests_Assignee_Status_DueDate ON Requests;