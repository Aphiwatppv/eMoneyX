CREATE PROCEDURE [dbo].[sp_GetTotalExpenseByCategoryCurrentMonth]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.CategoryId,
        c.CategoryName,
        SUM(e.Amount) AS TotalExpense
    FROM eMoneyXExpense e
    INNER JOIN eMoneyXExpenseCategory c ON e.CategoryId = c.CategoryId
    WHERE e.ExpenseDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
      AND e.ExpenseDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) + 1, 0)
    GROUP BY c.CategoryId, c.CategoryName
    ORDER BY c.CategoryName;
END
