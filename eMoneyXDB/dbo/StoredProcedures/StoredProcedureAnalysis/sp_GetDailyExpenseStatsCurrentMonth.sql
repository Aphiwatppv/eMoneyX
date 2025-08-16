CREATE PROCEDURE [dbo].[sp_GetDailyExpenseStatsCurrentMonth]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATE = DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0);
    DECLARE @EndDate DATE = DATEADD(MONTH, 1, @StartDate);

    -- CTE to calculate daily totals
    WITH DailyTotals AS (
        SELECT 
            CAST(e.ExpenseDate AS DATE) AS ExpenseDay,
            SUM(e.Amount) AS TotalExpense
        FROM eMoneyXExpense e
        WHERE e.ExpenseDate >= @StartDate AND e.ExpenseDate < @EndDate
        GROUP BY CAST(e.ExpenseDate AS DATE)
    )
    SELECT 
        ExpenseDay,
        TotalExpense,
        -- Calculate average over the number of days with data
        (SELECT SUM(TotalExpense) FROM DailyTotals) * 1.0 / COUNT(*) OVER () AS AverageExpense
    FROM DailyTotals
    ORDER BY ExpenseDay;
END