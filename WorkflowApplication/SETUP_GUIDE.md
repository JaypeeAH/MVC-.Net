# ?? Quick Start Guide - Workflow Application

## Before You Begin - What You Need

### 1. Azure AD Application Registration
To connect to your Office 365 group mailbox, you need to create an Azure AD app:

#### Step-by-Step Azure AD Setup:

1. **Go to Azure Portal**
   - Navigate to: https://portal.azure.com
   - Sign in with your Cardinal Health admin account

2. **Register New Application**
   - Go to: **Azure Active Directory** ? **App registrations**
   - Click **+ New registration**
   - Fill in:
     - **Name**: `Workflow Application - Group Mailbox`
     - **Supported account types**: `Accounts in this organizational directory only`
     - **Redirect URI**: Leave blank (or use `http://localhost`)
   - Click **Register**

3. **Note Your Application Details**
   From the **Overview** page, copy these values:
   - ? **Application (client) ID**: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`
   - ? **Directory (tenant) ID**: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`

4. **Create Client Secret**
   - Click **Certificates & secrets** (left menu)
   - Click **+ New client secret**
   - Description: `Workflow App Secret`
   - Expires: `24 months` (recommended)
   - Click **Add**
   - ?? **IMPORTANT**: Copy the **Value** immediately (you can't see it again!)
   - ? **Client Secret**: `xxxxxxxxxxxxxxxxxxxxxxxxxxxx`

5. **Configure API Permissions**
   - Click **API permissions** (left menu)
   - Click **+ Add a permission**
   - Select **Microsoft Graph** ? **Application permissions**
   - Add these permissions:
     - ? `Mail.Read` - Read mail in all mailboxes
     - ? `Mail.ReadWrite` - Read and write mail in all mailboxes
     - ? `Mail.Send` - Send mail as any user
     - ? `User.Read.All` - Read all users' profiles (optional)
   - Click **Add permissions**
   - ?? **CRITICAL**: Click **Grant admin consent for [Your Organization]**
   - Confirm by clicking **Yes**
   - Verify all permissions show green checkmark ?

### 2. Group Mailbox Email Address
You already have: `GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com`

Make sure this mailbox exists and has emails.

---

## ??? Installation Steps

### Step 1: Verify Prerequisites

? **Visual Studio 2022** (with .NET 8.0 SDK)  
? **SQL Server Express** (or higher) - Already installed at `localhost\SQLEXPRESS`  
? **SSMS** (SQL Server Management Studio)  

### Step 2: Create the Database

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to: `localhost\SQLEXPRESS`
   - Authentication: **SQL Server Authentication**
   - Login: `sa`
   - Password: `0R@nge22`

3. Open the script file:
   - File ? Open ? `Database/CreateDatabase.sql`

4. Execute the script:
   - Click **Execute** (or press F5)
   - ? You should see: "Database schema created successfully!"

5. Verify database was created:
   - Refresh **Databases** node in Object Explorer
   - You should see **WorkflowApplicationDB**

### Step 3: Configure the Application

1. Open `appsettings.json` in the project root

2. **Update Azure AD Settings**:
   Replace these values with your Azure AD app details:
   ```json
   "AzureAd": {
     "TenantId": "YOUR_TENANT_ID_HERE",
     "ClientId": "YOUR_CLIENT_ID_HERE",
     "ClientSecret": "YOUR_CLIENT_SECRET_HERE"
   }
   ```

3. **Verify Connection String**:
   Should already be correct:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=WorkflowApplicationDB;Persist Security Info=True;User ID=sa;Password=0R@nge22;Pooling=True;MultipleActiveResultSets=True;Encrypt=False;TrustServerCertificate=True"
   }
   ```

4. **Verify Mailbox Settings**:
   Should already be correct:
   ```json
   "MailboxSettings": {
     "GroupMailboxEmail": "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com",
     "SyncIntervalMinutes": 5,
     "MaxEmailsPerSync": 50
   }
   ```

5. **Optional - Change Attachment Storage Path**:
   Default is `C:\WorkflowApp\Attachments`
   
   If you want to change it:
   ```json
   "FileStorage": {
     "AttachmentsPath": "D:\\YourCustomPath\\Attachments",
     "MaxFileSizeMB": 25
   }
   ```

### Step 4: Build and Run

1. **Restore NuGet Packages**:
   - Right-click Solution ? **Restore NuGet Packages**
   - Wait for all packages to download

2. **Build Solution**:
   - Press **Ctrl + Shift + B**
   - Or: Build ? Build Solution
   - ? Verify: "Build succeeded" in Output window

3. **Run Application**:
   - Press **F5** (or click Start)
   - Application should launch

### Step 5: First Login

1. **Login Screen**:
   - Username: `admin`
   - Password: (leave blank)
   - Click **Sign In**

2. **First Time Setup**:
   The application will:
   - ? Create database if not exists
   - ? Create default admin user
   - ? Initialize Graph Service with your settings

---

## ?? Testing the Setup

### Test 1: Verify Database Connection
? If you can login, database is working!

### Test 2: Test Email Sync
1. Click **?? Sync Now** button (top right)
2. Wait a few seconds
3. Check dashboard for new cases
4. If sync fails, check error message

### Test 3: Check Sync Logs
Run this query in SSMS:
```sql
USE WorkflowApplicationDB;
SELECT TOP 5 * FROM MailboxSyncLog ORDER BY SyncStartTime DESC;
```

Expected result: You should see sync attempts with status "Completed" or "Failed"

---

## ?? Troubleshooting Common Issues

### Issue 1: "Cannot open database"
**Solution**:
1. Open SSMS and connect to `localhost\SQLEXPRESS`
2. Run the CreateDatabase.sql script again
3. Verify database exists: `SELECT name FROM sys.databases WHERE name = 'WorkflowApplicationDB'`

### Issue 2: "Failed to initialize Graph Service"
**Causes & Solutions**:

? **Missing Azure AD Settings**:
- Open `appsettings.json`
- Verify TenantId, ClientId, ClientSecret are filled in
- Make sure no extra spaces or quotes

? **Invalid Client Secret**:
- Client secret expired or incorrect
- Go back to Azure Portal ? App registrations ? Your app ? Certificates & secrets
- Create a new secret
- Update appsettings.json

? **Missing API Permissions**:
- Go to Azure Portal ? App registrations ? Your app ? API permissions
- Verify Mail.Read, Mail.ReadWrite, Mail.Send permissions exist
- **Check if admin consent was granted** (green checkmark)
- If not, click "Grant admin consent"

### Issue 3: "No emails syncing"
**Solutions**:

1. **Verify mailbox has unread emails**:
   - Log into Outlook with the group mailbox
   - Check if there are unread emails

2. **Check sync settings**:
   ```sql
   SELECT * FROM ApplicationSettings WHERE SettingKey LIKE '%Mailbox%'
   ```
   Verify GroupMailboxEmail is correct

3. **Manual sync test**:
   - Click "Sync Now" button
   - Check sync log:
   ```sql
   SELECT TOP 1 * FROM MailboxSyncLog ORDER BY SyncStartTime DESC
   ```
   - If Status = "Failed", check ErrorMessage column

4. **Enable detailed logging**:
   - Logs are saved to: `C:\Users\YourUsername\AppData\Roaming\WorkflowApp\Logs\`
   - Open the latest log file and search for errors

### Issue 4: Login screen doesn't appear
**Solution**:
- Check App.xaml.cs line ~50
- Verify LoginWindow is being created
- Check Output window for exceptions

---

## ?? Important File Locations

### Application Files
- **Project**: `C:\Users\jaypee.hernandez\OneDrive - Cardinal Health\Documents\Desktop\VSCODE-ASP.Net\WorkflowApplication\`
- **appsettings.json**: `[Project Root]\appsettings.json`
- **Database Script**: `[Project Root]\Database\CreateDatabase.sql`

### Runtime Directories
- **Logs**: `%AppData%\WorkflowApp\Logs\`
- **Attachments**: `C:\WorkflowApp\Attachments\` (or custom path)

---

## ?? Next Steps After Installation

### 1. Initialize Graph Service
The app will automatically initialize on first sync. To verify:
- Click "Sync Now"
- Check for cases in Dashboard

### 2. Create Additional Users (Optional)
Currently only admin user exists. To add more users:

**Option A - Via Database** (Quick):
```sql
USE WorkflowApplicationDB;

