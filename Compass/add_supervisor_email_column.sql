-- Add LSW_SupervisorEmail column to LSW_SupervisorDIM table
-- Run this SQL script on your database

USE DBCompass;
GO

-- Add the column if it doesn't exist
IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'LSW_SupervisorDIM' 
    AND COLUMN_NAME = 'LSW_SupervisorEmail'
)
BEGIN
    ALTER TABLE dbo.LSW_SupervisorDIM
    ADD LSW_SupervisorEmail VARCHAR(255) NULL;
    
    PRINT 'Column LSW_SupervisorEmail added successfully';
END
ELSE
BEGIN
    PRINT 'Column LSW_SupervisorEmail already exists';
END
GO

-- Optional: Update existing supervisor emails
-- Update with actual email addresses for each supervisor
UPDATE dbo.LSW_SupervisorDIM
SET LSW_SupervisorEmail = 
    CASE LSW_SupervisorID
        WHEN 1 THEN 'lovelyangel.canonigo@cardinalhealth.com'
        WHEN 2 THEN 'elyana.rausa@cardinalhealth.com'
        WHEN 3 THEN 'gabriel.salva@cardinalhealth.com'
        WHEN 4 THEN 'markanthony.hernandez@cardinalhealth.com'
        WHEN 5 THEN 'angel.mortel@cardinalhealth.com'
        -- Add more supervisors as needed
        ELSE LOWER(REPLACE(LSW_SupervisorName, ' ', '.')) + '@cardinalhealth.com'
    END
WHERE LSW_SupervisorEmail IS NULL;

GO

-- Verify the update
SELECT LSW_SupervisorID, LSW_SupervisorName, LSW_SupervisorEmail
FROM dbo.LSW_SupervisorDIM;
GO
