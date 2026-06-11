using CHIIProjectManagement.NET.Models;
using CHIIProjectManagement.NET.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CHIIProjectManagement.NET.Controllers
{
    /// <summary>
  /// Controller for authentication and account management
    /// </summary>
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
  private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
     UserManager<ApplicationUser> userManager,
  SignInManager<ApplicationUser> signInManager,
      ILogger<AccountController> logger)
     {
         _userManager = userManager;
  _signInManager = signInManager;
        _logger = logger;
        }

        /// <summary>
        /// Display login page
     /// </summary>
        [HttpGet]
 [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
     {
  ViewData["ReturnUrl"] = returnUrl;
       return View();
 }

        /// <summary>
        /// Process login request
   /// </summary>
   [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
      public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
    ViewData["ReturnUrl"] = returnUrl;

  if (ModelState.IsValid)
   {
    var user = await _userManager.FindByEmailAsync(model.Email);
 
    if (user == null)
    {
     ModelState.AddModelError(string.Empty, "Invalid login attempt.");
return View(model);
       }

           // Check if user is active
    if (!user.IsActive)
      {
        ModelState.AddModelError(string.Empty, "This account has been deactivated. Please contact your administrator.");
           return View(model);
    }

     var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);

    if (result.Succeeded)
   {
        // Update last login date
      user.LastLoginDate = DateTime.UtcNow;
       await _userManager.UpdateAsync(user);

         _logger.LogInformation($"User {model.Email} logged in.");
  
     if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
   {
                 return Redirect(returnUrl);
    }

    return RedirectToAction("Index", "Dashboard");
   }

    if (result.IsLockedOut)
      {
      _logger.LogWarning($"User {model.Email} account locked out.");
          ModelState.AddModelError(string.Empty, "Account locked due to multiple failed login attempts. Please try again in 30 minutes.");
               return View(model);
           }
       
    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
       }

      return View(model);
  }

        /// <summary>
  /// Display registration page
        /// </summary>
 [HttpGet]
[AllowAnonymous]
        public IActionResult Register()
     {
            return View();
        }

/// <summary>
   /// Process registration request
   /// </summary>
  [HttpPost]
 [AllowAnonymous]
[ValidateAntiForgeryToken]
   public async Task<IActionResult> Register(RegisterViewModel model)
        {
    if (ModelState.IsValid)
  {
    var user = new ApplicationUser
    {
      UserName = model.Email,
Email = model.Email,
      FirstName = model.FirstName,
LastName = model.LastName,
    LocationPreference = model.LocationPreference,
       Role = "User", // Default role
      IsActive = true,
      CreatedDate = DateTime.UtcNow
        };

     var result = await _userManager.CreateAsync(user, model.Password);

 if (result.Succeeded)
          {
    _logger.LogInformation($"User {model.Email} created a new account.");

    await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Dashboard");
  }

     foreach (var error in result.Errors)
    {
        ModelState.AddModelError(string.Empty, error.Description);
         }
       }

        return View(model);
      }

 /// <summary>
        /// Logout user
      /// </summary>
      [HttpPost]
  [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
   {
       await _signInManager.SignOutAsync();
   _logger.LogInformation("User logged out.");
  return RedirectToAction("Login", "Account");
        }

 /// <summary>
    /// Display access denied page
/// </summary>
        [HttpGet]
        public IActionResult AccessDenied()
        {
 return View();
        }

        /// <summary>
      /// Display user profile
    /// </summary>
   [HttpGet]
  [Authorize]
  public async Task<IActionResult> Profile()
   {
       var user = await _userManager.GetUserAsync(User);
       if (user == null)
       {
      return NotFound();
   }

     return View(user);
 }

   /// <summary>
    /// Display change password page
        /// </summary>
  [HttpGet]
      [Authorize]
        public IActionResult ChangePassword()
     {
     return View();
 }

     /// <summary>
     /// Process change password request
  /// </summary>
   [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
     {
     if (!ModelState.IsValid)
      {
       return View(model);
        }

  var user = await _userManager.GetUserAsync(User);
   if (user == null)
   {
       return NotFound();
     }

            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

     if (result.Succeeded)
   {
        await _signInManager.RefreshSignInAsync(user);
   _logger.LogInformation($"User {user.Email} changed their password successfully.");
    TempData["SuccessMessage"] = "Your password has been changed successfully.";
        return RedirectToAction(nameof(Profile));
   }

     foreach (var error in result.Errors)
       {
      ModelState.AddModelError(string.Empty, error.Description);
  }

       return View(model);
        }
    }
}
