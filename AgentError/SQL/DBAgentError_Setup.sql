-- ============================================================
--  DBAgentError - Full Database Setup Script
--  Run this in SSMS against your SQL Server instance.
--  Server: WPEC5009SDSQL01
-- ============================================================

USE master;
GO

-- ============================================================
--  1. CREATE DATABASE
-- ============================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DBAgentError')
BEGIN
    CREATE DATABASE DBAgentError;
    PRINT 'Database DBAgentError created.';
END
ELSE
    PRINT 'Database DBAgentError already exists. Skipping creation.';
GO

USE DBAgentError;
GO

-- ============================================================
--  2. DIMENSION TABLE: dimErrorCategory
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'dimErrorCategory')
BEGIN
    CREATE TABLE dimErrorCategory (
        Id            INT           IDENTITY(1,1)   NOT NULL,
        ErrorCategory VARCHAR(100)                  NULL,
        ErrorSeverity VARCHAR(20)                   NULL,   -- e.g. Low, Medium, High, Critical
        IsActive      BIT                           NULL    CONSTRAINT DF_dimErrorCategory_IsActive DEFAULT (1),

        CONSTRAINT PK_dimErrorCategory PRIMARY KEY CLUSTERED (Id ASC)
    );
    PRINT 'Table dimErrorCategory created.';
END
ELSE
    PRINT 'Table dimErrorCategory already exists. Skipping.';
GO

-- ============================================================
--  3. DIMENSION TABLE: dimEmployee
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'dimEmployee')
BEGIN
    CREATE TABLE dimEmployee (
        Id           INT           IDENTITY(1,1)   NOT NULL,
        SupervisorId INT                           NULL,     -- self-referencing FK
        FirstName    VARCHAR(100)                  NULL,
        LastName     VARCHAR(100)                  NULL,
        Email        VARCHAR(200)                  NULL,
        Position     VARCHAR(50)                   NULL,     -- 'Supervisor' | 'Agent'
        Role         VARCHAR(50)                   NULL,     -- 'Admin' | 'User'
        Department   VARCHAR(100)                  NULL,
        IsActive     BIT                           NOT NULL  CONSTRAINT DF_dimEmployee_IsActive DEFAULT (1),

        CONSTRAINT PK_dimEmployee PRIMARY KEY CLUSTERED (Id ASC),
        CONSTRAINT FK_dimEmployee_Supervisor
            FOREIGN KEY (SupervisorId) REFERENCES dimEmployee (Id)
    );
    PRINT 'Table dimEmployee created.';
END
ELSE
    PRINT 'Table dimEmployee already exists. Skipping.';
GO

-- ============================================================
--  4. FACT TABLE: ftAgentError
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ftAgentError')
BEGIN
    CREATE TABLE ftAgentError (
        Id                  INT             IDENTITY(1,1)   NOT NULL,
        fkAgent             INT                             NOT NULL,   -- Position = Agent
        fkSupervisor        INT                             NOT NULL,   -- Position = Supervisor
        fkCreatedBy         INT                             NOT NULL,   -- Audit Column
        fkModifiedBy        INT                             NULL,       -- Audit Column
        fkdimErrorCategory  INT                             NOT NULL,   -- Rep Error Category
        DateReviewed        DATETIME                        NULL,
        DateTouchedByRep    DATETIME                        NULL,
        AccountNumber       VARCHAR(50)                     NULL,
        OrderNumber         VARCHAR(50)                     NULL,
        OrderType           VARCHAR(50)                     NULL,       -- 'New Order' | 'Re-Order'
        Supply              VARCHAR(200)                    NULL,
        IsContinueCare      BIT                             NULL,       -- Yes/No
        IsPossibleLoopback  BIT                             NULL,       -- Yes/No
        IsRepCoached        BIT                             NULL,       -- Yes/No
        TotalAmount         DECIMAL(10,2)                   NULL,
        CorrectionAction    VARCHAR(500)                    NULL,       -- Action taken to correct the rep error
        Notes               VARCHAR(MAX)                    NULL,
        CreatedAt           DATETIME                        NOT NULL    CONSTRAINT DF_ftAgentError_CreatedAt DEFAULT (GETDATE()),
        ModifiedAt          DATETIME                        NULL,

        CONSTRAINT PK_ftAgentError PRIMARY KEY CLUSTERED (Id ASC),

        CONSTRAINT FK_ftAgentError_Agent
            FOREIGN KEY (fkAgent)            REFERENCES dimEmployee (Id),
        CONSTRAINT FK_ftAgentError_Supervisor
            FOREIGN KEY (fkSupervisor)       REFERENCES dimEmployee (Id),
        CONSTRAINT FK_ftAgentError_CreatedBy
            FOREIGN KEY (fkCreatedBy)        REFERENCES dimEmployee (Id),
        CONSTRAINT FK_ftAgentError_ModifiedBy
            FOREIGN KEY (fkModifiedBy)       REFERENCES dimEmployee (Id),
        CONSTRAINT FK_ftAgentError_ErrorCategory
            FOREIGN KEY (fkdimErrorCategory) REFERENCES dimErrorCategory (Id)
    );
    PRINT 'Table ftAgentError created.';
