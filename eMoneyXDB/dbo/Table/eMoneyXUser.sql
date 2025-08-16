CREATE TABLE [dbo].[eMoneyXUser]
(
	IdUser INT IDENTITY(10000,1) PRIMARY KEY,
    Username     NVARCHAR(100)   NOT NULL,
    LastName     NVARCHAR(50)    NOT NULL,
    DateOfbirth  DATETIME NOT NULL,
    Email        NVARCHAR(255)  UNIQUE NOT NULL,
    UserToken    NVARCHAR(100)  NOT NULL UNIQUE,
    CreateDate   DATETIME      DEFAULT GETDATE()
)
