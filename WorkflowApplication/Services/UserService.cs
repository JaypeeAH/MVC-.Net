using Microsoft.EntityFrameworkCore;
using WorkflowApplication.Data;
using WorkflowApplication.Models;
using Serilog;

namespace WorkflowApplication.Services;

public class UserService
{
    private readonly WorkflowDbContext _context;
    private readonly ILogger _logger;
    private User? _currentUser;

    public UserService(WorkflowDbContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public User? CurrentUser => _currentUser;

    public async Task<bool> LoginAsync(string username, string password = "")
    {
        try
        {
            // For demo purposes, we're not implementing password authentication
            // In production, you would validate against Azure AD or a password hash
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (user != null)
            {
                _currentUser = user;
                _logger.Information("User {Username} logged in successfully", username);
                return true;
            }

            _logger.Warning("Login failed for username {Username}", username);
            return false;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Login failed for username {Username}", username);
            return false;
        }
    }

    public void Logout()
    {
        if (_currentUser != null)
        {
            _logger.Information("User {Username} logged out", _currentUser.Username);
            _currentUser = null;
        }
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        try
        {
            return await _context.Users
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get all users");
            return new List<User>();
        }
    }

    public async Task<List<User>> GetActiveUsersAsync()
    {
        try
        {
            return await _context.Users
                .Where(u => u.IsActive)
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get active users");
            return new List<User>();
        }
    }

    public async Task<List<User>> GetUsersByRoleAsync(string role)
    {
        try
        {
            return await _context.Users
                .Where(u => u.Role == role && u.IsActive)
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get users by role {Role}", role);
            return new List<User>();
        }
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        try
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get user by username {Username}", username);
            return null;
        }
    }

    public async Task<User?> GetUserByIdAsync(int userId)
    {
        try
        {
            return await _context.Users.FindAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get user {UserId}", userId);
            return null;
        }
    }

    public async Task<User?> CreateUserAsync(string username, string email, string firstName, string lastName, 
        string role, string? department = null, string? azureAdId = null)
    {
        try
        {
            var user = new User
            {
                Username = username,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Role = role,
                Department = department,
                AzureADID = azureAdId,
                IsActive = true,
                CreatedDate = DateTime.Now,
                LastModifiedDate = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.Information("Created user {Username}", username);
            return user;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to create user {Username}", username);
            return null;
        }
    }

    public async Task<bool> UpdateUserAsync(int userId, string email, string firstName, string lastName, 
        string role, string? department, bool isActive, string? signature = null)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                _logger.Warning("User {UserId} not found", userId);
                return false;
            }

            user.Email = email;
            user.FirstName = firstName;
            user.LastName = lastName;
            user.Role = role;
            user.Department = department;
            user.IsActive = isActive;
            user.Signature = signature;
            user.LastModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.Information("Updated user {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to update user {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> DeactivateUserAsync(int userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                _logger.Warning("User {UserId} not found", userId);
                return false;
            }

            user.IsActive = false;
            user.LastModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.Information("Deactivated user {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to deactivate user {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> ActivateUserAsync(int userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                _logger.Warning("User {UserId} not found", userId);
                return false;
            }

            user.IsActive = true;
            user.LastModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.Information("Activated user {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to activate user {UserId}", userId);
            return false;
        }
    }

    public bool IsAdmin()
    {
        return _currentUser?.Role == "Admin";
    }

    public bool IsManagerOrAdmin()
    {
        return _currentUser?.Role == "Admin" || _currentUser?.Role == "Manager";
    }
}
