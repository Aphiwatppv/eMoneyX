CREATE PROCEDURE [dbo].[sp_eMoneyXGetExpensesByUser]
    @IdUser INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        e.ExpenseId,
        e.CategoryId,         
        e.CurrencyId,         
        e.ExpenseDate,
        e.Amount,
        e.Description,
        ec.CategoryName,
        cur.CurrencyCode,
        cur.CurrencyName,
        e.CreateDate
    FROM [dbo].[eMoneyXExpense] e
    INNER JOIN [dbo].[eMoneyXExpenseCategory] ec
        ON e.CategoryId = ec.CategoryId
    INNER JOIN [dbo].[eMoneyXCurrency] cur
        ON e.CurrencyId = cur.CurrencyId
    WHERE e.IdUser = @IdUser
    ORDER BY e.ExpenseDate DESC;
END