END
ELSE
    PRINT 'Table ftAgentError already exists. Skipping.';
GO

-- ============================================================
--  5. INDEXES for common query patterns
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ftAgentError_fkSupervisor' AND object_id = OBJECT_ID('ftAgentError'))
    CREATE NONCLUSTERED INDEX IX_ftAgentError_fkSupervisor
        ON ftAgentError (fkSupervisor)
        INCLUDE (fkAgent, fkdimErrorCategory, CreatedAt, IsRepCoached, TotalAmount);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ftAgentError_fkAgent' AND object_id = OBJECT_ID('ftAgentError'))
    CREATE NONCLUSTERED INDEX IX_ftAgentError_fkAgent
        ON ftAgentError (fkAgent)
        INCLUDE (fkSupervisor, fkdimErrorCategory, CreatedAt);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ftAgentError_CreatedAt' AND object_id = OBJECT_ID('ftAgentError'))
    CREATE NONCLUSTERED INDEX IX_ftAgentError_CreatedAt
        ON ftAgentError (CreatedAt DESC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_dimEmployee_Email' AND object_id = OBJECT_ID('dimEmployee'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_dimEmployee_Email
        ON dimEmployee (Email)
        WHERE Email IS NOT NULL;
GO

PRINT 'Indexes created.';
GO

-- ============================================================
--  6. SEED DATA: dimErrorCategory
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dimErrorCategory)
BEGIN
    INSERT INTO dimErrorCategory (ErrorCategory, ErrorSeverity, IsActive) VALUES
        ('Wrong Product Shipped',           'High',     1),
        ('Incorrect Patient Info',          'High',     1),
        ('Missing Documentation',           'Medium',   1),
        ('Duplicate Order',                 'Medium',   1),
        ('Wrong Quantity',                  'Medium',   1),
        ('Billing Error',                   'High',     1),
        ('Incorrect Order Type',            'Low',      1),
        ('Authorization Missing',           'Critical', 1),
        ('Wrong Diagnosis Code',            'High',     1),
        ('Delivery Address Error',          'Medium',   1),
        ('Equipment Not Returned',          'Low',      1),
        ('Continue Care Not Set Up',        'High',     1),
        ('Loopback Not Documented',         'Medium',   1),
        ('Incorrect Supply Selected',       'Medium',   1),
        ('Patient Eligibility Not Checked', 'Critical', 1);

    PRINT 'Seed data inserted into dimErrorCategory.';
END
ELSE
    PRINT 'dimErrorCategory already has data. Skipping seed.';
GO

