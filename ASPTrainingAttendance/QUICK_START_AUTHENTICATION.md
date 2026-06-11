# Quick Start Guide - Authentication System

## ?? Get Started in 5 Minutes

### 1. Create the Database Table (1 minute)

Run this SQL script in your database:

```sql
USE [YourDatabaseName];

CREATE TABLE [dbo].[UserAccounts](
    [AccountId] INT IDENTITY(1,1) PRIMARY KEY,
    [Email] NVARCHAR(255) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(255) NOT NULL,
    [Salt] NVARCHAR(255) NULL,
    [FirstName] NVARCHAR(100) NULL,
    [LastName] NVARCHAR(100) NULL,
    [Role] NVARCHAR(50) NOT NULL DEFAULT 'User',
    [IsActive] BIT NOT NULL DEFAULT 1,
  [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
    [LastLoginDate] DATETIME NULL,
    [FailedLoginAttempts] INT NULL DEFAULT 0,
    [LockoutEndDate] DATETIME NULL,
    [PasswordResetToken] NVARCHAR(255) NULL,
[PasswordResetTokenExpiry] DATETIME NULL,
    [UserId] INT NULL,
    CONSTRAINT [FK_UserAccounts_refUsers] FOREIGN KEY([UserId]) 
   REFERENCES [dbo].[refUsers]([UserID]) ON DELETE SET NULL
);
```

### 2. Run the Application (1 minute)

```bash
dotnet run
```

Or press **F5** in Visual Studio.

### 3. Register Your Account (2 minutes)

1. Navigate to: `https://localhost:XXXX/Account/Register`
2. Fill in:
   - First Name: `John`
   - Last Name: `Doe`
   - Email: `john.doe@example.com`
   - Password: `Password123` (or your choice, min 6 chars)
   - Confirm Password: `Password123`
3. Click **Create Account**

### 4. Login (1 minute)

1. Use your registered email and password
2. Check "Remember Me" if you want (optional)
3. Click **Sign In**

? **Done!** You're now logged in!

---

## ?? Common Tasks

### Protect a Controller

```csharp
[Authorize]
public class SecureController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

### Check if User is Logged In

```csharp
if (User.Identity?.IsAuthenticated == true)
{
    // User is logged in
}
```

### Get Current User Email

```csharp
var email = User.FindFirst(ClaimTypes.Email)?.Value;
```

### Get Current User Role

```csharp
var role = User.FindFirst(ClaimTypes.Role)?.Value;
```

### Role-Based Authorization

```csharp
[Authorize(Roles = "Admin")]
public IActionResult AdminOnly()
{
    return View();
}
```

### Create Admin User (SQL)

```sql
UPDATE UserAccounts 
SET Role = 'Admin' 
WHERE Email = 'your-email@example.com';
```

### Unlock Locked Account (SQL)

```sql
UPDATE UserAccounts 
SET FailedLoginAttempts = 0, 
    LockoutEndDate = NULL 
WHERE Email = 'locked-user@example.com';
```

---

## ?? Key Features

| Feature | Description | Status |
|---------|-------------|--------|
| Secure Password Hashing | PBKDF2 with SHA256, 100k iterations | ? Implemented |
| Account Lockout | 5 failed attempts = 15 min lockout | ? Implemented |
| Remember Me | 30-day persistent session | ? Implemented |
| Cookie Authentication | Secure, HTTP-only cookies | ? Implemented |
| Role-Based Access | Admin, Manager, User roles | ? Implemented |
| Registration | Self-service account creation | ? Implemented |
| Password Reset | Email-based password reset | ? Coming Soon |
| Two-Factor Auth | 2FA via authenticator app | ? Coming Soon |

---

## ?? Quick Tips

### Tip 1: Always use HTTPS in production
```csharp
// Already configured in Program.cs
app.UseHttpsRedirection();
```

### Tip 2: Check authentication in views
```razor
@if (User.Identity?.IsAuthenticated == true)
{
    <p>Welcome, @User.Identity.Name!</p>
}
else
{
    <a asp-action="Login" asp-controller="Account">Login</a>
}
```

### Tip 3: Add logout button to layout
```razor
@if (User.Identity?.IsAuthenticated == true)
{
  <form asp-action="Logout" asp-controller="Account" method="get">
    <button type="submit" class="btn btn-link">Logout</button>
    </form>
}
```

### Tip 4: Redirect after login
```csharp
// In AccountController
TempData["SuccessMessage"] = "Welcome back!";
return RedirectToAction("IndexModern", "Home");
```

---

## ?? Quick Troubleshooting

| Problem | Solution |
|---------|----------|
| Can't login with correct password | Check database connection, verify account exists |
| Account locked | Wait 15 minutes or run unlock SQL script |
| Registration fails | Email might already exist, check database |
| Redirects to login after login | Verify middleware order in Program.cs |
| Cookies not persisting | Check browser settings, verify HTTPS |

---

## ?? Dependencies (Already Added)

All required dependencies are already configured in `Program.cs`:

```csharp
// Authentication services
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => { /* configured */ });

// Custom services
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();
```

---

## ?? UI Pages

| Page | URL | Description |
|------|-----|-------------|
| Login | `/Account/Login` | Sign in page |
| Register | `/Account/Register` | Create account |
| Logout | `/Account/Logout` | Sign out |
| Home | `/Home/IndexModern` | After login redirect |

---

## ?? Security Settings

| Setting | Value | Configurable in |
|---------|-------|----------------|
| Cookie Lifetime | 2 hours | Program.cs |
| Remember Me Duration | 30 days | Program.cs |
| Failed Login Limit | 5 attempts | AuthService.cs |
| Lockout Duration | 15 minutes | AuthService.cs |
| Password Min Length | 6 characters | AccountController.cs |
| PBKDF2 Iterations | 100,000 | PasswordHasher.cs |

---

## ?? Need More Help?

- ?? Read: `AUTHENTICATION_SYSTEM_GUIDE.md` (full documentation)
- ??? Database: `Database/CreateUserAccountsTable.sql` (SQL script)
- ?? Security: Check `PasswordHasher.cs` for implementation details
- ?? Login: Check `AccountController.cs` for login logic

---

## ? Checklist for Production

- [ ] Change default passwords
- [ ] Enable HTTPS only
- [ ] Configure secure connection strings
- [ ] Set up email service for notifications
- [ ] Implement password reset flow
- [ ] Add audit logging
- [ ] Configure backup strategy
- [ ] Test account lockout
- [ ] Review security headers
- [ ] Implement rate limiting

---

**Quick Reference Version 1.0**  
For complete documentation, see `AUTHENTICATION_SYSTEM_GUIDE.md`
