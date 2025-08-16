CREATE PROCEDURE [dbo].[sp_eMoneyXInsertExpense]
    @IdUser INT,
    @CategoryId INT,
    @CurrencyId INT,
    @ExpenseDate DATETIME,
    @Amount DECIMAL(10,2),
    @Description NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[eMoneyXExpense]
        (IdUser, CategoryId, CurrencyId, ExpenseDate, Amount, Description, CreateDate)
    VALUES
        (@IdUser, @CategoryId, @CurrencyId, @ExpenseDate, @Amount, @Description, GETDATE());

    -- Return the new ExpenseId
    SELECT SCOPE_IDENTITY() AS NewExpenseId;
END
