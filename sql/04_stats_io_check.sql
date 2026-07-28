SET STATISTICS IO ON;
SET NOCOUNT ON;

SELECT Id, Number, CreatedDate, AuthorId, AssigneeId, Description, DueDate, Status
FROM Requests
WHERE AssigneeId = 123
  AND Status = 2
  AND DueDate < CAST(GETDATE() AS date)
ORDER BY DueDate;