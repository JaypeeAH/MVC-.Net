# Authentication System Implementation Guide

## Overview
A complete, production-ready authentication system has been implemented for the ASP Training Attendance application with secure password hashing, cookie-based authentication, and account lockout features.

## ??? Database Schema

### UserAccounts Table Structure

```sql
CREATE TABLE UserAccounts (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Salt NVARCHAR(255) NULL,
    FirstName NVARCHAR(100) NULL,
    LastName NVARCHAR(100) NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT 'User',
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    LastLoginDate DATETIME NULL,
    FailedLoginAttempts INT NULL DEFAULT 0,
    LockoutEndDate DATETIME NULL,
    PasswordResetToken NVARCHAR(255) NULL,
    PasswordResetTokenExpiry DATETIME NULL,
    UserId INT NULL,
 FOREIGN KEY (UserId) REFERENCES refUsers(UserID) ON DELETE SET NULL
);
```

### Table Columns Explained

| Column | Type | Description |
|--------|------|-------------|
| `AccountId` | INT | Primary key, auto-increment |
| `Email` | NVARCHAR(255) | Unique email address for login |
| `PasswordHash` | NVARCHAR(255) | Hashed password using PBKDF2 |
| `Salt` | NVARCHAR(255) | Random salt for password hashing |
| `FirstName` | NVARCHAR(100) | User's first name |
| `LastName` | NVARCHAR(100) | User's last name |
| `Role` | NVARCHAR(50) | User role (Admin, Manager, User) |
| `IsActive` | BIT | Account active status |
| `CreatedDate` | DATETIME | Account creation timestamp |
| `LastLoginDate` | DATETIME | Last successful login timestamp |
| `FailedLoginAttempts` | INT | Failed login counter for lockout |
| `LockoutEndDate` | DATETIME | Account lockout expiration |
| `PasswordResetToken` | NVARCHAR(255) | Token for password reset (future) |
| `PasswordResetTokenExpiry` | DATETIME | Token expiration date |
| `UserId` | INT | Optional link to RefUser table |

## ?? Files Created/Modified

### New Files

1. **Models/UserAccount.cs**
   - Entity model for user accounts
   - Properties for authentication and account management
   - Navigation property to RefUser

2. **Services/PasswordHasher.cs**
   - Implements PBKDF2 password hashing
   - Uses SHA256 with 100,000 iterations
   - Generates random salts
   - Constant-time comparison for security

3. **Services/AuthService.cs**
   - Handles user authentication
   - Manages account lockout (5 attempts, 15 min lockout)
   - Creates new user accounts
 - Tracks login attempts and last login

4. **Database/CreateUserAccountsTable.sql**
   - SQL script to create the UserAccounts table
   - Includes indexes for performance
   - Creates constraints and defaults

### Modified Files

1. **Controllers/AccountController.cs**
   - Updated to use AuthService
   - Implements cookie-based authentication
   - Added claims for user identity and roles
   - Supports "Remember Me" functionality
   - Fully functional registration

2. **Data/AttendanceDbContext.cs**
   - Added UserAccounts DbSet
   - Configured UserAccount entity mapping
   - Added foreign key relationship

3. **Program.cs**
   - Registered IPasswordHasher and IAuthService
   - Configured Cookie Authentication
   - Added session support
   - Configured authentication middleware

4. **Views/Account/Register.cshtml**
   - Converted from placeholder to functional registration form
   - Added client-side password matching validation
   - Modern, responsive design matching login page

## ?? Security Features

### Password Security
- **PBKDF2 Algorithm**: Industry-standard key derivation function
- **SHA256 Hashing**: Cryptographically secure hash function
- **100,000 Iterations**: Resistant to brute-force attacks
- **Random Salt**: 256-bit salt for each password
- **Constant-Time Comparison**: Prevents timing attacks

### Account Protection
- **Account Lockout**: After 5 failed login attempts
- **15-Minute Lockout**: Prevents brute-force attacks
- **Failed Attempt Tracking**: Increments on each failed login
- **Auto-Reset**: Clears failed attempts on successful login

