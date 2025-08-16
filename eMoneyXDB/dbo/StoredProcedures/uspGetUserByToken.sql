CREATE PROCEDURE [dbo].[uspGetUserByToken]
(
    @UserToken NVARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        IdUser,
        Username,
        LastName,
        DateOfBirth,
        Email,
        CreateDate
    FROM [dbo].[eMoneyXUser]
    WHERE UserToken = @UserToken;
END;
