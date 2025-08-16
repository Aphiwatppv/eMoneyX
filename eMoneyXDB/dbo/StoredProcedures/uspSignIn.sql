CREATE PROCEDURE [dbo].[uspSignIn]
(
    @Username NVARCHAR(100),
    @Password NVARCHAR(255)  -- Plain-text password (for demo)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Retrieve the salt & hashed password for this username
    DECLARE @Salt        VARCHAR(255),
            @StoredHash  VARCHAR(255),
            @UserToken   VARCHAR(255);

    SELECT 
        @Salt = Salt,
        @StoredHash = HashPass,
        @UserToken = UserToken
    FROM [dbo].[eMoneyXAuthentication]
    WHERE Username = CAST(@Username AS VARCHAR(100));

    -- Check if user was found
    IF @Salt IS NULL
    BEGIN
        SELECT 'ERROR' AS Status, 'Username does not exist.' AS Message;
        RETURN;
    END

    -- Re-hash the incoming password with the retrieved salt
    DECLARE @IncomingHash VARCHAR(255);
    SELECT @IncomingHash = CONVERT(VARCHAR(255),
                                   HASHBYTES('SHA2_256', @Password + @Salt), 2);

    -- Compare stored hash with the new hash
    IF @StoredHash = @IncomingHash
    BEGIN
        SELECT 
            'SUCCESS' AS Status,
            'Sign-in successful.' AS Message,
            @UserToken AS UserToken;
    END
    ELSE
    BEGIN
        SELECT 'ERROR' AS Status, 'Invalid password.' AS Message;
    END
END;