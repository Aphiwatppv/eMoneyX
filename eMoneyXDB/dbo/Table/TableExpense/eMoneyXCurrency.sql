CREATE TABLE [dbo].[eMoneyXCurrency] (
    CurrencyId INT IDENTITY(1,1) PRIMARY KEY,
    CurrencyCode NVARCHAR(3) NOT NULL UNIQUE,  -- Example: USD, EUR
    CurrencyName NVARCHAR(50) NOT NULL
);
