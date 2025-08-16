CREATE PROCEDURE [dbo].[sp_eMoneyXGetExpenseCategories]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CategoryId, CategoryName
    FROM [dbo].[eMoneyXExpenseCategory]
    ORDER BY CategoryName;
END