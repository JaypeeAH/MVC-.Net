using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Identity.Client;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Abstractions;
using Serilog;
using System.IO;
using System.Net.Http;

namespace WorkflowApplication.Services;

/// <summary>
/// Graph Service using Interactive Browser Authentication
/// Opens Microsoft login page in browser - works with MFA!
/// </summary>
public class GraphServiceInteractive
{
    private GraphServiceClient? _graphClient;
    private string _groupMailboxEmail = string.Empty;
    private readonly ILogger _logger;
    private IPublicClientApplication? _publicClientApp;
    
    // Microsoft Graph PowerShell public client ID (no registration needed!)
    private const string ClientId = "14d82eec-204b-4c2f-b7e8-296a70dab67e";
    
    // Using minimal DELEGATED permissions
    private readonly string[] _scopes = new[] 
    { 
        "https://graph.microsoft.com/Mail.Read",
        "https://graph.microsoft.com/Mail.Send",
        "https://graph.microsoft.com/User.Read"
    };

    public GraphServiceInteractive(ILogger logger)
    {
        _logger = logger;
    }

    public async Task InitializeAsync(string groupMailboxEmail)
    {
        try
        {
            _groupMailboxEmail = groupMailboxEmail;

            // Build the public client application
            _publicClientApp = PublicClientApplicationBuilder
                .Create(ClientId)
                .WithAuthority(AzureCloudInstance.AzurePublic, "common")
                .WithRedirectUri("http://localhost")
                .Build();

            // Try to get accounts from cache
            var accounts = await _publicClientApp.GetAccountsAsync();
            AuthenticationResult? authResult = null;

            if (accounts.Any())
            {
                try
                {
                    // Try silent authentication first
                    authResult = await _publicClientApp
                        .AcquireTokenSilent(_scopes, accounts.FirstOrDefault())
                        .ExecuteAsync();
                    
                    _logger.Information("Silent authentication successful");
                }
                catch (MsalUiRequiredException)
                {
                    _logger.Information("Silent authentication failed, will prompt user");
                }
            }

            // If silent authentication failed, show interactive login
            if (authResult == null)
            {
                authResult = await _publicClientApp
                    .AcquireTokenInteractive(_scopes)
                    .WithPrompt(Microsoft.Identity.Client.Prompt.SelectAccount) // Shows account picker!
                    .WithUseEmbeddedWebView(false) // Use system browser
                    .ExecuteAsync();

                _logger.Information("Interactive authentication successful for {User}", authResult.Account.Username);
            }

            // Create Graph client with custom auth provider
            _graphClient = new GraphServiceClient(new CustomAuthProvider(_publicClientApp, _scopes));

            _logger.Information("Graph Service initialized successfully (Interactive) for mailbox: {Mailbox}", groupMailboxEmail);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to initialize Graph Service with interactive authentication");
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

    // Nested custom authentication provider for Graph SDK
    private class CustomAuthProvider : IAuthenticationProvider
    {
        private readonly IPublicClientApplication _app;
        private readonly string[] _scopes;

        public CustomAuthProvider(IPublicClientApplication app, string[] scopes)
        {
            _app = app;
            _scopes = scopes;
        }

        public async Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            var accounts = await _app.GetAccountsAsync();
            var result = await _app.AcquireTokenSilent(_scopes, accounts.FirstOrDefault())
                .ExecuteAsync(cancellationToken);

            request.Headers.Add("Authorization", $"Bearer {result.AccessToken}");
        }
    }
}
