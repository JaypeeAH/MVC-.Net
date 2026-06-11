# ?? NO AZURE AD REQUIRED - Alternative Setup Guide

## ?? Three Authentication Options

You have **3 options** to connect to the group mailbox **without Azure AD registration**:

---

## ? **Option 1: Interactive Login (RECOMMENDED)** 

### What is it?
- Users login with their Microsoft 365 credentials **directly in the app**
- A browser window opens for authentication
- No Azure AD app registration needed!
- Uses Microsoft's public Graph API client

### Setup Steps

#### 1. Update appsettings.json
Remove Azure AD section completely:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your connection string"
  },
  "MailboxSettings": {
    "GroupMailboxEmail": "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com",
    "AuthenticationMethod": "Interactive",
    "SyncIntervalMinutes": 5,
    "MaxEmailsPerSync": 50
  },
  "FileStorage": {
    "AttachmentsPath": "C:\\WorkflowApp\\Attachments",
    "MaxFileSizeMB": 25
  }
}
```

#### 2. Update App.xaml.cs
Replace `GraphService` with `GraphServiceInteractive`:

```csharp
// In ConfigureServices method, replace:
services.AddSingleton<GraphService>();

// With:
services.AddSingleton<GraphServiceInteractive>();
```

#### 3. First Run
- Press F5
- Login with admin/(blank)
- When you click "Sync Now", a browser window will open
- **Login with your Microsoft 365 credentials** (the account with access to the group mailbox)
- Grant permissions when prompted
- The app will remember your login (token cached locally)

### ? Pros
- No Azure AD registration required
- Modern authentication
- Secure token storage
- Works with MFA (Multi-Factor Authentication)

### ?? Cons
- User must have permission to access the group mailbox
- Initial browser popup for login
- Requires internet connection

---

## ? **Option 2: Exchange Web Services (EWS)**

### What is it?
- Traditional Exchange/Outlook connection method
- Uses **username and password**
- Works with any Exchange/Microsoft 365 mailbox
- No browser popup needed

### Setup Steps

#### 1. Add EWS Package
Already added! Package: `Microsoft.Exchange.WebServices`

#### 2. Update appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your connection string"
  },
  "MailboxSettings": {
    "GroupMailboxEmail": "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com",
    "AuthenticationMethod": "EWS",
    "EWSUsername": "your-email@cardinalhealth.com",
    "EWSPassword": "your-password",
    "SyncIntervalMinutes": 5,
    "MaxEmailsPerSync": 50
  },
  "FileStorage": {
    "AttachmentsPath": "C:\\WorkflowApp\\Attachments",
    "MaxFileSizeMB": 25
  }
}
```

#### 3. Update App.xaml.cs
Use `EmailServiceEWS` instead:

```csharp
// In ConfigureServices method, add:
services.AddSingleton<EmailServiceEWS>();
```

#### 4. Initialize EWS Service
In your startup code:

```csharp
var ewsService = serviceProvider.GetRequiredService<EmailServiceEWS>();
var username = Configuration["MailboxSettings:EWSUsername"];
var password = Configuration["MailboxSettings:EWSPassword"];
var mailbox = Configuration["MailboxSettings:GroupMailboxEmail"];

ewsService.Initialize(mailbox, username, password);
```

### ? Pros
- No Azure AD needed
- Simple username/password
- No browser popup
- Works offline (if Exchange server accessible)

### ?? Cons
- Passwords stored in config (less secure)
- May not work if organization disabled basic auth
- EWS is being phased out by Microsoft (still supported but legacy)

---

## ? **Option 3: Shared Mailbox with User Credentials**

### What is it?
- Use your **personal Microsoft 365 account** to access the shared/group mailbox
- Works if you have "Full Access" permission to the group mailbox
- Uses **Option 1** (Interactive) but accesses mailbox on behalf of user

### Setup Steps

#### 1. Check Your Permissions
Ask your Exchange admin to verify you have access:
```powershell
# Exchange Admin runs:
Get-MailboxPermission -Identity "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com"
```

You need either:
- **Full Access** permission, OR
- Be a member of the group

#### 2. Use Option 1 Setup (Interactive)
Follow **Option 1** steps above

#### 3. Login with YOUR credentials
- When browser opens, login with **your own Microsoft 365 account**
- The app will access the group mailbox on your behalf

### ? Pros
- No Azure AD registration
- Uses your existing access
- Secure authentication
- Works with MFA

### ?? Cons
- You must have permission to the mailbox
- Tied to your user account

---

## ?? **Quick Comparison**

| Feature | Option 1: Interactive | Option 2: EWS | Option 3: User Access |
|---------|----------------------|---------------|----------------------|
| Azure AD Required | ? No | ? No | ? No |
| Browser Popup | ? Yes (first time) | ? No | ? Yes (first time) |
| Security | ?? High | ?? Medium | ?? High |
| MFA Support | ? Yes | ?? Limited | ? Yes |
| Setup Difficulty | ?? Easy | ?? Easy | ?? Easy |
| Future-Proof | ?? Yes | ?? Legacy | ?? Yes |

