CREATE TABLE [dbo].[eMoneyXExpenseCategory] (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE  -- Example: Food, Travel, Utilities
);
