# ?? IMPLEMENT INTERACTIVE LOGIN - Step by Step

## What You're Changing
Switching from Azure AD App Registration to **Interactive User Login** (no Azure AD required!)

---

## ? Step 1: Update appsettings.json

Replace your entire `appsettings.json` with this:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=WorkflowApplicationDB;Persist Security Info=True;User ID=sa;Password=0R@nge22;Pooling=True;MultipleActiveResultSets=True;Encrypt=False;TrustServerCertificate=True;Application Name=WorkflowApplication"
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

**Note**: Azure AD section completely removed!

---

## ? Step 2: Restore NuGet Packages

In Visual Studio:
1. Right-click **Solution** ? **Restore NuGet Packages**
2. Wait for completion (new MSAL package will be downloaded)

Or in terminal:
```bash
dotnet restore
```

---

## ? Step 3: Update App.xaml.cs

Find the `ConfigureServices` method and make these changes:

### Change #1: Update Services Registration
Find this line:
```csharp
services.AddSingleton<GraphService>();
```

Replace with:
```csharp
services.AddSingleton<GraphServiceInteractive>();
```

### Change #2: Update EmailSyncService
Find this block:
```csharp
services.AddSingleton<EmailSyncService>(provider =>
{
    var graphService = provider.GetRequiredService<GraphService>();
    // ... rest of code
```

Replace `GraphService` with `GraphServiceInteractive`:
```csharp
services.AddSingleton<EmailSyncServiceInteractive>(provider =>
{
    var graphService = provider.GetRequiredService<GraphServiceInteractive>();
    var caseService = provider.GetRequiredService<CaseService>();
    var rulesService = provider.GetRequiredService<AssignmentRulesService>();
    var context = provider.GetRequiredService<WorkflowDbContext>();
    var logger = provider.GetRequiredService<Serilog.ILogger>();
    var attachmentsPath = Configuration["FileStorage:AttachmentsPath"] 
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
            "WorkflowApp", "Attachments");

    return new EmailSyncServiceInteractive(graphService, caseService, rulesService, context, logger, attachmentsPath);
});
```

---

## ? Step 4: Update MainViewModel.cs

Find the constructor:
```csharp
public MainViewModel(UserService userService, CaseService caseService, EmailSyncService syncService)
```

Change to:
```csharp
public MainViewModel(UserService userService, CaseService caseService, EmailSyncServiceInteractive syncService)
```

And update the private field:
```csharp
private readonly EmailSyncServiceInteractive _syncService;
```

---

## ? Step 5: Build the Project

```bash
dotnet build
```

Or in Visual Studio: **Ctrl+Shift+B**

? Should build successfully!

---

## ? Step 6: Test It!

### Run Application
Press **F5**

### Login
- Username: `admin`
- Password: (leave blank)
- Click **Sign In**

### Trigger First Sync
1. Click **"?? Sync Now"** button (top-right)
2. **A browser window will open** ??
3. **Login with your Microsoft 365 credentials**
   - Use your Cardinal Health email
   - Complete MFA if prompted
4. **Grant permissions** when asked
5. Browser will show success message
6. **Return to application**
7. ? Emails will sync!

---

## ?? Complete Code Changes Summary

### Files Created:
- ? `Services/GraphServiceInteractive.cs` (new auth service)
- ? `Services/EmailSyncServiceInteractive.cs` (updated sync service)
- ? `NO_AZURE_AD_SETUP.md` (documentation)

### Files Modified:
- ? `WorkflowApplication.csproj` (NuGet packages)
- ?? `App.xaml.cs` (service registration) - **YOU NEED TO DO**
- ?? `ViewModels/MainViewModel.cs` (constructor) - **YOU NEED TO DO**
- ? `appsettings.json` (remove Azure AD)

---

## ?? Detailed Code Changes

### App.xaml.cs - Full ConfigureServices Method

Replace your entire `ConfigureServices` method with this:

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

    // Services - Interactive Authentication (No Azure AD Required!)
    services.AddSingleton<GraphServiceInteractive>();
    services.AddScoped<UserService>();
    services.AddScoped<CaseService>();
    services.AddScoped<AssignmentRulesService>();
    services.AddScoped<SettingsService>();
    
    // Email Sync Service with Interactive Auth
    services.AddSingleton<EmailSyncServiceInteractive>(provider =>
    {
        var graphService = provider.GetRequiredService<GraphServiceInteractive>();
        var caseService = provider.GetRequiredService<CaseService>();
        var rulesService = provider.GetRequiredService<AssignmentRulesService>();
        var context = provider.GetRequiredService<WorkflowDbContext>();
        var logger = provider.GetRequiredService<Serilog.ILogger>();
        var attachmentsPath = Configuration["FileStorage:AttachmentsPath"] 
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                "WorkflowApp", "Attachments");

        return new EmailSyncServiceInteractive(graphService, caseService, rulesService, context, logger, attachmentsPath);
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

## ?? Testing Checklist

- [ ] Build succeeds without errors
- [ ] Application launches
- [ ] Can login with admin/(blank)
- [ ] Dashboard loads
- [ ] Click "Sync Now"
- [ ] Browser opens for Microsoft login
- [ ] Login with your Microsoft 365 account
- [ ] Grant permissions
- [ ] Return to app
- [ ] Cases appear in dashboard
- [ ] Check database: `SELECT * FROM Cases`

---

## ?? Troubleshooting

### Build Errors
**Issue**: "Type 'GraphServiceInteractive' could not be found"

**Solution**: 
```bash
dotnet restore
dotnet clean
dotnet build
```

### Browser Doesn't Open
**Solution**: Check firewall isn't blocking localhost connections

### "You don't have permission"
**Solution**: Ask your Exchange admin to grant you **Full Access** to the mailbox:
```powershell
Add-MailboxPermission -Identity "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com" `
    -User "your-email@cardinalhealth.com" -AccessRights FullAccess
```

### "Login required" on every sync
**Solution**: Token cache issue. Check logs in `%AppData%\WorkflowApp\Logs\`

---

## ? Done!

After these changes:
- ? No Azure AD app registration needed
- ? Users login with their Microsoft 365 credentials
- ? Secure authentication with MFA support
- ? Works with shared/group mailboxes
- ? Token cached for future use

---

**Ready to implement? Follow steps 1-6 above! ??**
