using Microsoft.EntityFrameworkCore;
using Microsoft.Graph.Models;
using WorkflowApplication.Data;
using WorkflowApplication.Models;
using Serilog;
using System.IO;

namespace WorkflowApplication.Services;

public class EmailSyncServiceInteractive
{
    private readonly GraphServiceInteractive _graphService;
    private readonly CaseService _caseService;
    private readonly AssignmentRulesService _rulesService;
    private readonly WorkflowDbContext _context;
    private readonly ILogger _logger;
    private readonly string _attachmentsPath;
    private System.Threading.Timer? _syncTimer;
    private bool _isSyncing = false;
    private bool _isInitialized = false;

    public EmailSyncServiceInteractive(
        GraphServiceInteractive graphService,
        CaseService caseService,
        AssignmentRulesService rulesService,
        WorkflowDbContext context,
        ILogger logger,
        string attachmentsPath)
    {
        _graphService = graphService;
        _caseService = caseService;
        _rulesService = rulesService;
        _context = context;
        _logger = logger;
        _attachmentsPath = attachmentsPath;

        Directory.CreateDirectory(_attachmentsPath);
    }

    public void StartAutoSync(int intervalMinutes)
    {
        _logger.Information("Starting auto-sync with interval {Interval} minutes", intervalMinutes);
        
        var interval = TimeSpan.FromMinutes(intervalMinutes);
        _syncTimer = new System.Threading.Timer(
            async _ => await SyncEmailsAsync(),
            null,
            TimeSpan.Zero,
            interval);
    }

    public void StopAutoSync()
    {
        _syncTimer?.Dispose();
        _logger.Information("Auto-sync stopped");
    }

    public async Task SyncEmailsAsync()
    {
        if (_isSyncing)
        {
            _logger.Warning("Sync already in progress, skipping");
            return;
        }

        // Graph service should already be initialized at app startup
        // Mark as initialized to prevent re-initialization
        _isInitialized = true;

        _isSyncing = true;
        var syncLog = new MailboxSyncLog
        {
            SyncStartTime = DateTime.Now,
            Status = "InProgress"
        };

        try
        {
            _context.MailboxSyncLogs.Add(syncLog);
            await _context.SaveChangesAsync();

            _logger.Information("Starting email sync");

            var emails = await _graphService.GetRecentEmailsAsync(50);
            syncLog.EmailsFetched = emails.Count;

            int processed = 0;
            foreach (var email in emails)
            {
                try
                {
                    await ProcessEmailAsync(email);
                    processed++;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "Failed to process email {EmailId}", email.Id);
                }
            }

            syncLog.EmailsProcessed = processed;
            syncLog.SyncEndTime = DateTime.Now;
            syncLog.Status = "Completed";

            _logger.Information("Email sync completed. Fetched: {Fetched}, Processed: {Processed}", 
                emails.Count, processed);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Email sync failed");
            syncLog.SyncEndTime = DateTime.Now;
            syncLog.Status = "Failed";
            syncLog.ErrorMessage = ex.Message;
        }
        finally
        {
            await _context.SaveChangesAsync();
            _isSyncing = false;
        }
    }

    private async Task ProcessEmailAsync(Message email)
    {
        if (string.IsNullOrEmpty(email.Id))
            return;

        // Check if case already exists
        var existingCase = await _context.Cases
            .FirstOrDefaultAsync(c => c.OriginEmailID == email.Id);

        if (existingCase != null)
        {
            _logger.Debug("Case already exists for email {EmailId}", email.Id);
            return;
        }

        // Extract email details
        var senderEmail = email.From?.EmailAddress?.Address ?? "unknown@unknown.com";
        var senderName = email.From?.EmailAddress?.Name;
        var subject = email.Subject ?? "(No Subject)";
        var bodyPlainText = email.Body?.ContentType == BodyType.Text ? email.Body?.Content : null;
        var bodyHtml = email.Body?.ContentType == BodyType.Html ? email.Body?.Content : null;
        var receivedDate = email.ReceivedDateTime?.DateTime ?? DateTime.Now;

        // Determine priority based on importance
        int priority = email.Importance switch
        {
            Importance.High => 1,
            Importance.Low => 4,
            _ => 2
        };

        // Create case
        var newCase = await _caseService.CreateCaseFromEmailAsync(
            email.Id, senderEmail, senderName, subject, bodyPlainText, bodyHtml, receivedDate, priority);

        if (newCase == null)
        {
            _logger.Warning("Failed to create case for email {EmailId}", email.Id);
            return;
        }

        // Process attachments
        if (email.HasAttachments == true && email.Attachments != null)
        {
            await ProcessAttachmentsAsync(email.Id, newCase.CaseID, email.Attachments);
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
            bodyPlainText,
            bodyHtml,
            email.Id);

        // Evaluate assignment rules
        var recipientTo = string.Join(";", email.ToRecipients?.Select(r => r.EmailAddress?.Address ?? "") ?? Array.Empty<string>());
        var recipientCC = string.Join(";", email.CcRecipients?.Select(r => r.EmailAddress?.Address ?? "") ?? Array.Empty<string>());

        var (matched, rule) = await _rulesService.EvaluateRulesAsync(
            subject, bodyPlainText ?? bodyHtml ?? "", senderEmail, recipientTo, recipientCC);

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

            _logger.Information("Case {CaseNumber} auto-assigned to user {UserId} by rule {RuleName}",
                newCase.CaseNumber, rule.AssignToUserID, rule.RuleName);
        }

        // Mark email as read in Graph
        await _graphService.MarkAsReadAsync(email.Id);

        _logger.Information("Processed email {EmailId} into case {CaseNumber}", email.Id, newCase.CaseNumber);
    }

    private async Task ProcessAttachmentsAsync(string emailId, int caseId, IEnumerable<Attachment> attachments)
    {
        foreach (var attachment in attachments)
        {
            try
            {
                if (attachment is FileAttachment fileAttachment && fileAttachment.Id != null)
                {
                    // Download attachment content
                    var content = await _graphService.GetAttachmentContentAsync(emailId, fileAttachment.Id);
                    if (content == null || content.Length == 0)
                        continue;

                    // Generate unique file name
                    var fileName = fileAttachment.Name ?? $"attachment_{Guid.NewGuid()}";
                    var safeFileName = Path.GetFileName(fileName);
                    var storagePath = Path.Combine(_attachmentsPath, $"{caseId}_{Guid.NewGuid()}_{safeFileName}");

                    // Save file
                    await File.WriteAllBytesAsync(storagePath, content);

                    // Save to database
                    var emailAttachment = new EmailAttachment
                    {
                        CaseID = caseId,
                        FileName = fileName,
                        FileSize = content.Length,
                        ContentType = fileAttachment.ContentType,
                        StoragePath = storagePath,
                        GraphAttachmentID = fileAttachment.Id,
                        CreatedDate = DateTime.Now
                    };

                    _context.EmailAttachments.Add(emailAttachment);

                    _logger.Information("Saved attachment {FileName} for case {CaseId}", fileName, caseId);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to process attachment for email {EmailId}", emailId);
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<MailboxSyncLog?> GetLastSyncLogAsync()
    {
        try
        {
            return await _context.MailboxSyncLogs
                .OrderByDescending(log => log.SyncStartTime)
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get last sync log");
            return null;
        }
    }

    public async Task<List<MailboxSyncLog>> GetRecentSyncLogsAsync(int count = 10)
    {
        try
        {
            return await _context.MailboxSyncLogs
                .OrderByDescending(log => log.SyncStartTime)
                .Take(count)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get recent sync logs");
            return new List<MailboxSyncLog>();
        }
    }
}
