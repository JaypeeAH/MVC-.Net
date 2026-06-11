# ?? FIXES APPLIED - Duplicate Windows & Test Email Generation

## ? Issues Fixed

### Issue #1: Two App Instances Opening ? ? ?
**Problem**: 
- LoginWindow appears first (from `App.xaml` StartupUri)
- Then MainWindow appears (from `App.xaml.cs` OnStartup)
- Result: Two windows open

**Root Cause**:
```xml
<!-- App.xaml had this: -->
<Application StartupUri="LoginWindow.xaml">
```

**Fix Applied**:
```xml
<!-- Removed StartupUri -->
<Application x:Class="WorkflowApplication.App" ...>
```

**Result**: ? Only MainWindow opens (no LoginWindow in testing mode)

---

### Issue #2: Generate Test Cases Button Not Working ? ? ?
**Problem**: 
- Button clicked but nothing happens
- No test cases generated
- No visible errors

**Root Causes**:
1. ViewModel not properly initialized with services
2. DbContext lifetime issues with transient services
3. Dashboard not loading automatically

**Fixes Applied**:

**1. Fixed DbContext Lifetime**:
```csharp
// OLD:
services.AddDbContext<WorkflowDbContext>(options =>
    options.UseSqlServer(connectionString));

// NEW:
services.AddDbContext<WorkflowDbContext>(options =>
    options.UseSqlServer(connectionString), ServiceLifetime.Transient);
```

**2. Proper ViewModel Creation**:
```csharp
// Created dedicated method to instantiate ViewModel with all dependencies
private MainViewModel CreateMainViewModel()
{
    var userService = ServiceProvider.GetRequiredService<UserService>();
    var caseService = ServiceProvider.GetRequiredService<CaseService>();
    var mockEmailService = ServiceProvider.GetRequiredService<MockEmailService>();
    
    return new MainViewModel(userService, caseService, mockEmailService);
}
```

**3. Auto-load Dashboard**:
```csharp
// Load dashboard immediately after window shows
await mainViewModel.LoadDashboardCommand.ExecuteAsync(null);
```

---

## ?? Your Question: "Does it read only unread email from group mailbox?"

### **Answer: NO - It Doesn't Read Real Emails At All!**

The current **Testing Mode** uses `MockEmailService` which:

? **Does NOT** connect to Microsoft Graph  
? **Does NOT** read real emails from mailbox  
? **Does NOT** require authentication  
? **Does NOT** need mailbox permissions

? **DOES** generate fake test emails locally  
? **DOES** create realistic test cases in database  
? **DOES** work completely offline  
? **DOES** bypass all Microsoft authentication

---

## ?? How MockEmailService Works

### What Happens When You Click "Generate Test Emails":

```
1. Button Clicked
   ?
2. MockEmailService.GenerateMockEmailsAsync(5) called
   ?
3. For each of 5 iterations:
   - Pick random subject from test list
   - Pick random sender from test list
   - Pick random body from test list
   - Create Case record in database
   - Create Communication record
   - Evaluate assignment rules
   ?
4. Save all to local database
   ?
5. Reload dashboard
   ?
6. Cases appear in grid
```

### Sample Generated Data:

**Subjects**:
- "Need help with password reset"
- "Account locked - urgent"
- "VPN connection issues"
- etc.

**Senders**:
- john.smith@cardinalhealth.com
- sarah.johnson@cardinalhealth.com
- etc.

**Email IDs**: 
- `mock-[GUID]` (e.g., `mock-a1b2c3d4-e5f6-...`)

---

## ?? To Use Real Email (Future):

If you want to read **real emails** from the group mailbox later:

### Option 1: Enable Graph Service (Requires Auth)
```csharp
// In App.xaml.cs, replace testing mode with:
var graphService = ServiceProvider.GetRequiredService<GraphServiceInteractive>();
await graphService.InitializeAsync(mailboxEmail);

// Change MainViewModel to use EmailSyncServiceInteractive
var syncService = ServiceProvider.GetRequiredService<EmailSyncServiceInteractive>();
var mainViewModel = new MainViewModel(userService, caseService, syncService);
```

### Option 2: Use Real Email Features

**EmailSyncServiceInteractive**:
- ? Reads real emails from mailbox
- ? Filters by: `isRead eq false` (only unread)
- ? Gets last 50 emails by default
- ? Orders by: `receivedDateTime DESC`

**Code in GraphServiceInteractive.cs**:
```csharp
public async Task<List<Message>> GetRecentEmailsAsync(int maxResults = 50)
{
    var messages = await _graphClient.Users[_groupMailboxEmail]
        .Messages
        .GetAsync(requestConfiguration =>
        {
            requestConfiguration.QueryParameters.Top = maxResults;
            requestConfiguration.QueryParameters.Orderby = new[] { "receivedDateTime DESC" };
            requestConfiguration.QueryParameters.Filter = "isRead eq false"; // ONLY UNREAD
        });

    return messages?.Value?.ToList() ?? new List<Message>();
}
```

**So YES**, the real service reads **only unread emails** from the group mailbox!

---

## ?? Testing Instructions