-- ============================================================
--  7. SEED DATA: dimEmployee
--     Supervisors first (no SupervisorId), then Agents
--     Passwords are NOT stored here - login uses Email only.
--     Add a PasswordHash column later if needed.
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dimEmployee)
BEGIN
    -- Supervisors
    INSERT INTO dimEmployee (SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive) VALUES
        (NULL, 'Maria',   'Santos',   'maria.santos@cardinalhealth.com',   'Supervisor', 'Admin', 'CSS Operations', 1),
        (NULL, 'James',   'Rivera',   'james.rivera@cardinalhealth.com',   'Supervisor', 'Admin', 'CSS Operations', 1),
        (NULL, 'Angela',  'Cruz',     'angela.cruz@cardinalhealth.com',    'Supervisor', 'User',  'CSS Support',    1);

    -- Agents under Maria Santos (Id = 1)
    INSERT INTO dimEmployee (SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive) VALUES
        (1, 'John',    'Dela Cruz', 'john.delacruz@cardinalhealth.com',  'Agent', 'User', 'CSS Operations', 1),
        (1, 'Sarah',   'Reyes',     'sarah.reyes@cardinalhealth.com',    'Agent', 'User', 'CSS Operations', 1),
        (1, 'Michael', 'Tan',       'michael.tan@cardinalhealth.com',    'Agent', 'User', 'CSS Operations', 1),
        (1, 'Grace',   'Lim',       'grace.lim@cardinalhealth.com',      'Agent', 'User', 'CSS Operations', 1);

    -- Agents under James Rivera (Id = 2)
    INSERT INTO dimEmployee (SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive) VALUES
        (2, 'Carlos',  'Garcia',    'carlos.garcia@cardinalhealth.com',  'Agent', 'User', 'CSS Operations', 1),
        (2, 'Lea',     'Mendoza',   'lea.mendoza@cardinalhealth.com',    'Agent', 'User', 'CSS Operations', 1),
        (2, 'Paolo',   'Aquino',    'paolo.aquino@cardinalhealth.com',   'Agent', 'User', 'CSS Operations', 1);

    -- Agents under Angela Cruz (Id = 3)
    INSERT INTO dimEmployee (SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive) VALUES
        (3, 'Nina',    'Villanueva','nina.villanueva@cardinalhealth.com','Agent', 'User', 'CSS Support',    1),
        (3, 'Ramon',   'Pascual',   'ramon.pascual@cardinalhealth.com',  'Agent', 'User', 'CSS Support',    1);

    PRINT 'Seed data inserted into dimEmployee.';
END
ELSE
    PRINT 'dimEmployee already has data. Skipping seed.';
GO

