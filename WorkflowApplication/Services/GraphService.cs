using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using System.IO;
using Serilog;

namespace WorkflowApplication.Services;

public class GraphService
{
    private GraphServiceClient? _graphClient;
    private string _groupMailboxEmail = string.Empty;
    private readonly ILogger _logger;

    public GraphService(ILogger logger)
    {
        _logger = logger;
    }

    public void Initialize(string tenantId, string clientId, string clientSecret, string groupMailboxEmail)
    {
        try
        {
            var clientSecretCredential = new ClientSecretCredential(
                tenantId, clientId, clientSecret);

            _graphClient = new GraphServiceClient(clientSecretCredential);
            _groupMailboxEmail = groupMailboxEmail;

            _logger.Information("Graph Service initialized successfully for mailbox: {Mailbox}", groupMailboxEmail);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to initialize Graph Service");
            throw;
        }
    }

    public async Task<List<Message>> GetRecentEmailsAsync(int maxResults = 50)
    {
        if (_graphClient == null)
            throw new InvalidOperationException("Graph client not initialized");

        try
        {
            var messages = await _graphClient.Users[_groupMailboxEmail]
                .Messages
                .GetAsync(requestConfiguration =>
                {
                    requestConfiguration.QueryParameters.Top = maxResults;
                    requestConfiguration.QueryParameters.Orderby = new[] { "receivedDateTime DESC" };
                    requestConfiguration.QueryParameters.Filter = "isRead eq false";
                });

            return messages?.Value?.ToList() ?? new List<Message>();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to fetch emails from Graph API");
            throw;
        }
    }

    public async Task<Message?> GetEmailByIdAsync(string emailId)
    {
        if (_graphClient == null)
            throw new InvalidOperationException("Graph client not initialized");

        try
        {
            return await _graphClient.Users[_groupMailboxEmail]
                .Messages[emailId]
                .GetAsync();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to fetch email {EmailId}", emailId);
            return null;
        }
    }

    public async Task<byte[]?> GetAttachmentContentAsync(string emailId, string attachmentId)
    {
        if (_graphClient == null)
            throw new InvalidOperationException("Graph client not initialized");

        try
        {
            var attachment = await _graphClient.Users[_groupMailboxEmail]
                .Messages[emailId]
                .Attachments[attachmentId]
                .GetAsync();

            if (attachment is FileAttachment fileAttachment)
            {
                return fileAttachment.ContentBytes;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to fetch attachment {AttachmentId}", attachmentId);
            return null;
        }
    }

    public async Task<bool> SendEmailAsync(string to, string? cc, string? bcc, string subject, 
        string bodyHtml, List<(string fileName, byte[] content, string contentType)>? attachments = null)
    {
        if (_graphClient == null)
            throw new InvalidOperationException("Graph client not initialized");

        try
        {
            var message = new Message
            {
                Subject = subject,
                Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = bodyHtml
                },
                ToRecipients = ParseEmailAddresses(to),
                CcRecipients = string.IsNullOrWhiteSpace(cc) ? null : ParseEmailAddresses(cc),
                BccRecipients = string.IsNullOrWhiteSpace(bcc) ? null : ParseEmailAddresses(bcc)
            };

            // Add attachments if any
            if (attachments != null && attachments.Any())
            {
                message.Attachments = new List<Attachment>();
                foreach (var (fileName, content, contentType) in attachments)
                {
                    message.Attachments.Add(new FileAttachment
                    {
                        Name = fileName,
                        ContentBytes = content,
                        ContentType = contentType
                    });
                }
            }

            await _graphClient.Users[_groupMailboxEmail]
                .SendMail
                .PostAsync(new Microsoft.Graph.Users.Item.SendMail.SendMailPostRequestBody
                {
                    Message = message,
                    SaveToSentItems = true
                });

            _logger.Information("Email sent successfully to {To}", to);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to send email");
            return false;
        }
    }

    public async Task<bool> ReplyToEmailAsync(string emailId, string bodyHtml, bool replyAll = false, 
        List<(string fileName, byte[] content, string contentType)>? attachments = null)
    {
        if (_graphClient == null)
            throw new InvalidOperationException("Graph client not initialized");

        try
        {
            var message = new Message
            {
                Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = bodyHtml
                }
            };

            if (attachments != null && attachments.Any())
            {
                message.Attachments = new List<Attachment>();
                foreach (var (fileName, content, contentType) in attachments)
                {
                    message.Attachments.Add(new FileAttachment
                    {
                        Name = fileName,
                        ContentBytes = content,
                        ContentType = contentType
                    });
                }
            }

            if (replyAll)
            {
                await _graphClient.Users[_groupMailboxEmail]
                    .Messages[emailId]
                    .ReplyAll
                    .PostAsync(new Microsoft.Graph.Users.Item.Messages.Item.ReplyAll.ReplyAllPostRequestBody
                    {
                        Message = message
                    });
            }
            else
            {
                await _graphClient.Users[_groupMailboxEmail]
                    .Messages[emailId]
                    .Reply
                    .PostAsync(new Microsoft.Graph.Users.Item.Messages.Item.Reply.ReplyPostRequestBody
                    {
                        Message = message
                    });
            }

            _logger.Information("Reply sent successfully for email {EmailId}", emailId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to reply to email {EmailId}", emailId);
            return false;
        }
    }

    public async Task MarkAsReadAsync(string emailId)
    {
        if (_graphClient == null)
            throw new InvalidOperationException("Graph client not initialized");

        try
        {
            var message = new Message
            {
                IsRead = true
            };

            await _graphClient.Users[_groupMailboxEmail]
                .Messages[emailId]
                .PatchAsync(message);

            _logger.Information("Email {EmailId} marked as read", emailId);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to mark email {EmailId} as read", emailId);
        }
    }

    private List<Recipient> ParseEmailAddresses(string emailList)
    {
        var recipients = new List<Recipient>();
        var emails = emailList.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var email in emails)
        {
            var trimmedEmail = email.Trim();
            if (!string.IsNullOrWhiteSpace(trimmedEmail))
            {
                recipients.Add(new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = trimmedEmail
                    }
                });
            }
        }

        return recipients;
    }
}
