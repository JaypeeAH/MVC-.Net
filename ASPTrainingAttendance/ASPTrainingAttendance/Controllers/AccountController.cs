using Microsoft.AspNetCore.Mvc;
using ASPTrainingAttendance.Services;
using ASPTrainingAttendance.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ASPTrainingAttendance.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IEmailService _emailService;

        public AccountController(IAuthService authService, IEmailService emailService)
        {
            _authService = authService;
         _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // If user is already authenticated, redirect to home
            if (User.Identity?.IsAuthenticated == true)
    {
     return RedirectToAction("IndexModern", "Home");
   }
return View();
        }

        [HttpPost]
  [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool remember = false)
   {
          if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
      {
     TempData["ErrorMessage"] = "Please enter both email and password.";
   return View();
       }

// Check if account is locked out
      if (await _authService.IsAccountLockedOutAsync(email))
     {
   TempData["ErrorMessage"] = "Account is locked due to multiple failed login attempts. Please try again in 15 minutes.";
       return View();
   }

 // Authenticate user
  var userAccount = await _authService.AuthenticateAsync(email, password);

       if (userAccount == null)
  {
      TempData["ErrorMessage"] = "Invalid email or password. Please try again.";
 return View();
   }

   // Create claims for the authenticated user
            var claims = new List<Claim>
      {
         new Claim(ClaimTypes.NameIdentifier, userAccount.AccountId.ToString()),
    new Claim(ClaimTypes.Email, userAccount.Email),
  new Claim(ClaimTypes.Name, $"{userAccount.FirstName} {userAccount.LastName}"),
 new Claim(ClaimTypes.Role, userAccount.Role),
 new Claim("AccountId", userAccount.AccountId.ToString())
   };

  if (userAccount.UserId.HasValue)
     {
     claims.Add(new Claim("UserId", userAccount.UserId.Value.ToString()));
     }

     var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

   var authProperties = new AuthenticationProperties
            {
     IsPersistent = remember, // Remember me checkbox
    ExpiresUtc = remember ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(2)
  };

       await HttpContext.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
      new ClaimsPrincipal(claimsIdentity),
      authProperties);

   TempData["SuccessMessage"] = $"Welcome back, {userAccount.FirstName}! You've successfully logged in.";
  return RedirectToAction("IndexModern", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
      await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
   TempData["SuccessMessage"] = "You have been logged out successfully.";
   return RedirectToAction("Login");
        }

  [HttpGet]
        public IActionResult Register()
        {
 return View();
        }

     [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password, string confirmPassword, 
      string firstName, string lastName)
    {
 if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || 
       string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
   TempData["ErrorMessage"] = "All fields are required.";
 return View();
    }

    if (password != confirmPassword)
      {
 TempData["ErrorMessage"] = "Passwords do not match.";
  return View();
            }

     if (password.Length < 6)
            {
       TempData["ErrorMessage"] = "Password must be at least 6 characters long.";
       return View();
  }

            var result = await _authService.CreateUserAsync(email, password, firstName, lastName);

          if (!result)
          {
   TempData["ErrorMessage"] = "An account with this email already exists.";
                return View();
            }

       TempData["SuccessMessage"] = "Account created successfully! Please log in.";
    return RedirectToAction("Login");
   }

     // Forgot Password - Step 1: Request Reset
        [HttpGet]
     public IActionResult ForgotPassword()
        {
  return View();
  }

        [HttpPost]
        [ValidateAntiForgeryToken]
     public async Task<IActionResult> ForgotPassword(string email)
        {
    if (string.IsNullOrEmpty(email))
     {
       TempData["ErrorMessage"] = "Please enter your email address.";
     return View();
     }

      // Generate reset token
   var token = await _authService.GeneratePasswordResetTokenAsync(email);
   
     if (token == null)
        {
      // Don't reveal if email exists or not for security
    TempData["SuccessMessage"] = "If an account exists with this email, you will receive a password reset link shortly.";
 return RedirectToAction("Login");
    }

       // Generate reset link
   var resetLink = Url.Action("ResetPassword", "Account", 
      new { email = email, token = token }, 
    Request.Scheme);

       // Get user info for email
            var userAccount = await _authService.GetUserByEmailAsync(email);
            var userName = userAccount != null ? $"{userAccount.FirstName} {userAccount.LastName}" : "User";

       // Send email
     var emailSent = await _emailService.SendPasswordResetEmailAsync(email, resetLink!, userName);

 if (!emailSent)
    {
   _logger.LogWarning($"Failed to send password reset email to {email}");
         }

     // Always show success message for security
     TempData["SuccessMessage"] = "If an account exists with this email, you will receive a password reset link shortly. Please check your email.";
     return RedirectToAction("Login");
        }

 // Forgot Password - Step 2: Reset Password
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
      {
       TempData["ErrorMessage"] = "Invalid password reset link.";
              return RedirectToAction("Login");
     }

            // Validate token
            var isValid = await _authService.ValidatePasswordResetTokenAsync(email, token);
 if (!isValid)
     {
       TempData["ErrorMessage"] = "This password reset link is invalid or has expired. Please request a new one.";
                return RedirectToAction("ForgotPassword");
     }

    ViewBag.Email = email;
      ViewBag.Token = token;
    return View();
        }

        [HttpPost]
      [ValidateAntiForgeryToken]
 public async Task<IActionResult> ResetPassword(string email, string token, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token) || 
     string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
       TempData["ErrorMessage"] = "All fields are required.";
      ViewBag.Email = email;
        ViewBag.Token = token;
         return View();
      }

    if (newPassword != confirmPassword)
  {
     TempData["ErrorMessage"] = "Passwords do not match.";
    ViewBag.Email = email;
          ViewBag.Token = token;
   return View();
            }

 if (newPassword.Length < 6)
       {
      TempData["ErrorMessage"] = "Password must be at least 6 characters long.";
        ViewBag.Email = email;
             ViewBag.Token = token;
         return View();
   }

     // Reset password
        var result = await _authService.ResetPasswordAsync(email, token, newPassword);

            if (!result)
         {
       TempData["ErrorMessage"] = "Failed to reset password. The link may have expired. Please request a new reset link.";
                return RedirectToAction("ForgotPassword");
  }

          TempData["SuccessMessage"] = "Your password has been reset successfully! Please log in with your new password.";
            return RedirectToAction("Login");
        }

      // Helper method to get current user's account ID
    public int? GetCurrentAccountId()
        {
  var accountIdClaim = User.FindFirst("AccountId");
            if (accountIdClaim != null && int.TryParse(accountIdClaim.Value, out int accountId))
    {
          return accountId;
      }
       return null;
        }

        private readonly ILogger<AccountController> _logger = 
            LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<AccountController>();
    }
}
