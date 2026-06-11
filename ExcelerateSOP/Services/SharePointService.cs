using Azure.Identity;
using Azure.Identity;
using ExcelerateSOP.Models;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace ExcelerateSOP.Services;

/// <summary>
/// Provides access to SharePoint document library content via the Microsoft Graph API
/// using app-only authentication with a client secret credential.
/// </summary>
public class SharePointService
{
    private readonly GraphServiceClient _graphClient;
    private readonly string _siteUrl;
    private readonly string? _configuredSiteId;   // Direct site ID — skips URL resolution
    private readonly string _defaultLibraryName;
    private readonly ILogger<SharePointService> _logger;

    public SharePointService(IConfiguration configuration, ILogger<SharePointService> logger)
    {
        _logger = logger;

        var section = configuration.GetSection("SharePoint");

        var tenantId     = section["TenantId"]     ?? throw new InvalidOperationException("SharePoint:TenantId is not configured.");
        var clientId     = section["ClientId"]     ?? throw new InvalidOperationException("SharePoint:ClientId is not configured.");
        var clientSecret = section["ClientSecret"] ?? throw new InvalidOperationException("SharePoint:ClientSecret is not configured.");

        _siteUrl            = section["SiteUrl"]    ?? string.Empty;
        _configuredSiteId   = section["SiteId"];     // Optional direct site ID — e.g. "host,siteGuid,webGuid"
        _defaultLibraryName = section["LibraryName"] ?? "Documents";

        var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
        _graphClient   = new GraphServiceClient(credential);
    }

    // -------------------------------------------------------------------------
    // Public API
    // -------------------------------------------------------------------------

    /// <summary>
    /// Returns all root-level items (files and folders) from the specified SharePoint
    /// document library.
    /// </summary>
    /// <param name="libraryName">
    /// The display name of the document library (drive) to retrieve items from.
    /// Defaults to the value in <c>SharePoint:LibraryName</c> when an empty string is supplied.
    /// </param>
    /// <returns>
    /// A list of <see cref="DocumentItem"/> objects representing the root children of the library.
    /// Returns an empty list when the library is not found or contains no items.
    /// </returns>
    public async Task<List<DocumentItem>> GetDocumentsAsync(string libraryName = "")
    {
        if (string.IsNullOrWhiteSpace(libraryName))
            libraryName = _defaultLibraryName;

        try
        {
            var siteId  = await ResolveSiteIdAsync();
            var driveId = await ResolveDriveIdAsync(siteId, libraryName);
            var result  = new List<DocumentItem>();
            await CollectItemsAsync(driveId, "root", result, depth: 0);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving documents from library '{LibraryName}'.", libraryName);
            return [];
        }
    }

    /// <summary>
    /// Recursively collects all non-folder items up to <paramref name="depth"/> levels deep.
    /// Uses a single expanded request per folder to also retrieve custom list-item fields.
    /// </summary>
    private async Task CollectItemsAsync(
        string driveId, string itemId, List<DocumentItem> result, int depth)
    {
        const int maxDepth = 3;
        if (depth > maxDepth) return;

        var children = await _graphClient
            .Drives[driveId]
            .Items[itemId]
            .Children
            .GetAsync(cfg =>
                cfg.QueryParameters.Expand = ["listItem($expand=fields)"]);

        foreach (var item in children?.Value ?? [])
        {
            if (item.Folder is not null)
                await CollectItemsAsync(driveId, item.Id!, result, depth + 1);
            else
                result.Add(MapDriveItem(item, driveId));
        }
    }

    /// <summary>
    /// <summary>
    /// Searches the configured document library for items matching <paramref name="query"/>.
    /// First tries the Graph drive-level search endpoint; if that returns a service error
    /// (e.g. "General exception" when the search index is not ready), falls back to listing
    /// root children and filtering by name client-side — always reliable.
    /// </summary>
    public async Task<List<DocumentItem>> SearchDocumentsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        var siteId  = await ResolveSiteIdAsync();
        var driveId = await ResolveDriveIdAsync(siteId, _defaultLibraryName);

