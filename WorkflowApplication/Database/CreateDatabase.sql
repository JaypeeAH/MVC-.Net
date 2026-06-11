-- =====================================================
-- GROUP MAILBOX WORKFLOW APPLICATION DATABASE SCHEMA
-- Enhanced version with additional features
-- =====================================================

-- Create Database (if not exists)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'WorkflowApplicationDB')
BEGIN
    CREATE DATABASE WorkflowApplicationDB;
END
GO

USE WorkflowApplicationDB;
GO

-- =====================================================
-- 1. USERS TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(100) NOT NULL UNIQUE,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        Department NVARCHAR(100),
        Role NVARCHAR(50) NOT NULL, -- 'Admin', 'Manager', 'Agent', 'Viewer'
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        LastModifiedDate DATETIME NOT NULL DEFAULT GETDATE(),
        AzureADID NVARCHAR(255), -- For Azure AD integration
        Signature NVARCHAR(MAX) -- Email signature
    );
    
    -- Insert default admin user
    INSERT INTO Users (Username, Email, FirstName, LastName, Role, IsActive)
    VALUES ('admin', 'admin@company.com', 'System', 'Administrator', 'Admin', 1);
END
GO

-- =====================================================
-- 2. ASSIGNMENT RULES TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AssignmentRules')
BEGIN
    CREATE TABLE AssignmentRules (
        RuleID INT PRIMARY KEY IDENTITY(1,1),
        RuleName NVARCHAR(255) NOT NULL,
        Description NVARCHAR(500),
        Priority INT NOT NULL, -- Lower number = higher priority
        IsActive BIT NOT NULL DEFAULT 1,
        AssignToUserID INT NOT NULL,
        CreatedByUserID INT NOT NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        LastModifiedDate DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (AssignToUserID) REFERENCES Users(UserID),
        FOREIGN KEY (CreatedByUserID) REFERENCES Users(UserID)
    );
END
GO

-- =====================================================
-- 3. RULE CONDITIONS TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RuleConditions')
BEGIN
    CREATE TABLE RuleConditions (
        ConditionID INT PRIMARY KEY IDENTITY(1,1),
        RuleID INT NOT NULL,
        FieldType NVARCHAR(50) NOT NULL, -- 'Subject', 'Body', 'Sender', 'RecipientCC', 'RecipientTO'
        OperatorType NVARCHAR(50) NOT NULL, -- 'Contains', 'StartsWith', 'EndsWith', 'Equals', 'NotContains'
        ConditionValue NVARCHAR(500) NOT NULL,
        MatchCase BIT NOT NULL DEFAULT 0,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (RuleID) REFERENCES AssignmentRules(RuleID) ON DELETE CASCADE
    );
END
GO

-- =====================================================
-- 4. CASES TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Cases')
BEGIN
    CREATE TABLE Cases (
        CaseID INT PRIMARY KEY IDENTITY(1,1),
        OriginEmailID NVARCHAR(500) NOT NULL UNIQUE, -- Microsoft Graph email ID
        CaseNumber NVARCHAR(50) NOT NULL UNIQUE, -- Auto-generated: CASE-YYYY-MM-00001
        SenderEmail NVARCHAR(255) NOT NULL,
        SenderName NVARCHAR(255),
        Subject NVARCHAR(500) NOT NULL,
        BodyPlainText NVARCHAR(MAX),
        BodyHTML NVARCHAR(MAX),
        Status NVARCHAR(50) NOT NULL DEFAULT 'New', -- 'New', 'Assigned', 'InProgress', 'OnHold', 'Resolved', 'Closed'
        Priority INT NOT NULL DEFAULT 2, -- 1=Critical, 2=High, 3=Normal, 4=Low
        Category NVARCHAR(100),
        AssignedToUserID INT,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        LastModifiedDate DATETIME NOT NULL DEFAULT GETDATE(),
        ClosedDate DATETIME,
        ReceivedDate DATETIME NOT NULL,
        IsAutoAssigned BIT NOT NULL DEFAULT 0,
        AutoAssignedByRuleID INT,
        FOREIGN KEY (AssignedToUserID) REFERENCES Users(UserID),
        FOREIGN KEY (AutoAssignedByRuleID) REFERENCES AssignmentRules(RuleID)
    );
    
    CREATE INDEX IX_Cases_Status ON Cases(Status);
    CREATE INDEX IX_Cases_AssignedToUserID ON Cases(AssignedToUserID);
    CREATE INDEX IX_Cases_ReceivedDate ON Cases(ReceivedDate DESC);
    CREATE INDEX IX_Cases_SenderEmail ON Cases(SenderEmail);