---

## ?? **Recommended: Option 1 (Interactive Login)**

### Complete Implementation Code

Update your `App.xaml.cs` ConfigureServices method:

```csharp
private void ConfigureServices(IServiceCollection services)
{
    // Configuration
    services.AddSingleton(Configuration);

    // Database Context
    var connectionString = Configuration.GetConnectionString("DefaultConnection");
    services.AddDbContext<WorkflowDbContext>(options =>
        options.UseSqlServer(connectionString));

    // Logger
    services.AddSingleton(Log.Logger);

    // Services - Use Interactive Graph Service
    services.AddSingleton<GraphServiceInteractive>();  // <-- Changed here
    services.AddScoped<UserService>();
    services.AddScoped<CaseService>();
    services.AddScoped<AssignmentRulesService>();
    services.AddScoped<SettingsService>();
    
    // Email Sync Service with Interactive Auth
    services.AddSingleton<EmailSyncService>(provider =>
    {
        var graphService = provider.GetRequiredService<GraphServiceInteractive>();
        var caseService = provider.GetRequiredService<CaseService>();
        var rulesService = provider.GetRequiredService<AssignmentRulesService>();
        var context = provider.GetRequiredService<WorkflowDbContext>();
        var logger = provider.GetRequiredService<Serilog.ILogger>();
        var attachmentsPath = Configuration["FileStorage:AttachmentsPath"] 
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                "WorkflowApp", "Attachments");

        // Initialize Interactive Auth
        var mailbox = Configuration["MailboxSettings:GroupMailboxEmail"];
        _ = graphService.InitializeAsync(mailbox);

        return new EmailSyncService(graphService, caseService, rulesService, context, logger, attachmentsPath);
    });

    // ViewModels
    services.AddTransient<MainViewModel>();
    services.AddTransient<LoginViewModel>();

    // Windows
    services.AddTransient<MainWindow>();
    services.AddTransient<LoginWindow>();
}
```

---

## ?? **Testing Your Setup**

### Test Interactive Login
1. Press F5 to run application
2. Login with: admin / (blank)
3. Click "?? Sync Now"
4. **Browser window opens** ? Login with your Microsoft 365 account
5. Grant permissions ? Return to app
6. Emails sync successfully ?

### Test EWS
1. Update appsettings.json with username/password
2. Press F5
3. Click "Sync Now"
4. No browser popup, direct connection ?

---

## ?? **Security Recommendations**

### For Option 1 (Interactive)
? **Best Security**
- Tokens stored encrypted on local machine
- No passwords in config files
- Automatic token refresh

### For Option 2 (EWS)
?? **Protect Your Config**
```json
// Don't commit passwords to source control!
// Consider using:
"EWSPassword": "env:MAILBOX_PASSWORD"  // Environment variable
```

Or use Windows Credential Manager:
```csharp
var password = CredentialManager.GetPassword("WorkflowApp_Mailbox");
```

---

## ?? **Troubleshooting**

### "AADSTS50076: Multi-factor authentication required"
**Solution**: Use Option 1 (Interactive) - it supports MFA

### "The request failed. The remote server returned an error: (401) Unauthorized"
**Solutions**:
1. **For EWS**: Check username/password are correct
2. **For Interactive**: Re-authenticate (delete token cache)

### "You don't have permission to access this mailbox"
**Solutions**:
1. Ask Exchange admin to grant you **Full Access** permission
2. Or be added as a member of the group mailbox

### Browser window doesn't open (Option 1)
**Solution**: Check firewall/antivirus isn't blocking the redirect URL

---

## ? **Next Steps**

1. **Choose your authentication method** (recommend Option 1)
2. **Update appsettings.json** (remove Azure AD section)
3. **Run the database script** (if not done yet)
4. **Press F5** and test!

---

## ?? **Additional Resources**

### Microsoft Documentation
- [Microsoft Graph without Azure AD](https://docs.microsoft.com/graph/)
- [EWS Managed API](https://docs.microsoft.com/exchange/client-developer/exchange-web-services/get-started-with-ews-managed-api-client-applications)
- [Shared Mailbox Access](https://docs.microsoft.com/microsoft-365/admin/email/about-shared-mailboxes)

### Get Mailbox Permissions
Ask your admin to run:
```powershell
# Check your access
Get-MailboxPermission -Identity "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com" | 
    Where-Object {$_.User -like "*your-name*"}

# Grant access (if needed)
Add-MailboxPermission -Identity "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com" `
    -User "your-email@cardinalhealth.com" -AccessRights FullAccess
```

---

**Ready to go without Azure AD! Pick your method and start building! ??**
