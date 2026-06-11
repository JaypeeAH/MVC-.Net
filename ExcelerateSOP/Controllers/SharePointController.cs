using ExcelerateSOP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExcelerateSOP.Controllers;

[ApiController]
[Route("api/sharepoint")]
[Authorize]
public class SharePointController : ControllerBase
{
    private readonly SharePointService _sharePoint;
    private readonly ILogger<SharePointController> _logger;

    public SharePointController(SharePointService sharePoint, ILogger<SharePointController> logger)
    {
        _sharePoint = sharePoint;
        _logger     = logger;
    }

    /// <summary>
    /// Returns a Microsoft-hosted preview URL for a SharePoint file.
    /// The URL comes from the Graph <c>/preview</c> API and can be loaded
    /// in an &lt;iframe&gt; without hitting the SharePoint X-Frame-Options block.
    /// </summary>
    [HttpGet("preview")]
    public async Task<IActionResult> GetPreviewUrl(
        [FromQuery] string driveId,
        [FromQuery] string itemId)
    {
        if (string.IsNullOrWhiteSpace(driveId) || string.IsNullOrWhiteSpace(itemId))
            return BadRequest(new { error = "driveId and itemId are required." });

        var url = await _sharePoint.GetPreviewUrlAsync(driveId, itemId);

        if (string.IsNullOrEmpty(url))
            return StatusCode(502, new { error = "Preview URL could not be obtained from Graph API." });

        return Ok(new { url });
    }

    /// <summary>
    /// Tests the full Graph API ? SharePoint chain and returns diagnostic details.
    /// </summary>
    [HttpGet("diagnose")]
    public async Task<IActionResult> Diagnose()
    {
        try
        {
            var result = await _sharePoint.DiagnoseAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SharePoint diagnose failed.");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Returns documents from the named library.
    /// Example: GET /api/sharepoint/documents?library=General
    /// </summary>
    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments([FromQuery] string library = "")
    {
        try
        {
            var docs = await _sharePoint.GetDocumentsAsync(library);
            return Ok(new { count = docs.Count, documents = docs });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetDocuments failed for library '{Library}'.", library);
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