### Stop Current App:
```
1. Click Stop (Shift+F5) in Visual Studio
2. Close any open app windows
```

### Start Fresh:
```
1. Press F5 to start debugging
2. Wait for MainWindow to appear (3-5 seconds)
3. Should see:
   - "TESTING MODE" badge in header
   - Dashboard loaded
   - 0 unassigned cases initially
   - "Ready to generate test emails" status
```

### Generate Test Cases:
```
1. Click "?? Generate Test Emails" button (top right)
2. Loading overlay appears
3. Wait 1-2 seconds
4. Dashboard refreshes automatically
5. Should see:
   - 5 new cases in grid
   - Case count updates to "5"
   - Success message: "? Generated 5 test cases at [time]"
```

### Verify in Database:
```sql
USE WorkflowApplicationDB;

-- Check mock cases
SELECT CaseNumber, Subject, SenderEmail, Status, ReceivedDate
FROM Cases
WHERE OriginEmailID LIKE 'mock-%'
ORDER BY ReceivedDate DESC;

-- Should show 5 cases with:
-- CS-0001, CS-0002, CS-0003, CS-0004, CS-0005
```

---

## ?? Troubleshooting

### If Button Still Doesn't Work:

**1. Check Output Window**:
```
Debug ? Windows ? Output
Look for exceptions or error messages
```

**2. Check Error in Status Bar**:
```
Bottom of window shows errors (if any)
Red text indicates problem
```

**3. Check Logs**:
```
Location: %AppData%\WorkflowApp\Logs\
File: app-[today's date].log
Look for "Failed to generate mock emails"
```

### Common Issues:

**Database Connection Error**:
```
Error: "Cannot open database"
Fix: Verify SQL Server is running
Fix: Check connection string in appsettings.json
```

**Service Resolution Error**:
```
Error: "Cannot resolve service"
Fix: Rebuild solution (Ctrl+Shift+B)
Fix: Restart Visual Studio
```

**Nothing Happens (No Error)**:
```
Possible: Button command not wired
Fix: Check that DataContext is set
Fix: Verify IsBusy is working (should see overlay)
```

---

## ?? Code Changes Summary

### Files Modified:

| File | Change |
|------|--------|
| `App.xaml` | Removed `StartupUri="LoginWindow.xaml"` |
| `App.xaml.cs` | Added `CreateMainViewModel()` method |
| `App.xaml.cs` | Changed DbContext to Transient lifetime |
| `App.xaml.cs` | Added auto-load dashboard after window shows |
| `MainWindow.xaml.cs` | Simplified, removed duplicate initialization |

---

## ? Expected Behavior Now

### When You Press F5:

```
1. App starts (2-3 seconds)
   ?
2. Database initializes
   ?
3. Admin user created/logged in
   ?
4. MainWindow appears (ONE window only!)
   ?
5. Dashboard loads automatically
   ?
6. Shows 0 cases initially
   ?
7. Ready to generate test emails!
```

### When You Click "Generate Test Emails":

```
1. Button clicked
   ?
2. Loading overlay shows: "Generating test emails..."
   ?
3. 5 cases created in ~1 second
   ?
4. Dashboard reloads
   ?
5. Grid shows 5 new cases
   ?
6. Success message updates
   ?
7. Done!
```

---

## ?? Success Checklist

After starting the app:

- [ ] Only ONE window opens (MainWindow)
- [ ] "TESTING MODE" badge visible
- [ ] Dashboard shows initially
- [ ] Logged in as "System Administrator"
- [ ] Click "Generate Test Emails" button
- [ ] Loading overlay appears
- [ ] Overlay disappears after 1-2 seconds
- [ ] 5 cases appear in grid
- [ ] Case numbers: CS-0001 through CS-0005
- [ ] Success message shows at top of sync card
- [ ] Can click button again to generate 5 more

---

## ?? Next Steps

### To Continue Testing:
1. Generate multiple batches of test cases
2. Test double-clicking cases (when detail view is implemented)
3. Test navigation buttons on left sidebar
4. Test assignment rules (if any configured)

### To Switch to Real Email Later:
1. Follow instructions in "Option 1" above
2. Configure Microsoft authentication
3. Grant mailbox permissions
4. Update MainViewModel constructor

---

## ?? Need Help?

### If Still Having Issues:

**Share These Details**:
1. Exact error message (if any)
2. Screenshot of app state
3. Content of latest log file
4. Output window errors (if any)

**Check These Locations**:
- Logs: `%AppData%\WorkflowApp\Logs\`
- Database: SQL Server Management Studio
- Output Window: Visual Studio ? View ? Output

---

## ?? Summary

### What Was Fixed:
? **Duplicate windows** - Removed StartupUri from App.xaml  
? **Button not working** - Fixed service lifetimes and initialization  
? **Dashboard not loading** - Added auto-load after window shows  

### What Testing Mode Does:
?? Generates **fake test emails** locally  
? Does **NOT** read real emails from mailbox  
? Works **without any authentication**  
? Creates cases **instantly**  

### Result:
?? **Clean testing environment with no authentication hassles!**

---

**Ready to test! Press F5 and click the orange button!** ??
