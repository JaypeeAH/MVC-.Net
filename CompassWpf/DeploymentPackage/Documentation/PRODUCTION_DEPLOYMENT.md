# Compass WPF - Production Deployment Guide

## Server Information
- **Server**: WPEC5009SDSQL01
- **Database**: DBCompassWpf
- **User**: SA-CHIPCSSRp.WPSQL01

## Prerequisites
- SQL Server Management Studio (SSMS) or sqlcmd utility
- Network access to WPEC5009SDSQL01
- Appropriate permissions with the SA account

## Step-by-Step Deployment

### Step 1: Test Connection
Run the connection test script to verify you can connect to the server:

```powershell
.\TestProductionConnection.ps1
```

**Expected Output**:
- ? Connection successful
- SQL Server version information
- Current database status

### Step 2: Create Database and Tables
Run the database setup script:

```powershell
.\SetupProductionDatabase.ps1
```

This script will:
- Create the `DBCompassWpf` database
- Create all required tables:
  - `LSW_Supervisor` (User accounts)
  - `LSW_TaskTemplates` (Task definitions)
  - `LSW_Checklist` (Assigned tasks)
  - `LSW_Volume` (Performance metrics)
- Create indexes for performance
- Create stored procedures

**Expected Output**:
- ? Database created
- ? Tables created with column counts
- ? Stored procedures created

### Step 3: Populate Initial Data
**IMPORTANT**: Before running this step, edit `PopulateProductionData.sql`:

1. Open `PopulateProductionData.sql`
2. Find line ~15: `DECLARE @YourEmail NVARCHAR(255) = 'jaypee.hernandez@cardinalhealth.com';`
3. Replace with **YOUR** Cardinal Health email
4. Update `@YourName` with your full name
5. Save the file

Then run:

```powershell
.\PopulateProductionData.ps1
```

This script will:
- Add your user account
- Add sample task templates (6 Daily + 8 Loadable)
- Optionally add sample team members
- Load today's daily tasks

**Expected Output**:
- ? Supervisors added
- ? Task templates added
- ? Today's tasks created

### Step 4: Verify Application Configuration
The `appsettings.json` has already been updated with the new connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=WPEC5009SDSQL01;Initial Catalog=DBCompassWpf;Persist Security Info=True;User ID=SA-CHIPCSSRp.WPSQL01;Password=KYM@fDm6BxAUWnWC;Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=True;Application Name=CompassWpf;Command Timeout=0"
  }
}
```

### Step 5: Test the Application
1. Build the application:
   ```
   dotnet build
   ```

2. Run the application:
   ```
   dotnet run
   ```

3. The application should:
   - ? Automatically detect your Windows user
   - ? Look up your email in the database
   - ? Show the main window with your tasks

## Adding More Users

### Option 1: Using SQL Script
Create a new user account:

```sql
USE DBCompassWpf;

INSERT INTO LSW_Supervisor (Title, LSW_SupervisorName, LSW_Role, LSW_Department, LSW_IsActive)
VALUES ('user.name@cardinalhealth.com', 'User Name', 'Supervisor', 'Department', 'Yes');
```

### Option 2: Using the Application
If you're logged in as a manager:
1. Click **Management** button
2. Go to **Supervisors** tab
3. Click **Add Supervisor**
4. Fill in the details
5. Click **Save**

## Adding More Tasks

### Daily Tasks (Auto-loaded each day)
```sql
USE DBCompassWpf;