### Session Security
- **HTTP-Only Cookies**: Prevents XSS attacks
- **Secure Cookies**: HTTPS-only transmission
- **SameSite Strict**: Prevents CSRF attacks
- **Sliding Expiration**: Auto-extends active sessions
- **Configurable Timeout**: 2 hours default (30 days with Remember Me)

## ?? Setup Instructions

### Step 1: Database Setup

1. Open SQL Server Management Studio
2. Connect to your database server
3. Run the script: `Database/CreateUserAccountsTable.sql`
4. Modify the database name in the script if needed

```sql
USE [YourDatabaseName];  -- Replace with your database name
```

### Step 2: Verify Connection String

Ensure your `appsettings.json` has the correct connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=YOUR_DB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Step 3: Run the Application

```bash
dotnet run
```

Or press F5 in Visual Studio.

### Step 4: Create Your First Account

1. Navigate to `/Account/Register`
2. Fill in the registration form:
   - First Name
   - Last Name
   - Email Address
   - Password (min 6 characters)
   - Confirm Password
3. Click "Create Account"
4. You'll be redirected to the login page

### Step 5: Login

1. Enter your email and password
2. Optionally check "Remember Me"
3. Click "Sign In"
4. You'll be redirected to the home page

## ?? Usage Examples

### Checking if User is Authenticated

In any controller:
```csharp
if (User.Identity?.IsAuthenticated == true)
{
    // User is logged in
}
```

### Getting Current User Information

```csharp
var email = User.FindFirst(ClaimTypes.Email)?.Value;
var role = User.FindFirst(ClaimTypes.Role)?.Value;
var accountId = User.FindFirst("AccountId")?.Value;
var userId = User.FindFirst("UserId")?.Value;
```

### Protecting Controllers/Actions

Add `[Authorize]` attribute:

```csharp
[Authorize]  // Requires authentication
public class MyController : Controller
{
    public IActionResult Index()
  {
        return View();
    }
}
```

Role-based authorization:

```csharp
[Authorize(Roles = "Admin")]
public IActionResult AdminOnly()
{
return View();
}
```

### Programmatic Login

```csharp
public class MyController : Controller
{
    private readonly IAuthService _authService;
    
    public async Task<IActionResult> AutoLogin(string email, string password)
    {
        var user = await _authService.AuthenticateAsync(email, password);
        if (user != null)
        {
     // Create claims and sign in...
      }
    }
}
```

## ?? User Interface

### Login Page Features
- Modern split-screen design
- Animated background
- Form validation
- Error/success messages
- Social login placeholders (UI only)
- "Remember Me" option
- "Forgot Password" link (UI only)

### Registration Page Features
- Clean, modern design
- Two-column layout for names
- Real-time password matching validation
- Client-side form validation
- Auto-dismissing alerts
- Responsive design

## ?? Role-Based Access Control

### Default Roles
- **User**: Standard user access
- **Manager**: Department manager access
- **Admin**: Full system access

### Creating Admin Account

When registering, the default role is "User". To create an admin:

**Option 1: Direct Database Update**
```sql
UPDATE UserAccounts 
SET Role = 'Admin' 
WHERE Email = 'admin@example.com';
```

**Option 2: Programmatically**
```csharp
await _authService.CreateUserAsync(
    "admin@example.com", 
    "SecurePassword123", 
    "Admin", 
    "User",
    "Admin"  // Role parameter
);
```

## ??? API Reference

### IAuthService Interface

```csharp
public interface IAuthService
{
    // Authenticate user with email and password
  Task<UserAccount?> AuthenticateAsync(string email, string password);
    
    // Get user account by email
    Task<UserAccount?> GetUserByEmailAsync(string email);
    
    // Create new user account
    Task<bool> CreateUserAsync(string email, string password, 
  string firstName, string lastName, string role = "User");
    
    // Update last login timestamp
    Task UpdateLastLoginAsync(int accountId);

 // Check if account is locked out
    Task<bool> IsAccountLockedOutAsync(string email);
    
    // Increment failed login attempts
    Task IncrementFailedLoginAsync(string email);
    
    // Reset failed login attempts
    Task ResetFailedLoginAsync(string email);
}
```

