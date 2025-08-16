CREATE PROCEDURE [dbo].[sp_eMoneyXDeleteCurrency]
    @CurrencyId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[eMoneyXCurrency]
    WHERE CurrencyId = @CurrencyId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
