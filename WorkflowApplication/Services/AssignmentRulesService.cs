using Microsoft.EntityFrameworkCore;
using WorkflowApplication.Data;
using WorkflowApplication.Models;
using Serilog;

namespace WorkflowApplication.Services;

public class AssignmentRulesService
{
    private readonly WorkflowDbContext _context;
    private readonly ILogger _logger;

    public AssignmentRulesService(WorkflowDbContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<AssignmentRule>> GetAllRulesAsync()
    {
        try
        {
            return await _context.AssignmentRules
                .Include(r => r.Conditions)
                .Include(r => r.AssignToUser)
                .Include(r => r.CreatedByUser)
                .OrderBy(r => r.Priority)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get assignment rules");
            return new List<AssignmentRule>();
        }
    }

    public async Task<List<AssignmentRule>> GetActiveRulesAsync()
    {
        try
        {
            return await _context.AssignmentRules
                .Where(r => r.IsActive)
                .Include(r => r.Conditions)
                .Include(r => r.AssignToUser)
                .OrderBy(r => r.Priority)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get active assignment rules");
            return new List<AssignmentRule>();
        }
    }

    public async Task<AssignmentRule?> GetRuleByIdAsync(int ruleId)
    {
        try
        {
            return await _context.AssignmentRules
                .Include(r => r.Conditions)
                .Include(r => r.AssignToUser)
                .Include(r => r.CreatedByUser)
                .FirstOrDefaultAsync(r => r.RuleID == ruleId);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get rule {RuleId}", ruleId);
            return null;
        }
    }

    public async Task<AssignmentRule?> CreateRuleAsync(string ruleName, string? description, int priority, 
        int assignToUserId, int createdByUserId, List<RuleCondition> conditions)
    {
        try
        {
            var rule = new AssignmentRule
            {
                RuleName = ruleName,
                Description = description,
                Priority = priority,
                AssignToUserID = assignToUserId,
                CreatedByUserID = createdByUserId,
                IsActive = true,
                CreatedDate = DateTime.Now,
                LastModifiedDate = DateTime.Now
            };

            _context.AssignmentRules.Add(rule);
            await _context.SaveChangesAsync();

            // Add conditions
            foreach (var condition in conditions)
            {
                condition.RuleID = rule.RuleID;
                condition.CreatedDate = DateTime.Now;
                _context.RuleConditions.Add(condition);
            }

            await _context.SaveChangesAsync();

            _logger.Information("Created assignment rule {RuleName}", ruleName);
            return rule;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to create assignment rule");
            return null;
        }
    }

    public async Task<bool> UpdateRuleAsync(int ruleId, string ruleName, string? description, int priority, 
        int assignToUserId, bool isActive, List<RuleCondition> conditions)
    {
        try
        {
            var rule = await _context.AssignmentRules
                .Include(r => r.Conditions)
                .FirstOrDefaultAsync(r => r.RuleID == ruleId);

            if (rule == null)
            {
                _logger.Warning("Rule {RuleId} not found", ruleId);
                return false;
            }

            rule.RuleName = ruleName;
            rule.Description = description;
            rule.Priority = priority;
            rule.AssignToUserID = assignToUserId;
            rule.IsActive = isActive;
            rule.LastModifiedDate = DateTime.Now;

            // Remove existing conditions
            _context.RuleConditions.RemoveRange(rule.Conditions);

            // Add new conditions
            foreach (var condition in conditions)
            {
                condition.RuleID = ruleId;
                condition.CreatedDate = DateTime.Now;
                _context.RuleConditions.Add(condition);
            }

            await _context.SaveChangesAsync();

            _logger.Information("Updated assignment rule {RuleId}", ruleId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to update assignment rule {RuleId}", ruleId);
            return false;
        }
    }

    public async Task<bool> DeleteRuleAsync(int ruleId)
    {
        try
        {
            var rule = await _context.AssignmentRules.FindAsync(ruleId);
            if (rule == null)
            {
                _logger.Warning("Rule {RuleId} not found", ruleId);
                return false;
            }

            _context.AssignmentRules.Remove(rule);
            await _context.SaveChangesAsync();

            _logger.Information("Deleted assignment rule {RuleId}", ruleId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to delete assignment rule {RuleId}", ruleId);
            return false;
        }
    }

    public async Task<bool> ToggleRuleStatusAsync(int ruleId, bool isActive)
    {
        try
        {
            var rule = await _context.AssignmentRules.FindAsync(ruleId);
            if (rule == null)
            {
                _logger.Warning("Rule {RuleId} not found", ruleId);
                return false;
            }

            rule.IsActive = isActive;
            rule.LastModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.Information("Rule {RuleId} status changed to {IsActive}", ruleId, isActive);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to toggle rule {RuleId} status", ruleId);
            return false;
        }
    }

    public async Task<(bool matched, AssignmentRule? rule)> EvaluateRulesAsync(string subject, string? body, 
        string senderEmail, string? recipientTo, string? recipientCC)
    {
        try
        {
            var activeRules = await GetActiveRulesAsync();

            foreach (var rule in activeRules)
            {
                if (EvaluateRule(rule, subject, body, senderEmail, recipientTo, recipientCC))
                {
                    _logger.Information("Email matched rule {RuleName}", rule.RuleName);
                    return (true, rule);
                }
            }

            return (false, null);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to evaluate rules");
            return (false, null);
        }
    }

    private bool EvaluateRule(AssignmentRule rule, string subject, string? body, string senderEmail, 
        string? recipientTo, string? recipientCC)
    {
        if (!rule.Conditions.Any())
            return false;

        // All conditions must match (AND logic)
        foreach (var condition in rule.Conditions)
        {
            string fieldValue = condition.FieldType switch
            {
                "Subject" => subject,
                "Body" => body ?? string.Empty,
                "Sender" => senderEmail,
                "RecipientTO" => recipientTo ?? string.Empty,
                "RecipientCC" => recipientCC ?? string.Empty,
                _ => string.Empty
            };

            if (!EvaluateCondition(condition, fieldValue))
            {
                return false;
            }
        }

        return true;
    }

    private bool EvaluateCondition(RuleCondition condition, string fieldValue)
    {
        var compareValue = condition.ConditionValue;
        
        if (!condition.MatchCase)
        {
            fieldValue = fieldValue.ToLowerInvariant();
            compareValue = compareValue.ToLowerInvariant();
        }

        return condition.OperatorType switch
        {
            "Contains" => fieldValue.Contains(compareValue),
            "StartsWith" => fieldValue.StartsWith(compareValue),
            "EndsWith" => fieldValue.EndsWith(compareValue),
            "Equals" => fieldValue.Equals(compareValue),
            "NotContains" => !fieldValue.Contains(compareValue),
            _ => false
        };
    }
}