END
GO

-- =====================================================
-- 5. EMAIL ATTACHMENTS TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EmailAttachments')
BEGIN
    CREATE TABLE EmailAttachments (
        AttachmentID INT PRIMARY KEY IDENTITY(1,1),
        CaseID INT NOT NULL,
        FileName NVARCHAR(255) NOT NULL,
        FileSize BIGINT,
        ContentType NVARCHAR(100),
        StoragePath NVARCHAR(500), -- Path to stored file (local or blob)
        GraphAttachmentID NVARCHAR(500), -- Microsoft Graph attachment ID
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (CaseID) REFERENCES Cases(CaseID) ON DELETE CASCADE
    );
END
GO

-- =====================================================
-- 6. CASE COMMUNICATIONS TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CaseCommunications')
BEGIN
    CREATE TABLE CaseCommunications (
        CommunicationID INT PRIMARY KEY IDENTITY(1,1),
        CaseID INT NOT NULL,
        MessageType NVARCHAR(50) NOT NULL, -- 'IncomingEmail', 'UserResponse', 'InternalNote', 'SystemNote'
        FromUserID INT, -- NULL for incoming external emails
        FromEmail NVARCHAR(255),
        FromName NVARCHAR(255),
        ToEmail NVARCHAR(255),
        ToCC NVARCHAR(MAX), -- Semicolon separated list
        ToBCC NVARCHAR(MAX), -- Semicolon separated list
        Subject NVARCHAR(500),
        BodyPlainText NVARCHAR(MAX),
        BodyHTML NVARCHAR(MAX),
        OriginalGraphEmailID NVARCHAR(500), -- For tracking Graph API emails
        SentDate DATETIME,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        IsRead BIT NOT NULL DEFAULT 0,
        ReadDate DATETIME,
        FOREIGN KEY (CaseID) REFERENCES Cases(CaseID) ON DELETE CASCADE,
        FOREIGN KEY (FromUserID) REFERENCES Users(UserID)
    );
    
    CREATE INDEX IX_CaseCommunications_CaseID ON CaseCommunications(CaseID);
    CREATE INDEX IX_CaseCommunications_MessageType ON CaseCommunications(MessageType);
    CREATE INDEX IX_CaseCommunications_CreatedDate ON CaseCommunications(CreatedDate DESC);
END
GO

-- =====================================================
-- 7. COMMUNICATION ATTACHMENTS TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CommunicationAttachments')
BEGIN
    CREATE TABLE CommunicationAttachments (
        AttachmentID INT PRIMARY KEY IDENTITY(1,1),
        CommunicationID INT NOT NULL,
        FileName NVARCHAR(255) NOT NULL,
        FileSize BIGINT,
        ContentType NVARCHAR(100),
        StoragePath NVARCHAR(500),
        GraphAttachmentID NVARCHAR(500),
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (CommunicationID) REFERENCES CaseCommunications(CommunicationID) ON DELETE CASCADE
    );
END
GO

