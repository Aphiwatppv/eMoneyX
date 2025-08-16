CREATE TABLE [dbo].[eMoneyXExpense] (
    ExpenseId INT IDENTITY(1,1) PRIMARY KEY,
    IdUser INT NOT NULL,
    CategoryId INT NOT NULL,
    CurrencyId INT NOT NULL,
    ExpenseDate DATETIME NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(255) NULL,
    CreateDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_eMoneyXExpense_eMoneyXUser FOREIGN KEY (IdUser)
        REFERENCES [dbo].[eMoneyXUser](IdUser),
    CONSTRAINT FK_eMoneyXExpense_eMoneyXExpenseCategory FOREIGN KEY (CategoryId)
        REFERENCES [dbo].[eMoneyXExpenseCategory](CategoryId),
    CONSTRAINT FK_eMoneyXExpense_eMoneyXCurrency FOREIGN KEY (CurrencyId)
        REFERENCES [dbo].[eMoneyXCurrency](CurrencyId)
);
