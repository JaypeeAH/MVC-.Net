using Microsoft.AspNetCore.Mvc;
using TestProject.Web.Models;
using TestProject.Web.Models.Enums;
using TestProject.Web.Services;

namespace TestProject.Web.Controllers;

public class GameController : Controller
{
    private readonly IGameService _gameService;

    public GameController(IGameService gameService)
    {
        _gameService = gameService;
    }

    public IActionResult Index()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return View(gameState);
    }

    public IActionResult Farm()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return View(gameState);
    }

    [HttpPost]
    public IActionResult PlantCrop(string cropType)
    {
        var gameState = _gameService.GetGameState(HttpContext);
        
        if (Enum.TryParse<CropType>(cropType, out var crop))
        {
            if (_gameService.PlantCrop(gameState, crop))
            {
                _gameService.SaveGameState(HttpContext, gameState);
                TempData["Success"] = $"Planted {CropConfig.GetConfig(crop).Name}!";
            }
            else
            {
                TempData["Error"] = "No available farm plots!";
            }
        }

        return RedirectToAction(nameof(Farm));
    }

    [HttpPost]
    public IActionResult HarvestCrop(string cropId)
    {
        var gameState = _gameService.GetGameState(HttpContext);
        
        if (Guid.TryParse(cropId, out var id))
        {
            if (_gameService.HarvestCrop(gameState, id))
            {
                _gameService.SaveGameState(HttpContext, gameState);
                TempData["Success"] = "Crop harvested!";
            }
            else
            {
                TempData["Error"] = "Crop not ready to harvest!";
            }
        }

        return RedirectToAction(nameof(Farm));
    }

    public IActionResult Buildings()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return View(gameState);
    }

    [HttpPost]
    public IActionResult BuildBuilding(string buildingType)
    {
        var gameState = _gameService.GetGameState(HttpContext);
        
        if (Enum.TryParse<BuildingType>(buildingType, out var building))
        {
            if (_gameService.BuildBuilding(gameState, building))
            {
                _gameService.SaveGameState(HttpContext, gameState);
                var config = BuildingConfig.GetConfig(building);
                TempData["Success"] = $"Built {config.Name}!";
            }
            else
            {
                TempData["Error"] = "Cannot build! Check resources and prerequisites.";
            }
        }

        return RedirectToAction(nameof(Buildings));
    }

    public IActionResult Military()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return View(gameState);
    }

    [HttpPost]
    public IActionResult TrainSoldier(string soldierType)
    {
        var gameState = _gameService.GetGameState(HttpContext);
        
        if (Enum.TryParse<SoldierType>(soldierType, out var soldier))
        {
            if (_gameService.TrainSoldier(gameState, soldier))
            {
                _gameService.SaveGameState(HttpContext, gameState);
                var config = SoldierConfig.GetConfig(soldier);
                TempData["Success"] = $"Training {config.Name}!";
            }
            else
            {
                TempData["Error"] = "Cannot train! Check resources and requirements.";
            }
        }

        return RedirectToAction(nameof(Military));
    }

    [HttpPost]
    public IActionResult SetFormation(string formation)
    {
        var gameState = _gameService.GetGameState(HttpContext);
        
        if (Enum.TryParse<DefensiveFormation>(formation, out var formationType))
        {
            gameState.CurrentFormation = formationType;
            _gameService.SaveGameState(HttpContext, gameState);
            TempData["Success"] = $"Formation changed to {formationType}!";
        }

        return RedirectToAction(nameof(Military));
    }

    public IActionResult Research()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return View(gameState);
    }

    [HttpPost]
    public IActionResult StartResearch(string researchType)
    {
        var gameState = _gameService.GetGameState(HttpContext);
        
        if (Enum.TryParse<ResearchType>(researchType, out var research))
        {
            if (_gameService.StartResearch(gameState, research))
            {
                _gameService.SaveGameState(HttpContext, gameState);
                var config = ResearchConfig.GetConfig(research);
                TempData["Success"] = $"Started researching {config.Name}!";
            }
            else
            {
                TempData["Error"] = "Cannot start research! Check resources and prerequisites.";
            }
        }

        return RedirectToAction(nameof(Research));
    }

    public IActionResult Achievements()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return View(gameState);
    }

    public IActionResult Stats()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return View(gameState);
    }

    [HttpPost]
    public IActionResult ResetGame()
    {
        _gameService.ResetGame(HttpContext);
        TempData["Success"] = "Game reset successfully!";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult GetGameState()
    {
        var gameState = _gameService.GetGameState(HttpContext);
        return Json(new
        {
            coins = gameState.Coins,
            wood = gameState.Wood,
            stone = gameState.Stone,
            iron = gameState.Iron,
            food = gameState.Food,
            crops = gameState.Crops.Select(c => new
            {
                id = c.Id,
                type = c.Type.ToString(),
                isReady = c.IsReadyToHarvest(gameState),
                isHarvested = c.IsHarvested
            }),
            soldiers = gameState.Soldiers.Select(s => new
            {
                id = s.Id,
                type = s.Type.ToString(),
                isTraining = s.IsTraining,
                trainingCompletesAt = s.TrainingCompletesAt
            }),
            research = gameState.ActiveResearches.Select(r => new
            {
                type = r.Type.ToString(),
                completesAt = r.CompletesAt,
                isCompleted = r.IsCompleted
            })
        });
    }
}
