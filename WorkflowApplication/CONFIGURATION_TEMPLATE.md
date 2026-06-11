# Configuration Template - Fill in Your Values

## ?? Azure AD Credentials

After creating your Azure AD App Registration, fill in these values:

```
Tenant ID: ________________________________________
(Found in: Azure Portal ? Azure AD ? App registrations ? Your App ? Overview)

Client ID: ________________________________________
(Found in: Azure Portal ? Azure AD ? App registrations ? Your App ? Overview)

Client Secret: ________________________________________
(Found in: Azure Portal ? Azure AD ? App registrations ? Your App ? Certificates & secrets)
?? Copy this immediately after creation - you can't view it again!
```

## ?? Group Mailbox Configuration

```
Group Mailbox Email: GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com
(Already provided - verify this mailbox exists)
```

## ??? Database Configuration

```
SQL Server Instance: localhost\SQLEXPRESS
Database Name: WorkflowApplicationDB
SQL Username: sa
SQL Password: 0R@nge22
(Already configured - no changes needed unless you use different credentials)
```

## ?? File Storage

```
Attachments Path: C:\WorkflowApp\Attachments
(Default location - can be changed if needed)

Max File Size: 25 MB
(Recommended limit for email attachments)
```

## ?? Application Settings

```
Sync Interval: 5 minutes
(How often to check for new emails - recommended: 3-10 minutes)

Max Emails Per Sync: 50
(Maximum emails to fetch in one sync - recommended: 25-100)
```

---

## ?? Completed Configuration

Once you fill in the values above, update your `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=WorkflowApplicationDB;Persist Security Info=True;User ID=sa;Password=0R@nge22;Pooling=True;MultipleActiveResultSets=True;Encrypt=False;TrustServerCertificate=True"
  },
  "AzureAd": {
    "TenantId": "[PASTE YOUR TENANT ID HERE]",
    "ClientId": "[PASTE YOUR CLIENT ID HERE]",
    "ClientSecret": "[PASTE YOUR CLIENT SECRET HERE]"
  },
  "MailboxSettings": {
    "GroupMailboxEmail": "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com",
    "SyncIntervalMinutes": 5,
    "MaxEmailsPerSync": 50
  },
  "FileStorage": {
    "AttachmentsPath": "C:\\WorkflowApp\\Attachments",
    "MaxFileSizeMB": 25
  },
  "Logging": {
    "LogPath": "C:\\WorkflowApp\\Logs\\app-.log",
    "RollingInterval": "Day",
    "RetainedFileCountLimit": 30
  }
}
```

---

## ? Verification Steps

After configuration, verify:

1. **Azure AD App**:
   - [ ] App registration exists
   - [ ] Client secret is valid and not expired
   - [ ] API permissions granted: Mail.Read, Mail.ReadWrite, Mail.Send
   - [ ] Admin consent granted (green checkmarks)

2. **Database**:
   - [ ] Can connect to SQL Server in SSMS
   - [ ] WorkflowApplicationDB exists
   - [ ] Tables created successfully

3. **Application**:
   - [ ] appsettings.json updated with correct values
   - [ ] No syntax errors in JSON
   - [ ] All paths use double backslashes (\\)

4. **Group Mailbox**:
   - [ ] Mailbox exists and is accessible
   - [ ] Has unread emails for testing
   - [ ] Azure AD app has permission to access it

---

## ?? Testing Configuration

### Test 1: Database Connection
Open SSMS and run:
```sql
USE WorkflowApplicationDB;
SELECT * FROM Users;
-- Should return at least 1 row (admin user)
```

### Test 2: Azure AD Configuration
Use Microsoft Graph Explorer to test:
1. Go to: https://developer.microsoft.com/en-us/graph/graph-explorer
2. Sign in with your admin account
3. Try this query:
   ```
   GET https://graph.microsoft.com/v1.0/users/GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com/messages
   ```
4. If successful, your credentials are correct

### Test 3: Application Launch
1. Open solution in Visual Studio
2. Press F5 to run
3. Login screen should appear
4. Login with: admin / (blank password)
5. Dashboard should load

---

## ?? Configuration Changes - Dynamic Settings

Some settings can be changed without restarting the application:

### Via Database (Recommended for production):
```sql
-- Change group mailbox email
UPDATE ApplicationSettings 
SET SettingValue = 'new-mailbox@cardinalhealth.com' 
WHERE SettingKey = 'GroupMailboxEmail';

-- Change sync interval (in minutes)
UPDATE ApplicationSettings 
SET SettingValue = '10' 
WHERE SettingKey = 'SyncIntervalMinutes';

-- View all current settings
SELECT * FROM ApplicationSettings;
```

### Via Settings UI (Future enhancement):
Admin users will be able to change settings via the Settings screen (to be implemented).

---

## ?? Configuration Troubleshooting

### Issue: "Invalid Client Secret"
- Client secrets expire (typically 6-24 months)
- Create new secret in Azure Portal
- Update appsettings.json
- Restart application

### Issue: "Insufficient privileges"
- Admin consent not granted
- Go to Azure Portal ? Your App ? API permissions
- Click "Grant admin consent for [Org]"

### Issue: "Mailbox not found"
- Verify mailbox email is correct
- Check mailbox exists in Exchange Admin Center
- Ensure mailbox is not disabled

### Issue: "Database connection failed"
- Verify SQL Server is running
- Test connection in SSMS first
- Check sa password is correct
- Ensure SQL Server authentication is enabled

---

**Save this file after filling in your credentials!**

Keep it secure - it contains sensitive information.
