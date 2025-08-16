CREATE PROCEDURE [dbo].[sp_eMoneyXDeleteExpenseCategory]
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[eMoneyXExpenseCategory]
    WHERE CategoryId = @CategoryId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
