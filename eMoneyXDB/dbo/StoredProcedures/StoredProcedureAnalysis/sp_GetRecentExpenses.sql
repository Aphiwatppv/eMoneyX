CREATE PROCEDURE [dbo].[sp_GetRecentExpenses]
    @TopN INT = 8
AS
BEGIN
  SET NOCOUNT ON;
  SELECT TOP (@TopN)
      e.ExpenseId, e.ExpenseDate, c.CategoryName, cur.CurrencyCode, e.Amount, e.Description
  FROM dbo.eMoneyXExpense e
  LEFT JOIN dbo.eMoneyXExpenseCategory c ON c.CategoryId = e.CategoryId
  LEFT JOIN dbo.eMoneyXCurrency cur      ON cur.CurrencyId = e.CurrencyId
  ORDER BY e.ExpenseDate DESC, e.ExpenseId DESC;
END
GO