### IPasswordHasher Interface

```csharp
public interface IPasswordHasher
{
    // Hash password and return salt
    string HashPassword(string password, out string salt);
    
    // Verify password against hash and salt
    bool VerifyPassword(string password, string hash, string salt);
}
```

## ?? Claims Stored in Cookie

When a user logs in, the following claims are stored:

| Claim Type | Example Value | Description |
|------------|---------------|-------------|
| `NameIdentifier` | "1" | Account ID |
| `Email` | "user@example.com" | User's email |
| `Name` | "John Doe" | Full name |
| `Role` | "Admin" | User role |
| `AccountId` | "1" | Account ID (custom) |
| `UserId` | "5" | RefUser ID (if linked) |

## ?? Future Enhancements

### To Be Implemented

1. **Password Reset Flow**
   - Email verification
   - Token generation
   - Secure password reset

2. **Email Verification**
   - Send verification email on registration
   - Verify email before account activation

3. **Two-Factor Authentication (2FA)**
   - TOTP (Time-based One-Time Password)
   - SMS verification
   - Authenticator app integration

4. **Social Login Integration**
   - Google OAuth 2.0
   - Microsoft OAuth 2.0
   - Facebook Login

5. **Account Management**
   - Change password
   - Update profile
   - View login history
   - Manage sessions

6. **Admin Panel**
   - User management
   - Role assignment
   - Account activation/deactivation
   - View audit logs

## ?? Troubleshooting

### Issue: Login redirects back to login page

**Solution**: Check authentication middleware order in Program.cs:
```csharp
app.UseAuthentication();  // Must be before UseAuthorization
app.UseAuthorization();
```

### Issue: "User not found" after registration

**Solution**: Verify the UserAccounts table exists and registration was successful.
Check database logs.

### Issue: Password not accepting valid credentials

**Solution**: 
1. Ensure password is at least 6 characters
2. Check for extra spaces
3. Verify database connection
4. Check PasswordHasher implementation

### Issue: Account locked after failed attempts

**Solution**: Wait 15 minutes or manually reset:
```sql
UPDATE UserAccounts 
SET FailedLoginAttempts = 0, LockoutEndDate = NULL 
WHERE Email = 'user@example.com';
```

## ?? Testing

### Test Scenarios

1. **Registration**
   - Valid registration
   - Duplicate email
   - Password mismatch
 - Short password
   - Missing fields

2. **Login**
   - Valid credentials
   - Invalid email
   - Invalid password
   - Locked account
   - Inactive account

3. **Remember Me**
   - Checked: Session persists 30 days
   - Unchecked: Session expires in 2 hours

4. **Logout**
   - Clears authentication cookie
- Redirects to login page
   - Cannot access protected pages

## ?? Security Best Practices

### Implemented
- ? Password hashing with salt
- ? PBKDF2 with high iteration count
- ? Account lockout protection
- ? Secure cookie configuration
- ? HTTPS enforcement
- ? CSRF protection
- ? SQL injection prevention (EF Core)

### Recommended for Production
- ?? Implement password reset
- ?? Add email verification
- ?? Enable 2FA
- ?? Implement rate limiting
- ?? Add audit logging
- ?? Configure HSTS
- ?? Use Azure Key Vault for secrets
- ?? Implement Content Security Policy

## ?? Additional Resources

- [ASP.NET Core Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [Cookie Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie)
- [PBKDF2 Algorithm](https://en.wikipedia.org/wiki/PBKDF2)
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)

## ?? Support

For issues or questions:
1. Check the troubleshooting section
2. Review the code comments
3. Consult the documentation
4. Contact your system administrator

---

**Version**: 1.0  
**Last Updated**: 2024  
**Author**: ASP Training Attendance Team
