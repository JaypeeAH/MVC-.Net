namespace ExcelerateSOP.Models;

/// <summary>Represents the body of an inbound chat request from the browser.</summary>
public class ChatRequest
{
    /// <summary>Gets or sets the active Direct Line conversation identifier.</summary>
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>Gets or sets the user's message text.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the watermark from the previous GET activities response.
    /// When supplied, the GET activities call returns only activities newer than
    /// this watermark so the bot reply is always the latest one.
    /// </summary>
    public string? Watermark { get; set; }
}

/// <summary>Identifies a participant in a bot conversation activity.</summary>
public class BotActivityFrom
{
    /// <summary>Gets or sets the participant's identifier.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Gets or sets the participant's role (e.g. <c>"bot"</c>, <c>"user"</c>).</summary>
    public string Role { get; set; } = string.Empty;
}

/// <summary>Represents a single Bot Framework activity (message, typing, etc.).</summary>
public class BotActivity
{
    /// <summary>Gets or sets the activity type (e.g. <c>"message"</c>, <c>"typing"</c>).</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the plain-text content of the activity.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Gets or sets information about who sent this activity.</summary>
    public BotActivityFrom From { get; set; } = new();
}

/// <summary>Wraps the list of activities returned by the Direct Line polling endpoint.</summary>
public class BotActivityResponse
{
    /// <summary>Gets or sets all activities in the response payload.</summary>
    public List<BotActivity> Activities { get; set; } = [];

    /// <summary>
    /// Gets or sets the watermark token used to retrieve only new activities
    /// in subsequent GET requests.
    /// </summary>
    public string? Watermark { get; set; }
}
