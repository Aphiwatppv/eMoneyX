CREATE PROCEDURE [dbo].[sp_GetMonthlyExpenseStatsCurrentYear]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @YearlyTotalExpense DECIMAL(18,2);
    DECLARE @MonthCount INT;

    -- Calculate total expense for the current year
    SELECT @YearlyTotalExpense = SUM(Amount)
    FROM eMoneyXExpense
    WHERE YEAR(ExpenseDate) = YEAR(GETDATE());

    -- Calculate the number of distinct months with data in the current year
    SELECT @MonthCount = COUNT(DISTINCT MONTH(ExpenseDate))
    FROM eMoneyXExpense
    WHERE YEAR(ExpenseDate) = YEAR(GETDATE());

    -- Return monthly totals along with the overall average (total yearly expense divided by month count)
    SELECT 
        DATENAME(MONTH, ExpenseDate) AS [MonthName],
        MONTH(ExpenseDate) AS [MonthNumber],
        SUM(Amount) AS TotalExpense,
        CASE 
            WHEN @MonthCount > 0 THEN @YearlyTotalExpense * 1.0 / @MonthCount 
            ELSE 0 
        END AS AverageExpense
    FROM eMoneyXExpense
    WHERE YEAR(ExpenseDate) = YEAR(GETDATE())
    GROUP BY MONTH(ExpenseDate), DATENAME(MONTH, ExpenseDate)
    ORDER BY MonthNumber;
END
