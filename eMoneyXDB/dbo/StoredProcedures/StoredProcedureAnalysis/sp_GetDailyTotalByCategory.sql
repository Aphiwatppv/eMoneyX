CREATE PROCEDURE [dbo].[sp_GetDailyTotalByCategory]
    @CategoryId INT = NULL,          -- optional, preferred for performance
    @Category   NVARCHAR(200) = NULL, -- optional (name). Used if @CategoryId is NULL
    @FromDate   DATE = NULL,          -- optional inclusive start (defaults to first day of current month)
    @ToDate     DATE = NULL           -- optional inclusive end   (defaults to end of current month)
AS
BEGIN
    SET NOCOUNT ON;

    -- Require at least one of @CategoryId or @Category
    IF (@CategoryId IS NULL AND ( @Category IS NULL OR LTRIM(RTRIM(@Category)) = '' ))
    BEGIN
        RAISERROR('Provide @CategoryId or @Category.', 11, 1);
        RETURN;
    END

    -- If caller provided a name, resolve it to an Id from dbo.eMoneyXExpenseCategory
    IF (@CategoryId IS NULL)
    BEGIN
        SELECT @CategoryId = c.CategoryId
        FROM dbo.eMoneyXExpenseCategory AS c
        WHERE c.CategoryName = @Category;

        -- If not found, return empty set (no error)
        IF (@CategoryId IS NULL)
        BEGIN
            SELECT CAST(NULL AS DATE) AS ExpenseDay, CAST(NULL AS DECIMAL(18,2)) AS TotalExpense
            WHERE 1 = 0;
            RETURN;
        END
    END

    -- Default range = current month, half-open [@StartDate, @EndExclusive)
    DECLARE @StartDate DATE = ISNULL(@FromDate, DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0));
    DECLARE @EndExclusive DATE = CASE
        WHEN @ToDate IS NULL THEN DATEADD(MONTH, 1, @StartDate)  -- end of current month (exclusive)
        ELSE DATEADD(DAY, 1, @ToDate)                            -- make @ToDate inclusive
    END;

    SELECT
        CAST(e.ExpenseDate AS DATE) AS ExpenseDay,
        SUM(e.Amount) AS TotalExpense
    FROM dbo.eMoneyXExpense AS e
    WHERE e.CategoryId = @CategoryId
      AND CAST(e.ExpenseDate AS DATE) >= @StartDate
      AND CAST(e.ExpenseDate AS DATE) <  @EndExclusive
    GROUP BY CAST(e.ExpenseDate AS DATE)
    ORDER BY ExpenseDay;
END
GO
