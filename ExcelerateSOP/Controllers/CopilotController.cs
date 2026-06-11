using ExcelerateSOP.Models;
using ExcelerateSOP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExcelerateSOP.Controllers;

/// <summary>API controller that proxies requests between the browser chat widget and the Copilot Studio bot.</summary>
[ApiController]
[Route("api/copilot")]
[Authorize]
public class CopilotController : ControllerBase
{
    private readonly CopilotBotService _bot;
    private readonly ILogger<CopilotController> _logger;

    /// <summary>Initialises a new instance of <see cref="CopilotController"/>.</summary>
    public CopilotController(CopilotBotService bot, ILogger<CopilotController> logger)
    {
        _bot    = bot;
        _logger = logger;
    }

    /// <summary>
    /// Starts a new Direct Line conversation and returns the conversation identifier
    /// so the client can track the session.
    /// </summary>
    /// <returns>A JSON object containing <c>conversationId</c>.</returns>
    [HttpPost("start")]
    public async Task<IActionResult> StartConversation()
    {
        try
        {
            var conversationId = await _bot.StartConversationAsync();
            return Ok(new { conversationId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting bot conversation.");
            return StatusCode(502, new { error = "Unable to start a bot conversation. Please try again." });
        }
    }

    /// <summary>
    /// Forwards a user message to the bot and returns any bot reply activities.
    /// </summary>
    /// <param name="request">The chat request containing the conversation ID and message text.</param>
    /// <returns>
    /// A JSON object with a <c>reply</c> string containing the first bot message activity,
    /// or an empty string when the bot returns no message activity.
    /// </returns>
    [HttpPost("message")]
    public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ConversationId) ||
            string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "ConversationId and Message are required." });
        }

        try
        {
            var userId   = User.Identity?.Name ?? "anonymous";
            var response = await _bot.SendMessageAsync(
                request.ConversationId,
                request.Message,
                userId,
                request.Watermark);

            // Use LastOrDefault so multi-turn conversations always return the newest reply.
            var reply = response.Activities
                .Where(a => string.Equals(a.Type, "message", StringComparison.OrdinalIgnoreCase)
                         && string.Equals(a.From?.Role, "bot", StringComparison.OrdinalIgnoreCase)
                         && !string.IsNullOrWhiteSpace(a.Text))
                .Select(a => a.Text)
                .LastOrDefault() ?? string.Empty;

            return Ok(new { reply, watermark = response.Watermark });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to bot (conversation {Id}).", request.ConversationId);
            return StatusCode(502, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Diagnostic endpoint — tests the token and conversation start in isolation
    /// and returns the exact error so connection problems can be identified.
    /// Only available in Development or to authenticated users.
    /// </summary>
    [HttpGet("diagnose")]
    public async Task<IActionResult> Diagnose()
    {
        var result = new Dictionary<string, object>();

        try
        {
            var convId = await _bot.StartConversationAsync();
            result["tokenStep"]        = "OK - Token acquired";
            result["conversationStep"] = "OK - Conversation started";
            result["conversationId"]   = convId;
        }
        catch (Exception ex)
        {
            var msg = ex.Message;
            if (msg.Contains("Token request failed") || msg.Contains("access_token"))
            {
                result["tokenStep"]  = "FAILED";
                result["tokenError"] = msg;
            }
            else
            {
                result["tokenStep"]         = "OK (error occurred after token)";
                result["conversationStep"]  = "FAILED";
                result["conversationError"] = msg;
            }
        }

        return Ok(result);
    }
}
