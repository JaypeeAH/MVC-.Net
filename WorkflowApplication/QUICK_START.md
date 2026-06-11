# ? QUICK START - 5 MINUTE GUIDE

## ?? Goal
Get your Workflow Application running in 5 minutes (after Azure AD setup)

---

## ? Step 1: Azure AD App Registration (One-Time Setup)

### Go to Azure Portal
?? https://portal.azure.com

### Create App
1. **Azure Active Directory** ? **App registrations** ? **New registration**
2. Name: `Workflow Application`
3. Click **Register**

### Get Credentials
?? Copy these 3 values from **Overview** page:
- **Tenant ID**: `_______________________`
- **Client ID**: `_______________________`

### Create Secret
1. Go to **Certificates & secrets**
2. **New client secret** ? Add description ? **Add**
3. ?? Copy the **Value** (you can't see it again!):
   - **Client Secret**: `_______________________`

### Grant Permissions
1. Go to **API permissions** ? **Add a permission**
2. **Microsoft Graph** ? **Application permissions**
3. Add: `Mail.Read`, `Mail.ReadWrite`, `Mail.Send`
4. ?? **IMPORTANT**: Click **Grant admin consent** ? **Yes**
5. Verify green checkmarks ?

---

## ? Step 2: Database Setup (2 minutes)

### Open SSMS
- Server: `localhost\SQLEXPRESS`
- Auth: **SQL Server Authentication**
- Login: `sa`
- Password: `0R@nge22`

### Run Script
1. File ? Open ? `Database/CreateDatabase.sql`
2. Click **Execute** (F5)
3. ? Success message appears

---

## ? Step 3: Configure Application (1 minute)

### Edit appsettings.json
Replace these 3 lines with your Azure AD values:

```json
"TenantId": "PASTE_YOUR_TENANT_ID_HERE",
"ClientId": "PASTE_YOUR_CLIENT_ID_HERE",
"ClientSecret": "PASTE_YOUR_CLIENT_SECRET_HERE"
```

Save the file.

---

## ? Step 4: Run Application (30 seconds)

### In Visual Studio
Press **F5** (or click Start button)

### Login
- Username: `admin`
- Password: (leave blank - just click Sign In)

### Dashboard Loads
? You should see the main dashboard!

---

## ? Step 5: Test Email Sync (1 minute)

### Click "?? Sync Now" Button
Top-right corner of the window

### Check Results
- Dashboard should update with case counts
- Recent cases appear in the grid

### Verify in Database (Optional)
```sql
USE WorkflowApplicationDB;
SELECT * FROM Cases ORDER BY ReceivedDate DESC;
SELECT * FROM MailboxSyncLog ORDER BY SyncStartTime DESC;
```

---

## ?? Success!

Your application is now running and syncing emails!

---

## ?? Quick Troubleshooting

### Login Failed
- Username must be exactly: `admin` (lowercase)
- Password is blank (don't type anything)

### Graph Service Error
- Check appsettings.json has all 3 Azure AD values filled
- Verify admin consent was granted (step 1)

### Database Error
- Verify SQL Server is running: `services.msc` ? SQL Server (SQLEXPRESS)
- Run CreateDatabase.sql script again

### No Emails Syncing
- Check group mailbox has unread emails
- Review logs: `%AppData%\WorkflowApp\Logs\`

---

## ?? Need More Help?

| Question | Check File |
|----------|-----------|
| Detailed setup steps | `SETUP_GUIDE.md` |
| Azure AD help | `CONFIGURATION_TEMPLATE.md` |
| SQL queries | `Database/UsefulQueries.sql` |
| Full documentation | `README.md` |

---

## ?? File Locations

### Configuration
```
WorkflowApplication\appsettings.json
```

### Database Script
```
WorkflowApplication\Database\CreateDatabase.sql
```

### Logs (after running)
```
%AppData%\WorkflowApp\Logs\app-YYYY-MM-DD.log
```

### Attachments (after sync)
```
C:\WorkflowApp\Attachments\
```

---

## ?? Default Settings

| Setting | Value | Change In |
|---------|-------|-----------|
| Sync Interval | 5 minutes | appsettings.json |
| Max Emails/Sync | 50 | appsettings.json |
| Max File Size | 25 MB | appsettings.json |
| Default User | admin | Database |
| Default Password | (blank) | N/A |

---

## ?? First Day Checklist

After getting it running:

- [ ] Test login with admin
- [ ] Click Sync Now
- [ ] Verify cases appear
- [ ] Add a test user (SQL)
- [ ] Create an assignment rule (SQL)
- [ ] Send test email to group mailbox
- [ ] Sync again and verify auto-assignment

---

## ?? SQL Quick Commands

### Add User
```sql
INSERT INTO Users (Username, Email, FirstName, LastName, Role, IsActive)
VALUES ('test.user', 'test@company.com', 'Test', 'User', 'Agent', 1);
```

### View Cases
```sql
SELECT TOP 10 CaseNumber, Subject, Status FROM Cases 
ORDER BY ReceivedDate DESC;
```

### View Sync History
```sql
SELECT TOP 5 * FROM MailboxSyncLog 
ORDER BY SyncStartTime DESC;
```

---

**Ready to go! Press F5 and get started! ??**

---

**Estimated Time**:
- Azure AD Setup: 15 minutes (one-time)
- Database: 2 minutes
- Configuration: 1 minute
- First Run: 30 seconds
- **Total: ~20 minutes**
