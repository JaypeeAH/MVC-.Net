using Microsoft.EntityFrameworkCore;
using WorkflowApplication.Data;
using WorkflowApplication.Models;
using Serilog;

namespace WorkflowApplication.Services;

public class CaseService
{
    private readonly WorkflowDbContext _context;
    private readonly ILogger _logger;

    public CaseService(WorkflowDbContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Case>> GetUnassignedCasesAsync(int pageNumber = 1, int pageSize = 50)
    {
        try
        {
            return await _context.Cases
                .Where(c => c.AssignedToUserID == null)
                .OrderBy(c => c.Priority)
                .ThenByDescending(c => c.ReceivedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(c => c.AssignedToUser)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get unassigned cases");
            return new List<Case>();
        }
    }

    public async Task<List<Case>> GetCasesByUserAsync(int userId, string? statusFilter = null)
    {
        try
        {
            var query = _context.Cases
                .Where(c => c.AssignedToUserID == userId);

            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                query = query.Where(c => c.Status == statusFilter);
            }

            return await query
                .OrderBy(c => c.Priority)
                .ThenByDescending(c => c.ReceivedDate)
                .Include(c => c.AssignedToUser)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get cases for user {UserId}", userId);
            return new List<Case>();
        }
    }

    public async Task<Case?> GetCaseByIdAsync(int caseId)
    {
        try
        {
            return await _context.Cases
                .Include(c => c.AssignedToUser)
                .Include(c => c.Attachments)
                .Include(c => c.Communications)
                    .ThenInclude(cc => cc.Attachments)
                .Include(c => c.Communications)
                    .ThenInclude(cc => cc.FromUser)
                .Include(c => c.AssignmentHistory)
                    .ThenInclude(ah => ah.NewAssignedUser)
                .Include(c => c.StatusHistory)
                    .ThenInclude(sh => sh.ChangedByUser)
                .FirstOrDefaultAsync(c => c.CaseID == caseId);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to get case {CaseId}", caseId);
            return null;
        }
    }

    public async Task<Case?> CreateCaseFromEmailAsync(string originEmailId, string senderEmail, string? senderName,
        string subject, string? bodyPlainText, string? bodyHtml, DateTime receivedDate, int priority = 2)
    {
        try
        {
            // Check if case already exists
            var existingCase = await _context.Cases
                .FirstOrDefaultAsync(c => c.OriginEmailID == originEmailId);

            if (existingCase != null)
            {
                _logger.Warning("Case already exists for email {EmailId}", originEmailId);
                return existingCase;
            }

            // Generate case number
            var caseNumber = await GenerateCaseNumberAsync();

            var newCase = new Case
            {
                OriginEmailID = originEmailId,
                CaseNumber = caseNumber,
                SenderEmail = senderEmail,
                SenderName = senderName,
                Subject = subject,
                BodyPlainText = bodyPlainText,
                BodyHTML = bodyHtml,
                ReceivedDate = receivedDate,
                Priority = priority,
                Status = "New",
                CreatedDate = DateTime.Now,
                LastModifiedDate = DateTime.Now
            };

            _context.Cases.Add(newCase);
            await _context.SaveChangesAsync();

            _logger.Information("Created case {CaseNumber} from email {EmailId}", caseNumber, originEmailId);
            return newCase;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to create case from email {EmailId}", originEmailId);
            return null;
        }
    }

    public async Task<bool> AssignCaseAsync(int caseId, int assignToUserId, int assignedByUserId, string? reason = null, bool isAutoAssignment = false, int? ruleId = null)
    {
        try
        {
            var caseItem = await _context.Cases.FindAsync(caseId);
            if (caseItem == null)
            {
                _logger.Warning("Case {CaseId} not found", caseId);
                return false;
            }

            var previousUserId = caseItem.AssignedToUserID;

            caseItem.AssignedToUserID = assignToUserId;
            caseItem.Status = "Assigned";
            caseItem.LastModifiedDate = DateTime.Now;
            caseItem.IsAutoAssigned = isAutoAssignment;
            caseItem.AutoAssignedByRuleID = ruleId;

            // Create assignment history
            var assignmentHistory = new CaseAssignmentHistory
            {
                CaseID = caseId,
                PreviousAssignedUserID = previousUserId,
                NewAssignedUserID = assignToUserId,
                AssignedByUserID = assignedByUserId,
                AssignmentDate = DateTime.Now,
                Reason = reason,
                IsAutoAssignment = isAutoAssignment,
                RuleID = ruleId
            };

            _context.CaseAssignmentHistory.Add(assignmentHistory);

            // Create status history
            var statusHistory = new CaseStatusHistory
            {
                CaseID = caseId,
                PreviousStatus = "New",
                NewStatus = "Assigned",
                ChangedByUserID = assignedByUserId,
                ChangedDate = DateTime.Now,
                Reason = reason
            };

            _context.CaseStatusHistory.Add(statusHistory);

            await _context.SaveChangesAsync();

            _logger.Information("Case {CaseId} assigned to user {UserId}", caseId, assignToUserId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to assign case {CaseId}", caseId);
            return false;
        }
    }

    public async Task<bool> UpdateCaseStatusAsync(int caseId, string newStatus, int changedByUserId, string? reason = null)
    {
        try
        {
            var caseItem = await _context.Cases.FindAsync(caseId);
            if (caseItem == null)
            {
                _logger.Warning("Case {CaseId} not found", caseId);
                return false;
            }

            var previousStatus = caseItem.Status;
            caseItem.Status = newStatus;
            caseItem.LastModifiedDate = DateTime.Now;

            if (newStatus == "Closed" || newStatus == "Resolved")
            {
                caseItem.ClosedDate = DateTime.Now;
            }

            // Create status history
            var statusHistory = new CaseStatusHistory
            {
                CaseID = caseId,
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                ChangedByUserID = changedByUserId,
                ChangedDate = DateTime.Now,
                Reason = reason
            };

            _context.CaseStatusHistory.Add(statusHistory);

            await _context.SaveChangesAsync();

            _logger.Information("Case {CaseId} status changed from {PreviousStatus} to {NewStatus}", caseId, previousStatus, newStatus);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to update case {CaseId} status", caseId);
            return false;
        }
    }

    public async Task<CaseCommunication?> AddCommunicationAsync(int caseId, string messageType, int? fromUserId,
        string? fromEmail, string? fromName, string? toEmail, string? toCC, string? toBCC, string? subject,
        string? bodyPlainText, string? bodyHtml, string? originalGraphEmailId = null)
    {
        try
        {
            var communication = new CaseCommunication
            {
                CaseID = caseId,
                MessageType = messageType,
                FromUserID = fromUserId,
                FromEmail = fromEmail,
                FromName = fromName,
                ToEmail = toEmail,
                ToCC = toCC,
                ToBCC = toBCC,
                Subject = subject,
                BodyPlainText = bodyPlainText,
                BodyHTML = bodyHtml,
                OriginalGraphEmailID = originalGraphEmailId,
                SentDate = DateTime.Now,
                CreatedDate = DateTime.Now
            };

            _context.CaseCommunications.Add(communication);

            // Update case last modified date
            var caseItem = await _context.Cases.FindAsync(caseId);
            if (caseItem != null)
            {
                caseItem.LastModifiedDate = DateTime.Now;
                if (messageType == "UserResponse" && caseItem.Status == "Assigned")
                {
                    caseItem.Status = "InProgress";
                }
            }

            await _context.SaveChangesAsync();

            _logger.Information("Added communication to case {CaseId}", caseId);
            return communication;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to add communication to case {CaseId}", caseId);
            return null;
        }
    }

    public async Task<List<Case>> SearchCasesAsync(string? keyword, string? senderEmail, DateTime? fromDate, 
        DateTime? toDate, string? status, int? assignedToUserId)
    {
        try
        {
            var query = _context.Cases.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(c => c.Subject.Contains(keyword) || 
                                        c.BodyPlainText!.Contains(keyword) ||
                                        c.CaseNumber.Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(senderEmail))
            {
                query = query.Where(c => c.SenderEmail.Contains(senderEmail));
            }

            if (fromDate.HasValue)
            {
                query = query.Where(c => c.ReceivedDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(c => c.ReceivedDate <= toDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(c => c.Status == status);
            }

            if (assignedToUserId.HasValue)
            {
                query = query.Where(c => c.AssignedToUserID == assignedToUserId.Value);
            }

            return await query
                .Include(c => c.AssignedToUser)
                .OrderByDescending(c => c.ReceivedDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to search cases");
            return new List<Case>();
        }
    }

    private async Task<string> GenerateCaseNumberAsync()
    {
        var today = DateTime.Today;
        var prefix = $"CASE-{today:yyyy-MM}";

        var lastCase = await _context.Cases
            .Where(c => c.CaseNumber.StartsWith(prefix))
            .OrderByDescending(c => c.CaseNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastCase != null && lastCase.CaseNumber.Length > prefix.Length + 1)
        {
            var numberPart = lastCase.CaseNumber.Substring(prefix.Length + 1);
            if (int.TryParse(numberPart, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"{prefix}-{nextNumber:D5}";
    }
}
