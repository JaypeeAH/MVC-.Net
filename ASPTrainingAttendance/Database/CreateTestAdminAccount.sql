-- Quick Setup: Create Test Admin Account
-- This script creates a ready-to-use admin account for testing
-- ?? WARNING: This is for DEVELOPMENT/TESTING only! Use the registration form in production.

USE [YourDatabaseName];  -- ?? CHANGE THIS to your actual database name
GO

-- =============================================
-- Step 1: Ensure UserAccounts table exists
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserAccounts]') AND type in (N'U'))
BEGIN
    PRINT '? ERROR: UserAccounts table does not exist!';
    PRINT '?? Run the CreateUserAccountsTable.sql script first.';
    RETURN;
END
ELSE
BEGIN
    PRINT '? UserAccounts table found.';
END
GO

-- =============================================
-- Step 2: Instructions to Create Admin Account
-- =============================================
PRINT '';
PRINT '==============================================';
PRINT ' HOW TO CREATE YOUR ADMIN ACCOUNT';
PRINT '==============================================';
PRINT '';
PRINT '?? METHOD 1: Using the Application (RECOMMENDED)';
PRINT '   1. Run your application';
PRINT '   2. Navigate to: /Account/Register';
PRINT '   3. Register with these details:';
PRINT '      - First Name: Admin';
PRINT '      - Last Name: User';
PRINT '      - Email: admin@example.com';
PRINT '      - Password: (choose a secure password)';
PRINT '   4. After registration, run this SQL:';
PRINT '';
PRINT '    UPDATE UserAccounts ';
PRINT '      SET Role = ''Admin'' ';
PRINT '      WHERE Email = ''admin@example.com'';';
PRINT '';
PRINT '==============================================';
PRINT '';
PRINT '?? METHOD 2: Direct Database Insert';
PRINT '   ??  Note: Password must be hashed through the app';
PRINT '   Use Method 1 instead for proper security.';
PRINT '';
PRINT '==============================================';
PRINT '';

-- =============================================
-- Step 3: Check existing accounts
-- =============================================
DECLARE @accountCount INT;
SELECT @accountCount = COUNT(*) FROM [dbo].[UserAccounts];

IF @accountCount > 0
BEGIN
  PRINT '?? Current Accounts in Database:';
    PRINT '==============================================';
    
    SELECT 
        AccountId,
        Email,
  FirstName + ' ' + LastName AS FullName,
        Role,
        IsActive,
        CONVERT(VARCHAR, CreatedDate, 120) AS CreatedDate,
        CASE 
     WHEN LockoutEndDate IS NOT NULL AND LockoutEndDate > GETDATE() 
    THEN 'LOCKED' 
 ELSE 'Active' 
        END AS Status
  FROM [dbo].[UserAccounts]
    ORDER BY CreatedDate DESC;
    
    PRINT '';
 PRINT '==============================================';
END
ELSE
BEGIN
    PRINT '?? No accounts found in database.';
    PRINT '   Please use the registration form to create your first account.';
END
GO

-- =============================================
-- Step 4: Utility Scripts
-- =============================================
PRINT '';
PRINT '???  USEFUL SCRIPTS';
PRINT '==============================================';
PRINT '';
PRINT '-- Make an existing user an Admin:';
PRINT 'UPDATE UserAccounts SET Role = ''Admin'' WHERE Email = ''user@example.com'';';
PRINT '';
PRINT '-- Unlock a locked account:';
PRINT 'UPDATE UserAccounts SET FailedLoginAttempts = 0, LockoutEndDate = NULL WHERE Email = ''user@example.com'';';
PRINT '';
PRINT '-- Activate an inactive account:';
PRINT 'UPDATE UserAccounts SET IsActive = 1 WHERE Email = ''user@example.com'';';
PRINT '';
PRINT '-- Delete a test account:';
PRINT 'DELETE FROM UserAccounts WHERE Email = ''test@example.com'';';
PRINT '';
PRINT '==============================================';
GO

-- =============================================
-- Step 5: Sample Data for Testing (Optional)
-- =============================================
PRINT '';
PRINT '?? NEXT STEPS:';
PRINT '==============================================';
PRINT '1. ? Table is ready';
PRINT '2. ?? Run your application';
PRINT '3. ?? Navigate to: https://localhost:XXXX/Account/Register';
PRINT '4. ?? Create your admin account';
PRINT '5. ?? Run: UPDATE UserAccounts SET Role = ''Admin'' WHERE Email = ''your-email'';';
PRINT '6. ?? Login with admin privileges!';
PRINT '';
PRINT '==============================================';
PRINT '';
PRINT '?? TIP: Save the "USEFUL SCRIPTS" section above for later use!';
PRINT '';
GO
