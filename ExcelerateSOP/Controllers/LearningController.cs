using ExcelerateSOP.Models;
using ExcelerateSOP.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExcelerateSOP.Controllers;

public class LearningController : Controller
{
    private readonly SharePointService _sharePoint;
    private readonly IConfiguration _config;
    private readonly ILogger<LearningController> _logger;

    public LearningController(
        SharePointService sharePoint,
        IConfiguration config,
        ILogger<LearningController> logger)
    {
        _sharePoint = sharePoint;
        _config     = config;
        _logger     = logger;
    }

    public async Task<IActionResult> Index()
    {
        var library = _config["SharePoint:DocumentLibraries:Learning"] ?? "Learning";

        ViewData["PageTitle"]    = "Learning";
        ViewData["PageSubtitle"] = "Training materials, certification guides, and onboarding resources.";
        ViewData["Library"]      = library;
        ViewData["SearchQuery"]  = string.Empty;

        var documents = await _sharePoint.GetDocumentsAsync(library);
        return View(documents);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(string query)
    {
        ViewData["PageTitle"]    = "Learning";
        ViewData["PageSubtitle"] = "Training materials, certification guides, and onboarding resources.";
        ViewData["Library"]      = _config["SharePoint:DocumentLibraries:Learning"] ?? "Learning";
        ViewData["SearchQuery"]  = query?.Trim() ?? string.Empty;

        List<DocumentItem> results = string.IsNullOrWhiteSpace(query)
            ? await _sharePoint.GetDocumentsAsync(ViewData["Library"]!.ToString()!)
            : await _sharePoint.SearchDocumentsAsync(query.Trim());

        return View("Index", results);
    }
}
