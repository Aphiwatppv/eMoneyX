CREATE TABLE [dbo].[eMoneyXAuthentication]
(
    IdAuthentication UNIQUEIDENTIFIER NOT NULL 
        DEFAULT NEWID() 
        PRIMARY KEY,
    Username       VARCHAR(100) UNIQUE NOT NULL,
    Salt           VARCHAR(255) NOT NULL,
    HashPass       VARCHAR(255) NOT NULL,
    UserToken      VARCHAR(255) NOT NULL UNIQUE,
    CreateDate     DATETIME     DEFAULT GETDATE()
);
