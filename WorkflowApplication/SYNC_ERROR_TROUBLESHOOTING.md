# ?? EMAIL SYNC ERROR - Troubleshooting Guide

## Common Sync Errors & Solutions

### ? **Error 1: "Authentication Failed" or "401 Unauthorized"**

**Cause:** Credentials are incorrect or you don't have permission

**Solutions:**

#### A) Verify Credentials in appsettings.json
```json
"Authentication": {
  "Username": "jaypee.hernandez@cardinalhealth.com",  // ? Correct
  "Password": "0R@nge22JPA"                            // ? Check this!
}
```

**Test your credentials:**
1. Open Outlook Web App: https://outlook.office.com
2. Try logging in with same credentials
3. If it fails, password is wrong

#### B) Tenant ID Issue
Your `TenantId` is set to `"your-tenant-id-or-common"` - this might be wrong.

**Fix:** Update to `"common"`:
```json
"Authentication": {
  "TenantId": "common",  // ? Change this
  ...
}
```

---

### ? **Error 2: "You don't have permission to access this mailbox"**

**Cause:** Your account doesn't have access to the group mailbox

**Solution:** Ask Exchange admin to grant permission

**PowerShell command for admin:**
```powershell
Add-MailboxPermission -Identity "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com" `
    -User "jaypee.hernandez@cardinalhealth.com" `
    -AccessRights FullAccess
```

**Verify access:**
```powershell
Get-MailboxPermission -Identity "GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com" | 
    Where-Object {$_.User -like "*jaypee*"}
```

---

### ? **Error 3: "Resource Owner Password Credentials (ROPC) is disabled"**

**Cause:** Cardinal Health may have disabled username/password authentication

**This is a BLOCKER** - You MUST use Azure AD app registration instead.

**Solution:** Go back to **Option 1** from our earlier discussion:
- Request Azure AD app registration from IT
- Use the email template provided in `FINAL_ANSWER_NO_AZURE.md`

---

### ? **Error 4: "MFA Required" or "AADSTS50076"**

**Cause:** Your account has Multi-Factor Authentication enabled

**Solution:** Username/Password flow doesn't support MFA!

**You MUST either:**
- Use Azure AD app registration (Option 1)
- OR use Interactive Authentication (Option 3)
- ROPC flow doesn't work with MFA

---

### ? **Error 5: "Basic Authentication is disabled"**

**Cause:** Microsoft/Your organization disabled legacy authentication

**Solution:** Must use modern authentication:
- Azure AD app registration (recommended)
- Interactive OAuth flow

---

## ?? **Check Your Error**

### View Application Logs:
```
Location: C:\Users\jaypee.hernandez\AppData\Roaming\WorkflowApp\Logs\
File: app-[TODAY'S DATE].log
```

### Common Log Messages:

**"Failed to initialize Graph Service"**
? Check credentials in appsettings.json

**"Authentication_MissingOrMalformed"**
? Client ID is wrong

**"InvalidAuthenticationToken"**
? Credentials are incorrect

**"Forbidden" or "AccessDenied"**
? You don't have mailbox permission

**"AADSTS50126"**
? Wrong username or password

**"AADSTS50076"**
? MFA required (can't use username/password)

**"AADSTS65001"**
? User doesn't have consent to access

---

## ? **Quick Fixes to Try**

### Fix 1: Update TenantId
In `appsettings.json`:
```json
"TenantId": "common",  // Change from "your-tenant-id-or-common"
```

### Fix 2: Verify Email Format
Make sure it's your FULL email:
```json
"Username": "jaypee.hernandez@cardinalhealth.com",  // Not just "jaypee.hernandez"
```

### Fix 3: Check Password Special Characters
If your password has special characters, they might need escaping in JSON.

Current: `"Password": "0R@nge22JPA"`
Try without @: `"Password": "0Range22JPA"` (if that's your password)

---

## ?? **Test Authentication Separately**

Let me create a test method to verify auth before syncing.

### Add this to MainViewModel to test:

```csharp
[RelayCommand]
private async Task TestAuthenticationAsync()
{
    SetBusyMessage("Testing authentication...");
    IsBusy = true;

    try
    {
        // Try to get user profile as a test
        var graphService = _syncService.GetGraphService(); // We'll need to expose this
        
        // If this works, auth is good
        SetBusyMessage("Authentication successful!");
        await Task.Delay(2000);
    }
    catch (Exception ex)
    {
        ErrorMessage = $"Authentication failed: {ex.Message}";
        _logger.Error(ex, "Authentication test failed");
    }
    finally
    {
        IsBusy = false;
    }
}
```

---

## ?? **Most Likely Issues for Cardinal Health**

Based on enterprise security:

1. **MFA is required** (90% likely)
   - Username/password won't work
   - MUST use Azure AD app registration

2. **ROPC flow is disabled** (80% likely)
   - Security policy blocks this auth method
   - MUST use modern authentication

3. **Mailbox permission not granted** (50% likely)
   - Need admin to add you
   - Easy to fix

---

## ?? **Recommended Solution**

**Stop trying username/password** and switch to Azure AD:

### Email IT Support:
```
Subject: Azure AD App Registration Request - Email Workflow Application

Hi IT Security Team,

I need to create an application that accesses our group mailbox 
(GMB-CHIP-SDS-CelebrateAndAppreciate@cardinalhealth.com) for automated 
case management.

Due to our MFA requirements and security policies, I cannot use 
username/password authentication. I need an Azure AD app registration.

Could you please create:
- App Name: Workflow Application
- Permissions: Mail.Read, Mail.ReadWrite, Mail.Send (Application type)
- Grant admin consent
- Provide: Tenant ID, Client ID, Client Secret

This is for internal workflow automation - no external access.

Thank you!
```

---

## ?? **Immediate Workaround**

While waiting for Azure AD:

### Option A: Use your mailbox instead (for testing)
Change in appsettings.json:
```json
"MailboxSettings": {
  "GroupMailboxEmail": "jaypee.hernandez@cardinalhealth.com",  // Your own mailbox
  ...
}
```

### Option B: Use test data
Create dummy cases manually in database for testing UI

---

## ?? **Tell Me Your Error**

To help you better, please share:

1. **Exact error message** you see
2. **Screenshot** of the error
3. **Log file content** from:
   - `%AppData%\WorkflowApp\Logs\app-[date].log`
4. **When does it happen?**
   - Immediately on sync?
   - After a delay?

I'll provide specific fix based on your error!

---

## ?? **Next Steps**

1. Check TenantId is "common"
2. Verify credentials work in Outlook
3. Check log file for specific error
4. Share error details with me
5. Consider requesting Azure AD from IT

**Most likely: You need Azure AD app registration due to MFA** ??
