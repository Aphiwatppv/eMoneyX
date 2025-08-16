CREATE PROCEDURE [dbo].[sp_GetTotalExpenseSummaryCurrentPeriods]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        SUM(CASE WHEN YEAR(ExpenseDate) = YEAR(GETDATE()) THEN Amount ELSE 0 END) AS TotalExpenseCurrentYear,
        SUM(CASE WHEN YEAR(ExpenseDate) = YEAR(GETDATE()) 
                  AND MONTH(ExpenseDate) = MONTH(GETDATE()) THEN Amount ELSE 0 END) AS TotalExpenseCurrentMonth,
        SUM(CASE WHEN YEAR(ExpenseDate) = YEAR(GETDATE()) 
                  AND DATEPART(WEEK, ExpenseDate) = DATEPART(WEEK, GETDATE()) THEN Amount ELSE 0 END) AS TotalExpenseCurrentWeek,
        SUM(CASE WHEN CAST(ExpenseDate AS DATE) = CAST(GETDATE() AS DATE) THEN Amount ELSE 0 END) AS TotalExpenseCurrentDay
    FROM eMoneyXExpense;
END
