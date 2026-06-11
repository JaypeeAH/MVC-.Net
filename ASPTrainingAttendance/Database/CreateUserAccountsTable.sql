-- SQL Script to Create UserAccounts Table
-- Run this script in your SQL Server database

USE [YourDatabaseName];  -- Replace with your actual database name
GO

-- Create UserAccounts table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserAccounts]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserAccounts](
        [AccountId] [int] IDENTITY(1,1) NOT NULL,
        [Email] [nvarchar](255) NOT NULL,
        [PasswordHash] [nvarchar](255) NOT NULL,
   [Salt] [nvarchar](255) NULL,
   [FirstName] [nvarchar](100) NULL,
        [LastName] [nvarchar](100) NULL,
  [Role] [nvarchar](50) NOT NULL CONSTRAINT [DF_UserAccounts_Role] DEFAULT ('User'),
        [IsActive] [bit] NOT NULL CONSTRAINT [DF_UserAccounts_IsActive] DEFAULT ((1)),
        [CreatedDate] [datetime] NOT NULL CONSTRAINT [DF_UserAccounts_CreatedDate] DEFAULT (GETDATE()),
        [LastLoginDate] [datetime] NULL,
        [FailedLoginAttempts] [int] NULL CONSTRAINT [DF_UserAccounts_FailedLoginAttempts] DEFAULT ((0)),
        [LockoutEndDate] [datetime] NULL,
        [PasswordResetToken] [nvarchar](255) NULL,
        [PasswordResetTokenExpiry] [datetime] NULL,
      [UserId] [int] NULL,
        CONSTRAINT [PK_UserAccounts] PRIMARY KEY CLUSTERED ([AccountId] ASC),
        CONSTRAINT [UQ_UserAccounts_Email] UNIQUE NONCLUSTERED ([Email] ASC),
        CONSTRAINT [FK_UserAccounts_refUsers] FOREIGN KEY([UserId]) REFERENCES [dbo].[refUsers] ([UserID]) ON DELETE SET NULL
    );
    
    PRINT 'UserAccounts table created successfully';
END
ELSE
BEGIN
    PRINT 'UserAccounts table already exists';
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UserAccounts_Email' AND object_id = OBJECT_ID('UserAccounts'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_UserAccounts_Email] ON [dbo].[UserAccounts] ([Email] ASC);
    PRINT 'Index IX_UserAccounts_Email created';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UserAccounts_UserId' AND object_id = OBJECT_ID('UserAccounts'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_UserAccounts_UserId] ON [dbo].[UserAccounts] ([UserId] ASC);
    PRINT 'Index IX_UserAccounts_UserId created';
END
GO

-- Insert a default admin account (Password: Admin@123)
-- Note: This is a pre-hashed password for demonstration. In production, use the registration form.
IF NOT EXISTS (SELECT 1 FROM [dbo].[UserAccounts] WHERE [Email] = 'admin@example.com')
BEGIN
    INSERT INTO [dbo].[UserAccounts] 
    ([Email], [PasswordHash], [Salt], [FirstName], [LastName], [Role], [IsActive], [CreatedDate], [FailedLoginAttempts])
    VALUES 
    ('admin@example.com', 
     'YourHashedPasswordHere', -- You'll need to register through the app or use proper hashing
     'YourSaltHere',
     'Admin',
     'User',
   'Admin',
     1,
     GETDATE(),
0);
    
    PRINT 'Default admin account created (Please change password after first login)';
END
GO

PRINT 'Database setup completed successfully!';
PRINT '';
PRINT 'To create your first account:';
PRINT '1. Run the application';
PRINT '2. Navigate to the Register page';
PRINT '3. Fill in your details and create an account';
PRINT '';
PRINT 'OR use the following test credentials through the registration form:';
PRINT '   Email: admin@example.com';
PRINT '   Password: (choose a secure password)';
GO
