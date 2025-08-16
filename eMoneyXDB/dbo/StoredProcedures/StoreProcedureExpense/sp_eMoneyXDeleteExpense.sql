CREATE PROCEDURE [dbo].[sp_eMoneyXDeleteExpense]
    @ExpenseId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[eMoneyXExpense]
    WHERE ExpenseId = @ExpenseId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
