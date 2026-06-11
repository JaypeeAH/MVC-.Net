using System.Net.Http.Headers;
using System.Text.Json;
using ExcelerateSOP.Models;
using Microsoft.Agents.CopilotStudio.Client;
using Microsoft.Agents.Core.Models;

namespace ExcelerateSOP.Services;

/// <summary>
/// Wraps the official <see cref="CopilotClient"/> from
/// <c>Microsoft.Agents.CopilotStudio.Client</c> to provide a clean integration
/// layer between the ChipCentral web app and the Copilot Studio agent.
///
/// Authentication uses the OAuth 2.0 client-credentials grant so the server
/// calls the bot on behalf of the application (no user interaction required).
/// </summary>
public class CopilotBotService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<CopilotBotService> _logger;
    private readonly ConnectionSettings _connectionSettings;
    private readonly string _tokenEndpoint;
    private readonly string _clientId;
    private readonly string _clientSecret;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Initialises the service and reads all required values from the
    /// <c>CopilotBot</c> configuration section.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any required configuration key is absent.
    /// </exception>
    public CopilotBotService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<CopilotBotService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger            = logger;

        var section = configuration.GetSection("CopilotBot");

        _tokenEndpoint = section["TokenEndpoint"]
            ?? throw new InvalidOperationException("CopilotBot:TokenEndpoint is not configured.");
        _clientId = section["ClientId"]
            ?? throw new InvalidOperationException("CopilotBot:ClientId is not configured.");
        _clientSecret = section["ClientSecret"]
            ?? throw new InvalidOperationException("CopilotBot:ClientSecret is not configured.");

        // ConnectionSettings(IConfigurationSection) reads EnvironmentId and SchemaName
        // automatically from the matching keys in the config section.
        _connectionSettings = new ConnectionSettings(section);
    }

    // ?? Private helpers ????????????????????????????????????????????????????

    /// <summary>
    /// Creates a fresh <see cref="CopilotClient"/> instance.
    /// A new instance is created per operation because the service is Scoped
    /// and <see cref="CopilotClient"/> is lightweight to instantiate.
    /// </summary>
    private CopilotClient CreateCopilotClient() =>
        new CopilotClient(
            _connectionSettings,
            _httpClientFactory,
            tokenAudience => AcquireTokenAsync(tokenAudience),
            _logger,
            "CopilotBot");

    /// <summary>
    /// Acquires an OAuth 2.0 client-credentials token from Azure AD.
    /// The <paramref name="audience"/> is provided by the SDK and is typically
    /// <c>https://api.powerplatform.com/.default</c>.
    /// </summary>
    private async Task<string> AcquireTokenAsync(string audience)
    {
        var client = _httpClientFactory.CreateClient("CopilotBot");

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"]    = "client_credentials",
            ["client_id"]     = _clientId,
            ["client_secret"] = _clientSecret,
            ["scope"]         = audience
        });

        var response = await client.PostAsync(_tokenEndpoint, form);
        var body     = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Token request failed {Status}: {Body}", (int)response.StatusCode, body);
            throw new InvalidOperationException(
                $"Token request failed HTTP {(int)response.StatusCode}: {body}");
        }

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("access_token").GetString()
               ?? throw new InvalidOperationException("access_token was null in token response.");
    }

    // ?? Public API ?????????????????????????????????????????????????????????

    /// <summary>
    /// Starts a new Copilot Studio conversation.
    /// The SDK emits a <c>conversationUpdate</c> event that triggers the bot's
    /// greeting topic; the greeting activities are drained here.
    /// </summary>
    /// <returns>
    /// The conversation identifier extracted from the first returned activity's
    /// <c>Conversation.Id</c>.
    /// </returns>
    public async Task<string> StartConversationAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Starting Copilot Studio conversation…");

        var copilotClient = CreateCopilotClient();
        string? conversationId = null;

        try
        {
            // emitStartConversationEvent = true triggers the bot greeting topic
            await foreach (var activity in copilotClient
                .StartConversationAsync(emitStartConversationEvent: true, cancellationToken))
            {
                // Capture conversation ID from the first activity
                conversationId ??= activity.Conversation?.Id;

                _logger.LogDebug(
                    "StartConversation activity: type={Type} conversationId={ConvId}",
                    activity.Type, activity.Conversation?.Id);
            }

            if (conversationId is null)
                throw new InvalidOperationException(
                    "Copilot Studio did not return a conversationId in StartConversation.");

            _logger.LogInformation("Conversation started: {ConversationId}", conversationId);
            return conversationId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start Copilot Studio conversation.");
            throw;
        }
    }

    /// <summary>
    /// Sends a user message to an existing conversation and returns the
    /// bot's reply activities.
    /// The SDK streams responses via <see cref="IAsyncEnumerable{T}"/> —
    /// no HTTP polling is required.
    /// </summary>
    /// <param name="conversationId">The active conversation identifier.</param>
    /// <param name="message">The user's plain-text message.</param>
    /// <param name="userId">The identifier of the sending user.</param>
    /// <param name="watermark">Unused — kept for interface compatibility.</param>
    public async Task<BotActivityResponse> SendMessageAsync(
        string conversationId,
        string message,
        string userId,
        string? watermark = null)
    {
        _logger.LogDebug(
            "Sending message to conversation {ConvId}: {Message}", conversationId, message);

        var copilotClient = CreateCopilotClient();
        var botActivities = new List<BotActivity>();

        try
        {
            // AskQuestionAsync returns an IAsyncEnumerable of the bot's response activities.
            // All activities in the enumerable are from the bot — no filtering by role needed.
            await foreach (var activity in copilotClient
                .AskQuestionAsync(message, conversationId, CancellationToken.None))
            {
                _logger.LogDebug(
                    "Received activity: type={Type} from={From} text={Text}",
                    activity.Type, activity.From?.Id, activity.Text);

                // Collect message activities; ignore typing indicators etc.
                if (string.Equals(activity.Type, ActivityTypes.Message,
                        StringComparison.OrdinalIgnoreCase))
                {
                    botActivities.Add(new BotActivity
                    {
                        Type = activity.Type,
                        Text = activity.Text ?? string.Empty,
                        From = new BotActivityFrom
                        {
                            Id   = activity.From?.Id   ?? string.Empty,
                            Role = activity.From?.Role ?? "bot"
                        }
                    });
                }
            }

            return new BotActivityResponse { Activities = botActivities };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to send message to conversation {ConversationId}.", conversationId);
            throw;
        }
    }
}
