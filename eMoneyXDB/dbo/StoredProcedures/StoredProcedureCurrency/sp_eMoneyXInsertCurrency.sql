CREATE PROCEDURE [dbo].[sp_eMoneyXInsertCurrency]
    @CurrencyCode NVARCHAR(3),
    @CurrencyName NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[eMoneyXCurrency] (CurrencyCode, CurrencyName)
    VALUES (@CurrencyCode, @CurrencyName);

    SELECT SCOPE_IDENTITY() AS NewCurrencyId;
END
