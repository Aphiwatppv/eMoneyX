CREATE PROCEDURE [dbo].[sp_eMoneyXUpdateCurrency]
    @CurrencyId INT,
    @CurrencyCode NVARCHAR(3),
    @CurrencyName NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[eMoneyXCurrency]
    SET CurrencyCode = @CurrencyCode,
        CurrencyName = @CurrencyName
    WHERE CurrencyId = @CurrencyId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
