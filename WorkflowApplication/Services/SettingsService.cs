using Microsoft.EntityFrameworkCore;
using WorkflowApplication.Data;
using WorkflowApplication.Models;
using Serilog;

namespace WorkflowApplication.Services;

public class SettingsService
{
    private readonly WorkflowDbContext _context;
    private readonly ILogger _logger;

    public SettingsService(WorkflowDbContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<string?> GetSettingAsync(string key)
    {
        try
        {
            var setting = await _context.ApplicationSettings
                .FirstOrDefaultAsync(s => s.SettingKey == key);

            return setting?.SettingValue;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get setting {Key}", key);
            return null;
        }
    }

    public async Task<T?> GetSettingAsync<T>(string key, T? defaultValue = default)
    {
        try
        {
            var settingValue = await GetSettingAsync(key);
            if (string.IsNullOrEmpty(settingValue))
                return defaultValue;

            if (typeof(T) == typeof(string))
                return (T)(object)settingValue;

            if (typeof(T) == typeof(int))
                return int.TryParse(settingValue, out int intValue) ? (T)(object)intValue : defaultValue;

            if (typeof(T) == typeof(bool))
                return bool.TryParse(settingValue, out bool boolValue) ? (T)(object)boolValue : defaultValue;

            if (typeof(T) == typeof(DateTime))
                return DateTime.TryParse(settingValue, out DateTime dateValue) ? (T)(object)dateValue : defaultValue;

            return defaultValue;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get typed setting {Key}", key);
            return defaultValue;
        }
    }

    public async Task<bool> SetSettingAsync(string key, string value, string? settingType = "String", string? description = null)
    {
        try
        {
            var setting = await _context.ApplicationSettings
                .FirstOrDefaultAsync(s => s.SettingKey == key);

            if (setting == null)
            {
                setting = new ApplicationSetting
                {
                    SettingKey = key,
                    SettingValue = value,
                    SettingType = settingType,
                    Description = description,
                    LastModifiedDate = DateTime.Now
                };
                _context.ApplicationSettings.Add(setting);
            }
            else
            {
                setting.SettingValue = value;
                setting.LastModifiedDate = DateTime.Now;
                if (!string.IsNullOrEmpty(description))
                    setting.Description = description;
            }

            await _context.SaveChangesAsync();
            _logger.Information("Setting {Key} updated", key);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to set setting {Key}", key);
            return false;
        }
    }

    public async Task<List<ApplicationSetting>> GetAllSettingsAsync()
    {
        try
        {
            return await _context.ApplicationSettings
                .OrderBy(s => s.SettingKey)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get all settings");
            return new List<ApplicationSetting>();
        }
    }

    public async Task<bool> DeleteSettingAsync(string key)
    {
        try
        {
            var setting = await _context.ApplicationSettings
                .FirstOrDefaultAsync(s => s.SettingKey == key);

            if (setting == null)
            {
                _logger.Warning("Setting {Key} not found", key);
                return false;
            }

            _context.ApplicationSettings.Remove(setting);
            await _context.SaveChangesAsync();

            _logger.Information("Setting {Key} deleted", key);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to delete setting {Key}", key);
            return false;
        }
    }

    // Predefined setting keys
    public static class SettingKeys
    {
        public const string GroupMailboxEmail = "GroupMailboxEmail";
        public const string AzureTenantId = "AzureTenantId";
        public const string AzureClientId = "AzureClientId";
        public const string AzureClientSecret = "AzureClientSecret";
        public const string SyncIntervalMinutes = "SyncIntervalMinutes";
        public const string MaxEmailsPerSync = "MaxEmailsPerSync";
        public const string AttachmentsPath = "AttachmentsPath";
        public const string MaxFileSizeMB = "MaxFileSizeMB";
        public const string ConnectionString = "ConnectionString";
    }
}
