using Microsoft.EntityFrameworkCore;
using WorkflowApplication.Data;
using WorkflowApplication.Models;
using Serilog;

namespace WorkflowApplication.Services;

/// <summary>
/// Mock Email Service for TESTING ONLY
/// Generates fake emails without requiring Microsoft Graph authentication
/// </summary>
public class MockEmailService
{
    private readonly CaseService _caseService;
    private readonly AssignmentRulesService _rulesService;
    private readonly WorkflowDbContext _context;
    private readonly ILogger _logger;
    private readonly Random _random = new();

    private readonly string[] _sampleSubjects = new[]
    {
        "Need help with password reset",
        "Account locked - urgent",
        "Question about benefits enrollment",
        "IT support - laptop not working",
        "Request for access to shared drive",
        "Email signature update needed",
        "VPN connection issues",
        "Software installation request",
        "Printer not responding",
        "Meeting room booking inquiry"
    };

    private readonly string[] _sampleSenders = new[]
    {
        "john.smith@cardinalhealth.com",
        "sarah.johnson@cardinalhealth.com",
        "michael.brown@cardinalhealth.com",
        "emily.davis@cardinalhealth.com",
        "robert.wilson@cardinalhealth.com",
        "jennifer.moore@cardinalhealth.com",
        "william.taylor@cardinalhealth.com",
        "lisa.anderson@cardinalhealth.com"
    };

    private readonly string[] _sampleBodies = new[]
    {
        "Hi,\n\nI'm having trouble accessing my account. Could you please help me reset my password?\n\nThanks!",
        "Hello,\n\nMy account has been locked after multiple login attempts. Can you unlock it as soon as possible?\n\nBest regards,",
        "Good morning,\n\nI have a question about the benefits enrollment process. When is the deadline?\n\nThank you,",
        "Hi IT Team,\n\nMy laptop is not connecting to the network. I've tried restarting but the issue persists.\n\nPlease advise.",
        "Hello,\n\nI need access to the Finance shared drive for my new project. Can you grant me permissions?\n\nThanks in advance!",
        "Hi,\n\nI need to update my email signature to reflect my new title. How do I do this?\n\nRegards,",
        "Good afternoon,\n\nI'm unable to connect to the VPN from home. I keep getting an authentication error.\n\nPlease help!",
        "Hello Support,\n\nI need Microsoft Project installed on my laptop for an upcoming project.\n\nCan you assist?",
        "Hi,\n\nThe printer on the 3rd floor is not responding. I've checked the connections and it seems fine.\n\nThanks,",
        "Good morning,\n\nI'd like to book conference room B for next Wednesday at 2 PM. Is it available?\n\nBest,"
    };

    public MockEmailService(
        CaseService caseService,
        AssignmentRulesService rulesService,
        WorkflowDbContext context,
        ILogger logger)
    {
        _caseService = caseService;
        _rulesService = rulesService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Generate fake emails for testing
    /// </summary>
    public async Task<int> GenerateMockEmailsAsync(int count = 5)
    {
        try
        {
            _logger.Information("Generating {Count} mock emails for testing", count);

            var syncLog = new MailboxSyncLog
            {
                SyncStartTime = DateTime.Now,
                Status = "InProgress",
                EmailsFetched = count
            };

            _context.MailboxSyncLogs.Add(syncLog);
            await _context.SaveChangesAsync();

            int processed = 0;

            for (int i = 0; i < count; i++)
            {
                try
                {
                    await CreateMockCaseAsync();
                    processed++;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "Failed to create mock case {Index}", i);
                }

                // Small delay to make received times slightly different
                await Task.Delay(100);
            }

            syncLog.EmailsProcessed = processed;
            syncLog.SyncEndTime = DateTime.Now;
            syncLog.Status = "Completed";
            await _context.SaveChangesAsync();

            _logger.Information("Successfully generated {Processed} mock cases", processed);
            return processed;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to generate mock emails");
            throw;
        }
    }