-- =====================================================
-- 8. CASE ASSIGNMENT HISTORY TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CaseAssignmentHistory')
BEGIN
    CREATE TABLE CaseAssignmentHistory (
        AssignmentHistoryID INT PRIMARY KEY IDENTITY(1,1),
        CaseID INT NOT NULL,
        PreviousAssignedUserID INT,
        NewAssignedUserID INT NOT NULL,
        AssignedByUserID INT NOT NULL,
        AssignmentDate DATETIME NOT NULL DEFAULT GETDATE(),
        Reason NVARCHAR(500),
        IsAutoAssignment BIT NOT NULL DEFAULT 0,
        RuleID INT,
        FOREIGN KEY (CaseID) REFERENCES Cases(CaseID) ON DELETE CASCADE,
        FOREIGN KEY (PreviousAssignedUserID) REFERENCES Users(UserID),
        FOREIGN KEY (NewAssignedUserID) REFERENCES Users(UserID),
        FOREIGN KEY (AssignedByUserID) REFERENCES Users(UserID),
        FOREIGN KEY (RuleID) REFERENCES AssignmentRules(RuleID)
    );
    
    CREATE INDEX IX_CaseAssignmentHistory_CaseID ON CaseAssignmentHistory(CaseID);
    CREATE INDEX IX_CaseAssignmentHistory_AssignmentDate ON CaseAssignmentHistory(AssignmentDate DESC);
END
GO

-- =====================================================
-- 9. CASE STATUS HISTORY TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CaseStatusHistory')
BEGIN
    CREATE TABLE CaseStatusHistory (
        StatusHistoryID INT PRIMARY KEY IDENTITY(1,1),
        CaseID INT NOT NULL,
        PreviousStatus NVARCHAR(50),
        NewStatus NVARCHAR(50) NOT NULL,
        ChangedByUserID INT NOT NULL,
        ChangedDate DATETIME NOT NULL DEFAULT GETDATE(),
        Reason NVARCHAR(500),
        FOREIGN KEY (CaseID) REFERENCES Cases(CaseID) ON DELETE CASCADE,
        FOREIGN KEY (ChangedByUserID) REFERENCES Users(UserID)
    );
    
    CREATE INDEX IX_CaseStatusHistory_CaseID ON CaseStatusHistory(CaseID);
    CREATE INDEX IX_CaseStatusHistory_ChangedDate ON CaseStatusHistory(ChangedDate DESC);
END
GO

-- =====================================================
-- 10. APPLICATION SETTINGS TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ApplicationSettings')
BEGIN
    CREATE TABLE ApplicationSettings (
        SettingID INT PRIMARY KEY IDENTITY(1,1),
        SettingKey NVARCHAR(255) NOT NULL UNIQUE,
        SettingValue NVARCHAR(MAX),
        SettingType NVARCHAR(50), -- 'String', 'Int', 'Boolean', 'DateTime'
        Description NVARCHAR(500),
        LastModifiedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
    
    -- Insert default settings
    INSERT INTO ApplicationSettings (SettingKey, SettingValue, SettingType, Description)
    VALUES 
        ('GroupMailboxEmail', 'GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com', 'String', 'Group mailbox email address'),
        ('SyncIntervalMinutes', '5', 'Int', 'Email sync interval in minutes'),
        ('MaxEmailsPerSync', '50', 'Int', 'Maximum emails to fetch per sync'),
        ('MaxFileSizeMB', '25', 'Int', 'Maximum file size for attachments in MB');
END
GO

-- =====================================================
-- 11. MAILBOX SYNC LOG TABLE
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MailboxSyncLog')
BEGIN
    CREATE TABLE MailboxSyncLog (
        SyncLogID INT PRIMARY KEY IDENTITY(1,1),
        SyncStartTime DATETIME NOT NULL,
        SyncEndTime DATETIME,
        EmailsFetched INT DEFAULT 0,
        EmailsProcessed INT DEFAULT 0,
        ErrorMessage NVARCHAR(MAX),
        Status NVARCHAR(50), -- 'InProgress', 'Completed', 'Failed'
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

PRINT 'Database schema created successfully!';
GO