-- ============================================================
--  8. SEED DATA: ftAgentError  (sample error logs)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM ftAgentError)
BEGIN
    -- Errors logged by Supervisor Maria Santos (Id=1) for her agents
    INSERT INTO ftAgentError
        (fkAgent, fkSupervisor, fkCreatedBy, fkModifiedBy, fkdimErrorCategory,
         DateReviewed, DateTouchedByRep, AccountNumber, OrderNumber, OrderType,
         Supply, IsContinueCare, IsPossibleLoopback, IsRepCoached,
         TotalAmount, CorrectionAction, Notes, CreatedAt)
    VALUES
        (4, 1, 1, NULL, 1,  '2025-01-10', '2025-01-12', 'ACC-1001', 'ORD-5001', 'New Order',  'CPAP Mask',        1, 0, 1,  125.00, 'Order Corrected and Resubmitted', 'Agent sent wrong mask size.',       '2025-01-10'),
        (5, 1, 1, NULL, 3,  '2025-01-15', NULL,         'ACC-1002', 'ORD-5002', 'Re-Order',   'Nebulizer',        0, 0, 0,   89.50, 'Documentation Requested',         'CMN was missing from the file.',    '2025-01-15'),
        (6, 1, 1, NULL, 6,  '2025-01-20', '2025-01-22', 'ACC-1003', 'ORD-5003', 'New Order',  'Wheelchair',       1, 0, 1,  450.00, 'Billing Corrected',               'Billed wrong payor.',               '2025-01-20'),
        (4, 1, 1, NULL, 4,  '2025-02-03', '2025-02-05', 'ACC-1004', 'ORD-5004', 'Re-Order',   'Oxygen Concentrator',0,1, 0,  310.00, 'Duplicate Removed',              'Duplicate submission detected.',    '2025-02-03'),
        (7, 1, 1, NULL, 12, '2025-02-14', '2025-02-15', 'ACC-1005', 'ORD-5005', 'New Order',  'Hospital Bed',     1, 0, 1,  780.00, 'Continue Care Set Up',            'Patient needed ongoing supply.',    '2025-02-14'),
        (5, 1, 1, NULL, 8,  '2025-02-20', NULL,         'ACC-1006', 'ORD-5006', 'New Order',  'CPAP Machine',     1, 0, 0, 1200.00, 'Authorization Obtained',          'Auth was missing before shipping.', '2025-02-20'),
        (6, 1, 1, NULL, 2,  '2025-03-01', '2025-03-02', 'ACC-1007', 'ORD-5007', 'Re-Order',   'Nebulizer Kit',    0, 0, 1,   55.00, 'Patient Info Updated',            'Wrong DOB entered.',                '2025-03-01'),
        (4, 1, 1, NULL, 5,  '2025-03-10', '2025-03-11', 'ACC-1008', 'ORD-5008', 'Re-Order',   'Glucose Monitor',  0, 0, 1,   95.00, 'Quantity Corrected',              'Sent 2 units instead of 1.',        '2025-03-10'),
        (7, 1, 1, NULL, 9,  '2025-03-18', NULL,         'ACC-1009', 'ORD-5009', 'New Order',  'Prosthetic Limb',  0, 0, 0, 3200.00, 'Diagnosis Code Fixed',            'ICD code mismatch with CMN.',       '2025-03-18'),
        (5, 1, 1, NULL, 1,  '2025-04-02', '2025-04-03', 'ACC-1010', 'ORD-5010', 'New Order',  'CPAP Mask',        1, 1, 1,  135.00, 'Order Corrected and Resubmitted', 'Possible loopback on reorder.',     '2025-04-02'),

    -- Errors logged by Supervisor James Rivera (Id=2) for his agents
        (8, 2, 2, NULL, 3,  '2025-01-08', NULL,         'ACC-2001', 'ORD-6001', 'New Order',  'Infusion Pump',    0, 0, 1,  670.00, 'Documentation Completed',         'Missing prescription on file.',     '2025-01-08'),
        (9, 2, 2, NULL, 7,  '2025-01-25', '2025-01-26', 'ACC-2002', 'ORD-6002', 'Re-Order',   'Enteral Formula',  1, 0, 0,  210.00, 'Order Type Corrected',            'Marked as new instead of reorder.', '2025-01-25'),
        (10,2, 2, NULL, 6,  '2025-02-08', '2025-02-09', 'ACC-2003', 'ORD-6003', 'New Order',  'Power Wheelchair', 1, 0, 1, 4500.00, 'Billing Resubmitted',             'Wrong insurance billed.',           '2025-02-08'),
        (8, 2, 2, NULL, 12, '2025-02-22', '2025-02-24', 'ACC-2004', 'ORD-6004', 'Re-Order',   'Oxygen Tubing',    1, 0, 1,   28.00, 'Continue Care Enrolled',          'Patient not enrolled in CC.',       '2025-02-22'),
        (9, 2, 2, NULL, 8,  '2025-03-05', NULL,         'ACC-2005', 'ORD-6005', 'New Order',  'BIPAP Machine',    1, 0, 0, 1800.00, 'Authorization Resubmitted',       'Insurance auth expired.',           '2025-03-05'),
        (10,2, 2, NULL, 5,  '2025-03-20', '2025-03-21', 'ACC-2006', 'ORD-6006', 'Re-Order',   'Catheter Kit',     0, 0, 1,   42.00, 'Quantity Adjusted',               'Ordered 3 months supply in error.', '2025-03-20'),
        (8, 2, 2, NULL, 2,  '2025-04-04', '2025-04-05', 'ACC-2007', 'ORD-6007', 'New Order',  'Suction Machine',  0, 0, 1,  320.00, 'Patient Info Corrected',          'Address was outdated.',             '2025-04-04'),
        (9, 2, 2, NULL, 9,  '2025-04-15', NULL,         'ACC-2008', 'ORD-6008', 'New Order',  'Orthotic Brace',   0, 0, 0,  185.00, 'Diagnosis Code Updated',          'Submitted with wrong DX code.',     '2025-04-15'),

    -- Errors logged by Supervisor Angela Cruz (Id=3) for her agents
        (11,3, 3, NULL, 4,  '2025-01-12', '2025-01-14', 'ACC-3001', 'ORD-7001', 'Re-Order',   'Feeding Tube',     1, 0, 1,   75.00, 'Duplicate Voided',                'Agent submitted twice.',            '2025-01-12'),
        (12,3, 3, NULL, 6,  '2025-02-01', '2025-02-03', 'ACC-3002', 'ORD-7002', 'New Order',  'Hospital Bed',     1, 0, 1,  820.00, 'Billing Corrected',               'Billed at wrong rate.',             '2025-02-01'),
        (11,3, 3, NULL, 3,  '2025-02-18', NULL,         'ACC-3003', 'ORD-7003', 'New Order',  'Ventilator',       1, 0, 0, 5600.00, 'Documents Requested from MD',     'Clinical notes not attached.',      '2025-02-18'),
        (12,3, 3, NULL, 1,  '2025-03-08', '2025-03-09', 'ACC-3004', 'ORD-7004', 'Re-Order',   'CPAP Headgear',    1, 1, 1,   48.00, 'Order Corrected and Resubmitted', 'Wrong part number submitted.',      '2025-03-08'),
        (11,3, 3, NULL, 8,  '2025-03-25', NULL,         'ACC-3005', 'ORD-7005', 'New Order',  'Power Scooter',    0, 0, 0, 2100.00, 'Waiting for Auth',                'No prior auth obtained.',           '2025-03-25'),
        (12,3, 3, NULL, 5,  '2025-04-10', '2025-04-11', 'ACC-3006', 'ORD-7006', 'New Order',  'Diabetic Supplies',0, 0, 1,   62.00, 'Quantity Corrected',              'Over-ordered by one month.',        '2025-04-10');

    PRINT 'Seed data inserted into ftAgentError.';
