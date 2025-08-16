CREATE PROCEDURE [dbo].[sp_eMoneyXUpdateExpenseCategory]
    @CategoryId INT,
    @CategoryName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[eMoneyXExpenseCategory]
    SET CategoryName = @CategoryName
    WHERE CategoryId = @CategoryId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