    private async Task CreateMockCaseAsync()
    {
        // Generate random email data
        var subject = _sampleSubjects[_random.Next(_sampleSubjects.Length)];
        var senderEmail = _sampleSenders[_random.Next(_sampleSenders.Length)];
        var senderName = GetNameFromEmail(senderEmail);
        var body = _sampleBodies[_random.Next(_sampleBodies.Length)];
        var receivedDate = DateTime.Now.AddMinutes(-_random.Next(1, 180)); // Random time in last 3 hours
        var priority = _random.Next(1, 5); // 1-4 priority

        // Create unique email ID
        var emailId = $"mock-{Guid.NewGuid()}";

        // Create case
        var newCase = await _caseService.CreateCaseFromEmailAsync(
            emailId,
            senderEmail,
            senderName,
            subject,
            body,
            $"<html><body><p>{body.Replace("\n", "<br>")}</p></body></html>",
            receivedDate,
            priority);

        if (newCase == null)
        {
            _logger.Warning("Failed to create mock case");
            return;
        }

        // Add initial communication
        await _caseService.AddCommunicationAsync(
            newCase.CaseID,
            "IncomingEmail",
            null,
            senderEmail,
            senderName,
            null,
            null,
            null,
            subject,
            body,
            $"<html><body><p>{body.Replace("\n", "<br>")}</p></body></html>",
            emailId);

        // Evaluate assignment rules
        var recipientTo = "support@cardinalhealth.com";
        var recipientCC = "";

        var (matched, rule) = await _rulesService.EvaluateRulesAsync(
            subject, body, senderEmail, recipientTo, recipientCC);

        if (matched && rule != null)
        {
            // Auto-assign case
            await _caseService.AssignCaseAsync(
                newCase.CaseID,
                rule.AssignToUserID,
                rule.CreatedByUserID,
                $"Auto-assigned by rule: {rule.RuleName}",
                true,
                rule.RuleID);

            _logger.Information("Mock case {CaseNumber} auto-assigned to user {UserId} by rule {RuleName}",
                newCase.CaseNumber, rule.AssignToUserID, rule.RuleName);
        }

        _logger.Information("Created mock case {CaseNumber} from {Sender}", newCase.CaseNumber, senderEmail);
    }

    private string GetNameFromEmail(string email)
    {
        var namePart = email.Split('@')[0];
        var parts = namePart.Split('.');
        
        if (parts.Length >= 2)
        {
            var firstName = char.ToUpper(parts[0][0]) + parts[0].Substring(1);
            var lastName = char.ToUpper(parts[1][0]) + parts[1].Substring(1);
            return $"{firstName} {lastName}";
        }

        return namePart;
    }

    /// <summary>
    /// Clear all mock cases (for testing cleanup)
    /// </summary>
    public async Task<int> ClearMockCasesAsync()
    {
        try
        {
            var mockCases = await _context.Cases
                .Where(c => c.OriginEmailID.StartsWith("mock-"))
                .ToListAsync();

            var count = mockCases.Count;

            foreach (var mockCase in mockCases)
            {
                // Delete related records first
                var communications = await _context.CaseCommunications
                    .Where(cc => cc.CaseID == mockCase.CaseID)
                    .ToListAsync();
                _context.CaseCommunications.RemoveRange(communications);

                var assignments = await _context.CaseAssignmentHistory
                    .Where(ca => ca.CaseID == mockCase.CaseID)
                    .ToListAsync();
                _context.CaseAssignmentHistory.RemoveRange(assignments);

                var statusHistory = await _context.CaseStatusHistory
                    .Where(cs => cs.CaseID == mockCase.CaseID)
                    .ToListAsync();
                _context.CaseStatusHistory.RemoveRange(statusHistory);

                _context.Cases.Remove(mockCase);
            }

            await _context.SaveChangesAsync();

            _logger.Information("Cleared {Count} mock cases", count);
            return count;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to clear mock cases");
            throw;
        }
    }
}
