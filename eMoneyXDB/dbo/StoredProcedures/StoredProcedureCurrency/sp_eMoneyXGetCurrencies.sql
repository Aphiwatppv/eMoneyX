CREATE PROCEDURE [dbo].[sp_eMoneyXGetCurrencies]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CurrencyId, CurrencyCode, CurrencyName
    FROM [dbo].[eMoneyXCurrency]
    ORDER BY CurrencyCode;
END
