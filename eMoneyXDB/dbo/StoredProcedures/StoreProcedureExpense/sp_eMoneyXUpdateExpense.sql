CREATE PROCEDURE [dbo].[sp_eMoneyXUpdateExpense]
    @ExpenseId INT,
    @CategoryId INT,
    @CurrencyId INT,
    @ExpenseDate DATETIME,
    @Amount DECIMAL(10,2),
    @Description NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[eMoneyXExpense]
    SET CategoryId   = @CategoryId,
        CurrencyId   = @CurrencyId,
        ExpenseDate  = @ExpenseDate,
        Amount       = @Amount,
        Description  = @Description
    WHERE ExpenseId = @ExpenseId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
