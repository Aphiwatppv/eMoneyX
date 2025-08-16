CREATE PROCEDURE [dbo].[uspSignUp]
(
    @Username      NVARCHAR(100),
    @LastName      NVARCHAR(50),
    @DateOfBirth   DATETIME,
    @Email         NVARCHAR(255),
    @Password      NVARCHAR(255) 
)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1) Check if username or email already exists
    IF EXISTS (SELECT 1 FROM [dbo].[eMoneyXAuthentication]
               WHERE Username = CAST(@Username AS VARCHAR(100)))
    BEGIN
        SELECT 'ERROR' AS Status, 'Username already exists.' AS Message;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM [dbo].[eMoneyXUser]
               WHERE Email = @Email)
    BEGIN
        SELECT 'ERROR' AS Status, 'Email already exists.' AS Message;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 2) Generate a Salt (simple example)
        DECLARE @Salt         VARCHAR(255) = CAST(NEWID() AS VARCHAR(255));

        -- 3) Hash the password with the salt.
        --    Using SHA2_256 for demonstration.
        DECLARE @HashedPass   VARCHAR(255);
        SELECT @HashedPass = CONVERT(VARCHAR(255),
                                     HASHBYTES('SHA2_256', @Password + @Salt), 2);

        -- 4) Generate a UserToken (could be a GUID or JWT in real apps).
        DECLARE @UserToken    VARCHAR(255) = CAST(NEWID() AS VARCHAR(255));

        -- 5) Insert into eMoneyXAuthentication
        INSERT INTO [dbo].[eMoneyXAuthentication]
        (
            IdAuthentication,
            Username,
            Salt,
            HashPass,
            UserToken
        )
        VALUES
        (
            NEWID(),                                   -- the PK (GUID)
            CAST(@Username AS VARCHAR(100)),           -- cast NVARCHAR to match table
            @Salt,
            @HashedPass,
            @UserToken
        );

        -- 6) Insert into eMoneyXUser
        INSERT INTO [dbo].[eMoneyXUser]
        (
            Username,
            LastName,
            DateOfBirth,
            Email,
            UserToken
        )
        VALUES
        (
            @Username,
            @LastName,
            @DateOfBirth,
            @Email,
            @UserToken  -- same token, keeps them in sync
        );

        COMMIT TRANSACTION;

        SELECT 
            'SUCCESS' AS Status,
            'User created successfully.' AS Message,
            @UserToken AS UserToken;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 
            'ERROR' AS Status,
            ERROR_MESSAGE() AS Message;
    END CATCH;
END;
GO