END
ELSE
    PRINT 'ftAgentError already has data. Skipping seed.';
GO

-- ============================================================
--  9. VERIFICATION QUERIES
--     Run these to confirm everything looks correct.
-- ============================================================
PRINT '--- Verification ---';
SELECT 'dimErrorCategory'  AS TableName, COUNT(*) AS RowCount FROM dimErrorCategory
UNION ALL
SELECT 'dimEmployee',                     COUNT(*)            FROM dimEmployee
UNION ALL
SELECT 'ftAgentError',                    COUNT(*)            FROM ftAgentError;
GO

-- Full joined preview
SELECT TOP 10
    ae.Id,
    a.FirstName + ' ' + a.LastName      AS Agent,
    s.FirstName + ' ' + s.LastName      AS Supervisor,
    ec.ErrorCategory,
    ec.ErrorSeverity,
    ae.OrderType,
    ae.TotalAmount,
    ae.IsRepCoached,
    ae.CreatedAt
FROM ftAgentError ae
JOIN dimEmployee      a  ON ae.fkAgent            = a.Id
JOIN dimEmployee      s  ON ae.fkSupervisor        = s.Id
JOIN dimErrorCategory ec ON ae.fkdimErrorCategory  = ec.Id
ORDER BY ae.CreatedAt DESC;
GO

PRINT '=== DBAgentError setup complete! ===';
GO
