CREATE PROCEDURE [dbo].[sp_eMoneyXInsertExpenseCategory]
    @CategoryName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[eMoneyXExpenseCategory] (CategoryName)
    VALUES (@CategoryName);

    SELECT SCOPE_IDENTITY() AS NewCategoryId;
END