        // Primary path: drive-level full-text search (index must be ready)
        try
        {
            var results = await _graphClient
                .Drives[driveId]
                .SearchWithQ(query)
                .GetAsync(cfg => cfg.QueryParameters.Top = 50);

            if (results?.Value is { Count: > 0 } hits)
                return hits.Select(i => MapDriveItem(i, driveId)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "Drive search threw for '{Query}' — falling back to full recursive listing.", query);
        }

        // Fallback: load all items recursively and filter by name — always works
        var all = new List<DocumentItem>();
        await CollectItemsAsync(driveId, "root", all, depth: 0);
        var lq  = query.ToLowerInvariant();
        return all.Where(d => d.Name.ToLowerInvariant().Contains(lq)).Take(25).ToList();
    }

    /// <summary>
    /// Calls the Graph <c>/drives/{driveId}/items/{itemId}/preview</c> endpoint and
    /// returns a Microsoft-hosted URL that can be loaded in an &lt;iframe&gt; without
    /// triggering SharePoint's <c>X-Frame-Options: SAMEORIGIN</c> block.
    /// </summary>
    public async Task<string> GetPreviewUrlAsync(string driveId, string itemId)
    {
        try
        {
            var preview = await _graphClient
                .Drives[driveId]
                .Items[itemId]
                .Preview
                .PostAsync(new Microsoft.Graph.Drives.Item.Items.Item.Preview.PreviewPostRequestBody());

            return preview?.GetUrl ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Preview API failed for item {ItemId} drive {DriveId}.", itemId, driveId);
            return string.Empty;
        }
    }

    /// <summary>
    /// Returns the most recently modified items from the default SharePoint document library.
    /// </summary>
    /// <param name="count">The maximum number of items to return. Defaults to 5.</param>
    /// <returns>
    /// A list of <see cref="DocumentItem"/> objects ordered by <see cref="DocumentItem.ModifiedDate"/>
    /// descending. Returns an empty list on error.
    /// </returns>
    public async Task<List<DocumentItem>> GetRecentDocumentsAsync(int count = 5)
    {
        try
        {
            var siteId  = await ResolveSiteIdAsync();
            var driveId = await ResolveDriveIdAsync(siteId, _defaultLibraryName);
            var all     = new List<DocumentItem>();
            await CollectItemsAsync(driveId, "root", all, depth: 0);

            return all
                .OrderByDescending(d => d.ModifiedDate)
                .Take(count)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recent documents (count={Count}).", count);
            return [];
        }
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    /// <summary>
    /// Returns the site ID.  When <c>SharePoint:SiteId</c> is configured it is
    /// returned immediately (no Graph call needed).  Otherwise the ID is resolved
    /// from the configured <c>SharePoint:SiteUrl</c>.
    /// </summary>
    private async Task<string> ResolveSiteIdAsync()
    {
        // Fast path — use the pre-configured site ID directly
        if (!string.IsNullOrWhiteSpace(_configuredSiteId))
        {
            _logger.LogDebug("Using configured SiteId: {SiteId}", _configuredSiteId);
            return _configuredSiteId;
        }

        // Slow path — resolve from SiteUrl via Graph
        if (string.IsNullOrWhiteSpace(_siteUrl))
            throw new InvalidOperationException(
                "Neither SharePoint:SiteId nor SharePoint:SiteUrl is configured.");

        var uri      = new Uri(_siteUrl);
        var hostname = uri.Host;
        var path     = uri.AbsolutePath.TrimEnd('/');

        _logger.LogDebug("Resolving site ID from URL {Url}", _siteUrl);
        var site = await _graphClient.Sites[$"{hostname}:{path}"].GetAsync();

        return site?.Id
            ?? throw new InvalidOperationException(
                $"Could not resolve SharePoint site for URL: {_siteUrl}");
    }

    /// <summary>
    /// Tests the Graph API connection and returns diagnostic information about the
    /// SharePoint site and its available document libraries.
    /// Useful for verifying app-registration permissions without running the full app.
    /// </summary>
    public async Task<object> DiagnoseAsync()
    {
        var result = new Dictionary<string, object>();

        // Step 1 — resolve site
        string siteId;
        try
        {
            siteId = await ResolveSiteIdAsync();
            result["siteStep"] = "OK";
            result["siteId"]   = siteId;
        }
        catch (Exception ex)
        {
            result["siteStep"]  = "FAILED";
            result["siteError"] = ex.Message;
            return result;
        }

        // Step 2 — list drives
        try
        {
            var drives = await _graphClient.Sites[siteId].Drives.GetAsync();
            var names  = drives?.Value?.Select(d => d.Name).ToList() ?? [];
            result["drivesStep"]   = "OK";
            result["driveCount"]   = names.Count;
            result["driveNames"]   = names;
        }
        catch (Exception ex)
        {
            result["drivesStep"]  = "FAILED";
            result["drivesError"] = ex.Message;
            return result;
        }

        // Step 3 — list root items in default library
        try
        {
            var driveId = await ResolveDriveIdAsync(siteId, _defaultLibraryName);
            var items   = await _graphClient.Drives[driveId].Items["root"].Children
                              .GetAsync(cfg => cfg.QueryParameters.Top = 5);

            result["documentsStep"]  = "OK";
            result["sampleDocCount"] = items?.Value?.Count ?? 0;
            result["sampleDocs"]     = items?.Value?
                .Select(i => new { i.Name, i.WebUrl })
                .ToList<object>() ?? [];
        }
        catch (Exception ex)
        {
            result["documentsStep"]  = "FAILED";
            result["documentsError"] = ex.Message;
        }

        return result;
    }

    /// <summary>
    /// Finds the drive (document library) with the given name within the specified site.
    /// </summary>
    private async Task<string> ResolveDriveIdAsync(string siteId, string libraryName)
    {
        var drives = await _graphClient.Sites[siteId].Drives.GetAsync();

        var drive = drives?.Value?
            .FirstOrDefault(d => string.Equals(d.Name, libraryName, StringComparison.OrdinalIgnoreCase));

        return drive?.Id
            ?? throw new InvalidOperationException(
                $"Drive '{libraryName}' was not found in site '{siteId}'. " +
                $"Available drives: {string.Join(", ", drives?.Value?.Select(d => d.Name) ?? [])}");
    }

    /// <summary>Maps a Graph <see cref="DriveItem"/> to a <see cref="DocumentItem"/>.</summary>
    private static DocumentItem MapDriveItem(DriveItem item, string driveId = "")
    {
        var webUrl   = item.WebUrl ?? string.Empty;
        var ext      = Path.GetExtension(item.Name ?? string.Empty).TrimStart('.').ToUpperInvariant();
        var isFolder = item.Folder is not null;
        var fields   = item.ListItem?.Fields?.AdditionalData;

        return new DocumentItem
        {
            Id             = item.Id   ?? string.Empty,
            DriveId        = driveId.Length > 0 ? driveId : (item.ParentReference?.DriveId ?? string.Empty),
            Name           = item.Name ?? string.Empty,
            WebUrl         = webUrl,
            EmbedUrl       = string.Empty,
            Category       = isFolder ? "Folder" : ext,
            CreatedDate    = item.CreatedDateTime?.UtcDateTime,
            ModifiedDate   = item.LastModifiedDateTime?.UtcDateTime,
            CreatedBy      = item.CreatedBy?.User?.DisplayName ?? string.Empty,
            Size           = item.Size,
            Process        = GetField(fields, "Process"),
            SubProcess     = GetField(fields, "Subprocess"),
            LobSegment     = GetField(fields, "LOB_x002F_Segment"),
            DocContentType = GetField(fields, "ContentType"),
            Owner          = GetField(fields, "Owner")
        };
    }

    private static string GetField(IDictionary<string, object>? data, string key)
    {
        if (data?.TryGetValue(key, out var val) == true && val is not null)
            return val.ToString() ?? string.Empty;
        return string.Empty;
    }
}
