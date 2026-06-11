using ASPTrainingAttendance.Data;
using ASPTrainingAttendance.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPTrainingAttendance.Services
{
    public interface IAuthService
    {
        // Authenticate user with email and password
        Task<UserAccount?> AuthenticateAsync(string email, string password);
        
        // Get user account by email
        Task<UserAccount?> GetUserByEmailAsync(string email);
      
        // Create new user account
        Task<bool> CreateUserAsync(string email, string password, string firstName, string lastName, string role = "User");
        
        // Update last login timestamp
        Task UpdateLastLoginAsync(int accountId);

   // Check if account is locked out
        Task<bool> IsAccountLockedOutAsync(string email);
        
        // Increment failed login attempts
        Task IncrementFailedLoginAsync(string email);
     
      // Reset failed login attempts
        Task ResetFailedLoginAsync(string email);

        // Password reset functionality
        Task<string?> GeneratePasswordResetTokenAsync(string email);
        Task<bool> ValidatePasswordResetTokenAsync(string email, string token);
        Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
    }

    public class AuthService : IAuthService
    {
      private readonly AttendanceDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
   private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 15;
        private const int ResetTokenExpiryMinutes = 30;

    public AuthService(AttendanceDbContext context, IPasswordHasher passwordHasher)
     {
  _context = context;
_passwordHasher = passwordHasher;
     }

        public async Task<UserAccount?> AuthenticateAsync(string email, string password)
        {
     var account = await GetUserByEmailAsync(email);

            if (account == null || !account.IsActive)
       return null;

 // Check if account is locked out
      if (account.LockoutEndDate.HasValue && account.LockoutEndDate.Value > DateTime.Now)
       return null;

      // Verify password
          if (!_passwordHasher.VerifyPassword(password, account.PasswordHash, account.Salt ?? string.Empty))
            {
      await IncrementFailedLoginAsync(email);
         return null;
      }

            // Reset failed login attempts on successful login
       await ResetFailedLoginAsync(email);
      await UpdateLastLoginAsync(account.AccountId);

   return account;
        }

   public async Task<UserAccount?> GetUserByEmailAsync(string email)
    {
        return await _context.UserAccounts
                .Include(u => u.User)
   .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
     }

        public async Task<bool> CreateUserAsync(string email, string password, string firstName, string lastName, string role = "User")
    {
            // Check if user already exists
 if (await _context.UserAccounts.AnyAsync(u => u.Email.ToLower() == email.ToLower()))
  return false;

       string salt;
            string passwordHash = _passwordHasher.HashPassword(password, out salt);

       var userAccount = new UserAccount
        {
 Email = email,
         PasswordHash = passwordHash,
          Salt = salt,
       FirstName = firstName,
  LastName = lastName,
   Role = role,
         IsActive = true,
   CreatedDate = DateTime.Now,
      FailedLoginAttempts = 0
            };

            _context.UserAccounts.Add(userAccount);
            await _context.SaveChangesAsync();

            return true;
        }

   public async Task UpdateLastLoginAsync(int accountId)
     {
            var account = await _context.UserAccounts.FindAsync(accountId);
  if (account != null)
      {
        account.LastLoginDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsAccountLockedOutAsync(string email)
        {
            var account = await GetUserByEmailAsync(email);
            if (account == null)
           return false;

            return account.LockoutEndDate.HasValue && account.LockoutEndDate.Value > DateTime.Now;
        }

public async Task IncrementFailedLoginAsync(string email)
    {
     var account = await GetUserByEmailAsync(email);
            if (account == null)
  return;

            account.FailedLoginAttempts = (account.FailedLoginAttempts ?? 0) + 1;

 // Lock account if max attempts reached
   if (account.FailedLoginAttempts >= MaxFailedAttempts)
 {
         account.LockoutEndDate = DateTime.Now.AddMinutes(LockoutMinutes);
       }

 await _context.SaveChangesAsync();
    }

        public async Task ResetFailedLoginAsync(string email)
     {
            var account = await GetUserByEmailAsync(email);
            if (account == null)
  return;

 account.FailedLoginAttempts = 0;
          account.LockoutEndDate = null;
            await _context.SaveChangesAsync();
        }

        // Password Reset Functionality
      public async Task<string?> GeneratePasswordResetTokenAsync(string email)
      {
   var account = await GetUserByEmailAsync(email);
            if (account == null || !account.IsActive)
      return null;

          // Generate a secure random token
 var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
  .Replace("+", "")
          .Replace("/", "")
   .Replace("=", "")
   .Substring(0, 32);

         account.PasswordResetToken = token;
  account.PasswordResetTokenExpiry = DateTime.Now.AddMinutes(ResetTokenExpiryMinutes);

  await _context.SaveChangesAsync();

         return token;
    }

   public async Task<bool> ValidatePasswordResetTokenAsync(string email, string token)
        {
    var account = await GetUserByEmailAsync(email);
     if (account == null)
  return false;

   if (string.IsNullOrEmpty(account.PasswordResetToken))
        return false;

            if (account.PasswordResetToken != token)
  return false;

   if (!account.PasswordResetTokenExpiry.HasValue || account.PasswordResetTokenExpiry.Value < DateTime.Now)
      return false;

       return true;
        }

        public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
        {
         if (!await ValidatePasswordResetTokenAsync(email, token))
   return false;

      var account = await GetUserByEmailAsync(email);
       if (account == null)
           return false;

            // Hash new password
            string salt;
      string passwordHash = _passwordHasher.HashPassword(newPassword, out salt);

    // Update password
account.PasswordHash = passwordHash;
       account.Salt = salt;

            // Clear reset token
       account.PasswordResetToken = null;
            account.PasswordResetTokenExpiry = null;

         // Reset failed login attempts
            account.FailedLoginAttempts = 0;
       account.LockoutEndDate = null;

         await _context.SaveChangesAsync();

            return true;
        }
  }
}