INSERT INTO Users (Username, Email, FirstName, LastName, Role, IsActive)
VALUES 
    ('john.doe', 'john.doe@cardinalhealth.com', 'John', 'Doe', 'Agent', 1),
    ('jane.smith', 'jane.smith@cardinalhealth.com', 'Jane', 'Smith', 'Manager', 1);
```

**Option B - Via UI** (Future enhancement):
- User Management screen (not yet implemented)

### 3. Create Assignment Rules
Set up auto-assignment rules:

```sql
-- Example: Auto-assign urgent emails
INSERT INTO AssignmentRules (RuleName, Description, Priority, IsActive, AssignToUserID, CreatedByUserID)
VALUES ('Urgent Emails', 'Auto-assign emails with urgent in subject', 1, 1, 2, 1);

-- Get the RuleID from the insert (let's say it's 1)

INSERT INTO RuleConditions (RuleID, FieldType, OperatorType, ConditionValue, MatchCase)
VALUES (1, 'Subject', 'Contains', 'urgent', 0);
```

### 4. Test End-to-End Workflow
1. Send test email to group mailbox
2. Click "Sync Now" in app
3. Verify email appears as case
4. Check if auto-assignment worked
5. Open case and review details

---

## ?? Getting Help

### Check Logs First
```
%AppData%\WorkflowApp\Logs\app-[date].log
```

### SQL Debugging Queries
```sql
-- Check recent cases
SELECT TOP 10 * FROM Cases ORDER BY CreatedDate DESC;

-- Check sync history
SELECT TOP 10 * FROM MailboxSyncLog ORDER BY SyncStartTime DESC;

-- Check assignment rules
SELECT * FROM AssignmentRules WHERE IsActive = 1;

-- Check all users
SELECT * FROM Users;
```

### Still Need Help?
Contact your development team or system administrator.

---

## ? Setup Checklist

Before running the application, verify:

- [ ] SQL Server is running
- [ ] Database `WorkflowApplicationDB` exists
- [ ] Azure AD app is registered
- [ ] API permissions granted with admin consent
- [ ] TenantId, ClientId, ClientSecret in appsettings.json
- [ ] Group mailbox email is correct
- [ ] NuGet packages restored
- [ ] Solution builds without errors
- [ ] Can login with admin/[blank password]
- [ ] Sync Now button works

---

**You're all set! ??**

If all checklist items are complete, your application is ready to use.
