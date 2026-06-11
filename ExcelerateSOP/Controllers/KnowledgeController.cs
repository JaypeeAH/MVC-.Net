using ExcelerateSOP.Models;
using ExcelerateSOP.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExcelerateSOP.Controllers;

public class KnowledgeController : Controller
{
    private readonly SharePointService _sharePoint;
    private readonly IConfiguration _config;
    private readonly ILogger<KnowledgeController> _logger;

    public KnowledgeController(
        SharePointService sharePoint,
        IConfiguration config,
        ILogger<KnowledgeController> logger)
    {
        _sharePoint = sharePoint;
        _config     = config;
        _logger     = logger;
    }

    public async Task<IActionResult> Index(string? q = null)
    {
        // Always target the "Knowledge" document library in SharePoint
        var library = "Knowledge";

        ViewData["PageTitle"]    = "Knowledge Hub";
        ViewData["PageSubtitle"] = "SOPs, runbooks, how-to guides, and technical documentation.";
        ViewData["Library"]      = library;
        ViewData["SearchQuery"]  = q?.Trim() ?? string.Empty;

        // Always load all documents; client-side JS handles search and filtering
        var documents = await _sharePoint.GetDocumentsAsync(library);
        return View(documents);
    }

    // Keep POST Search for direct form submits — redirects to Index with query param
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Search(string query)
        => RedirectToAction(nameof(Index), new { q = query?.Trim() });
}