INSERT INTO LSW_TaskTemplates (TaskName, LSW_Description, LSW_TaskType, LSW_Category, LSW_Priority, LSW_IsActive)
VALUES ('Task Name', 'Task Description', 'Daily', 'Category', 'High', 'Yes');
```

### Loadable Tasks (Manually added by supervisors)
```sql
INSERT INTO LSW_TaskTemplates (TaskName, LSW_Description, LSW_TaskType, LSW_Category, LSW_Priority, LSW_IsActive)
VALUES ('Task Name', 'Task Description', 'Loadable', 'Category', 'Medium', 'Yes');
```

## Troubleshooting

### Connection Issues
If you cannot connect:

1. **Check server accessibility**:
   ```powershell
   Test-NetConnection -ComputerName WPEC5009SDSQL01 -Port 1433
   ```

2. **Verify credentials**:
   - Username: SA-CHIPCSSRp.WPSQL01
   - Password: (ensure it's correct in scripts)

3. **Check SQL Server service**:
   - Ensure SQL Server is running on WPEC5009SDSQL01

### User Not Found
If the application says "User not found":

1. Check your email in the database:
   ```sql
   SELECT * FROM LSW_Supervisor WHERE Title LIKE '%your.email%';
   ```

2. Add your account:
   ```sql
   INSERT INTO LSW_Supervisor (Title, LSW_SupervisorName, LSW_IsActive)
   VALUES ('your.email@cardinalhealth.com', 'Your Name', 'Yes');
   ```

### No Tasks Showing
If no tasks appear:

1. Check if tasks exist for today:
   ```sql
   SELECT * FROM LSW_Checklist 
   WHERE CAST(LSW_Date AS DATE) = CAST(GETDATE() AS DATE);
   ```

2. Load today's tasks:
   - Click **Load Daily Tasks** button in the app
   - Or run: `EXEC sp_LoadDailyTasks;`

## Useful SQL Queries

### View all users
```sql
SELECT LSW_SupervisorID, Title AS Email, LSW_SupervisorName, LSW_IsActive
FROM LSW_Supervisor
ORDER BY LSW_SupervisorName;
```

### View today's tasks
```sql
SELECT s.LSW_SupervisorName, c.TaskName, c.LSW_IsCompleted
FROM LSW_Checklist c
JOIN LSW_Supervisor s ON c.LSW_SupervisorID = s.LSW_SupervisorID
WHERE CAST(c.LSW_Date AS DATE) = CAST(GETDATE() AS DATE)
ORDER BY s.LSW_SupervisorName;
```

### View task templates
```sql
SELECT TaskName, LSW_TaskType, LSW_Category, LSW_IsActive
FROM LSW_TaskTemplates
ORDER BY LSW_TaskType, TaskName;
```

## Maintenance

### Daily Task Loading
Tasks are loaded using the **Load Daily Tasks** button or the stored procedure:

```sql
EXEC sp_LoadDailyTasks; -- Loads for all active supervisors
```

### Performance Monitoring
Check dashboard metrics:
```sql
SELECT 
    COUNT(*) AS TotalTasks,
    SUM(CASE WHEN LSW_IsCompleted = 'Yes' THEN 1 ELSE 0 END) AS Completed,
    SUM(CASE WHEN LSW_IsCompleted = 'Pending' THEN 1 ELSE 0 END) AS Pending,
    SUM(CASE WHEN LSW_IsCompleted = 'No' THEN 1 ELSE 0 END) AS Incomplete
FROM LSW_Checklist
WHERE CAST(LSW_Date AS DATE) = CAST(GETDATE() AS DATE);
```

### Cleanup Old Data
To archive or delete old completed tasks:

```sql
-- View old tasks (older than 90 days)
SELECT COUNT(*) AS OldTasks
FROM LSW_Checklist
WHERE LSW_CompletedAt < DATEADD(DAY, -90, GETDATE());

-- Delete old tasks (USE WITH CAUTION!)
-- DELETE FROM LSW_Checklist
-- WHERE LSW_CompletedAt < DATEADD(DAY, -90, GETDATE());
```

## Security Notes

- ? Connection string uses TrustServerCertificate for internal network
- ? Encryption is disabled for internal network (standard practice)
- ? User authentication is via Windows/Active Directory
- ?? Keep credentials secure
- ?? Limit database access to authorized users only

## Support

For issues or questions:
1. Check the troubleshooting section above
2. Review application logs in Visual Studio Output window
3. Run `TroubleshootingQueries.sql` for diagnostic information
4. Contact your database administrator

---

**Deployment Checklist**:
- [ ] Connection test successful
- [ ] Database created
- [ ] Tables created
- [ ] Initial data populated
- [ ] Your user account added
- [ ] Application runs successfully
- [ ] Can view today's tasks
- [ ] Can complete/incomplete tasks
- [ ] Dashboard shows metrics
