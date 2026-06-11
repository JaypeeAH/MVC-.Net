using System.Text.Json;
using TestProject.Web.Models;
using TestProject.Web.Models.Enums;

namespace TestProject.Web.Services;

public interface IGameService
{
    GameState GetGameState(HttpContext context);
    void SaveGameState(HttpContext context, GameState gameState);
    void ResetGame(HttpContext context);
    
    // Farming
    bool PlantCrop(GameState gameState, CropType cropType);
    bool HarvestCrop(GameState gameState, Guid cropId);
    void ProcessPassiveProduction(GameState gameState);
    
    // Buildings
    bool CanBuildBuilding(GameState gameState, BuildingType buildingType);
    bool BuildBuilding(GameState gameState, BuildingType buildingType);
    
    // Military
    bool CanTrainSoldier(GameState gameState, SoldierType soldierType);
    bool TrainSoldier(GameState gameState, SoldierType soldierType);
    void UpdateSoldierTraining(GameState gameState);
    
    // Research
    bool CanStartResearch(GameState gameState, ResearchType researchType);
    bool StartResearch(GameState gameState, ResearchType researchType);
    void UpdateResearch(GameState gameState);
    
    // Achievements
    void CheckAndUnlockAchievements(GameState gameState);
    
    // Combat
    InvasionResult SimulateInvasion(GameState attacker, GameState defender, int soldierCount);
}

public class GameService : IGameService
{
    private const string SessionKey = "GameState";

    public GameState GetGameState(HttpContext context)
    {
        var sessionData = context.Session.GetString(SessionKey);
        if (string.IsNullOrEmpty(sessionData))
        {
            var newGame = new GameState();
            SaveGameState(context, newGame);
            return newGame;
        }

        var gameState = JsonSerializer.Deserialize<GameState>(sessionData);
        if (gameState == null)
        {
            var newGame = new GameState();
            SaveGameState(context, newGame);
            return newGame;
        }

        // Update passive production and timers
        ProcessPassiveProduction(gameState);
        UpdateSoldierTraining(gameState);
        UpdateResearch(gameState);
        gameState.LastLoginAt = DateTime.UtcNow;
        SaveGameState(context, gameState);

        return gameState;
    }

    public void SaveGameState(HttpContext context, GameState gameState)
    {
        var json = JsonSerializer.Serialize(gameState);
        context.Session.SetString(SessionKey, json);
    }

    public void ResetGame(HttpContext context)
    {
        context.Session.Remove(SessionKey);
    }

    public bool PlantCrop(GameState gameState, CropType cropType)
    {
        if (gameState.GetAvailableFarmPlots() <= 0)
            return false;

        var config = CropConfig.GetConfig(cropType);
        
        // For now, planting is free (could add seed costs later)
        var crop = new Crop
        {
            Type = cropType,
            PlantedAt = DateTime.UtcNow,
            IsHarvested = false,
            PlotIndex = gameState.Crops.Count
        };

        gameState.Crops.Add(crop);
        return true;
    }

    public bool HarvestCrop(GameState gameState, Guid cropId)
    {
        var crop = gameState.Crops.FirstOrDefault(c => c.Id == cropId && !c.IsHarvested);
        if (crop == null || !crop.IsReadyToHarvest(gameState))
            return false;

        var config = CropConfig.GetConfig(crop.Type);
        var coinsEarned = config.CoinsEarned;

        // Apply marketplace bonus
        if (gameState.Buildings.Any(b => b.Type == BuildingType.Marketplace))
            coinsEarned = (int)(coinsEarned * 1.20);

        // Apply advanced farming bonus
        if (gameState.CompletedResearch.Contains(ResearchType.AdvancedFarming))
            coinsEarned = (int)(coinsEarned * 1.10);

        gameState.Coins += coinsEarned;
        gameState.TotalCoinsEarned += coinsEarned;
        gameState.TotalHarvests++;
        crop.IsHarvested = true;

        // Generate food from crops
        gameState.AddResources(food: 5);

        CheckAndUnlockAchievements(gameState);
        return true;
    }

    public void ProcessPassiveProduction(GameState gameState)
    {
        var now = DateTime.UtcNow;
        var hoursSinceLastLogin = (now - gameState.LastLoginAt).TotalHours;

        if (hoursSinceLastLogin < 0.016) // Less than ~1 minute
            return;

        // Lumber Mill production
        var lumberMills = gameState.Buildings.Count(b => b.Type == BuildingType.LumberMill);
        var woodProduced = (int)(lumberMills * 10 * hoursSinceLastLogin);
        
        // Quarry production
        var quarries = gameState.Buildings.Count(b => b.Type == BuildingType.Quarry);
        var stoneProduced = (int)(quarries * 5 * hoursSinceLastLogin);
        
        // Mine production
        var mines = gameState.Buildings.Count(b => b.Type == BuildingType.Mine);
        var ironProduced = (int)(mines * 2 * hoursSinceLastLogin);

        // Apply Industrial Revolution bonus
        if (gameState.CompletedResearch.Contains(ResearchType.IndustrialRevolution))
        {
            woodProduced *= 2;
            stoneProduced *= 2;
            ironProduced *= 2;
        }

        gameState.AddResources(wood: woodProduced, stone: stoneProduced, iron: ironProduced);

        // Consume food for soldiers (1 food per soldier per hour)
        var foodConsumed = (int)(gameState.Soldiers.Count * hoursSinceLastLogin);
        gameState.Food = Math.Max(0, gameState.Food - foodConsumed);
    }

    public bool CanBuildBuilding(GameState gameState, BuildingType buildingType)
    {
        var config = BuildingConfig.GetConfig(buildingType);

        // Check prerequisites
        foreach (var prereq in config.Prerequisites)
        {
            if (!gameState.Buildings.Any(b => b.Type == prereq))
                return false;
        }

        // Check resources
        var coinsCost = config.CoinsCost;
        var woodCost = config.WoodCost;
        var stoneCost = config.StoneCost;
        var ironCost = config.IronCost;

        // Apply mathematics research bonus
        if (gameState.CompletedResearch.Contains(ResearchType.Mathematics))
        {
            coinsCost = (int)(coinsCost * 0.85);
        }

        return gameState.CanAfford(coinsCost, woodCost, stoneCost, ironCost);
    }

    public bool BuildBuilding(GameState gameState, BuildingType buildingType)
    {
        if (!CanBuildBuilding(gameState, buildingType))
            return false;

        var config = BuildingConfig.GetConfig(buildingType);
        var coinsCost = config.CoinsCost;

        // Apply mathematics research bonus
        if (gameState.CompletedResearch.Contains(ResearchType.Mathematics))
            coinsCost = (int)(coinsCost * 0.85);

        gameState.SpendResources(coinsCost, config.WoodCost, config.StoneCost, config.IronCost);

        var building = new Building
        {
            Type = buildingType,
            BuiltAt = DateTime.UtcNow
        };

        gameState.Buildings.Add(building);
        gameState.TotalBuildingsConstructed++;

        // Update dependent values
        gameState.UpdateMaxFarmPlots();
        gameState.UpdateStorageLimits();

        CheckAndUnlockAchievements(gameState);
        return true;
    }

    public bool CanTrainSoldier(GameState gameState, SoldierType soldierType)
    {
        var config = SoldierConfig.GetConfig(soldierType);

        // Check if required building exists
        if (config.RequiredBuilding.HasValue && 
            !gameState.Buildings.Any(b => b.Type == config.RequiredBuilding.Value))
            return false;

        return gameState.CanAfford(config.CoinsCost, config.WoodCost, 0, config.IronCost, config.FoodCost);
    }

    public bool TrainSoldier(GameState gameState, SoldierType soldierType)
    {
        if (!CanTrainSoldier(gameState, soldierType))
            return false;

        var config = SoldierConfig.GetConfig(soldierType);
        gameState.SpendResources(config.CoinsCost, config.WoodCost, 0, config.IronCost, config.FoodCost);

        var trainingTime = config.TrainingTimeSeconds;

        // Apply military training research bonus
        if (gameState.CompletedResearch.Contains(ResearchType.MilitaryTraining))
            trainingTime = (int)(trainingTime * 0.90);

        var soldier = new Soldier
        {
            Type = soldierType,
            IsTraining = true,
            TrainingCompletesAt = DateTime.UtcNow.AddSeconds(trainingTime)
        };

        gameState.Soldiers.Add(soldier);
        CheckAndUnlockAchievements(gameState);
        return true;
    }

    public void UpdateSoldierTraining(GameState gameState)
    {
        var now = DateTime.UtcNow;
        foreach (var soldier in gameState.Soldiers.Where(s => s.IsTraining))
        {
            if (soldier.TrainingCompletesAt.HasValue && now >= soldier.TrainingCompletesAt.Value)
            {
                soldier.IsTraining = false;
                soldier.TrainedAt = now;
                soldier.TrainingCompletesAt = null;
                gameState.TotalSoldiersTrained++;
            }
        }
    }

    public bool CanStartResearch(GameState gameState, ResearchType researchType)
    {
        // Check if already researched
        if (gameState.CompletedResearch.Contains(researchType))
            return false;

        // Check if already researching
        if (gameState.ActiveResearches.Any(r => r.Type == researchType && !r.IsCompleted))
            return false;

        // Check if research lab exists
        if (!gameState.Buildings.Any(b => b.Type == BuildingType.ResearchLab))
            return false;

        var config = ResearchConfig.GetConfig(researchType);

        // Check prerequisites
        foreach (var prereq in config.Prerequisites)
        {
            if (!gameState.CompletedResearch.Contains(prereq))
                return false;
        }

        // Check resources
        var coinsCost = config.CoinsCost;
        var woodCost = config.WoodCost;
        var stoneCost = config.StoneCost;
        var ironCost = config.IronCost;

        // Apply mathematics research bonus
        if (gameState.CompletedResearch.Contains(ResearchType.Mathematics))
        {
            coinsCost = (int)(coinsCost * 0.85);
            woodCost = (int)(woodCost * 0.85);
            stoneCost = (int)(stoneCost * 0.85);
            ironCost = (int)(ironCost * 0.85);
        }

        return gameState.CanAfford(coinsCost, woodCost, stoneCost, ironCost);
    }

    public bool StartResearch(GameState gameState, ResearchType researchType)
    {
        if (!CanStartResearch(gameState, researchType))
            return false;

        var config = ResearchConfig.GetConfig(researchType);
        var coinsCost = config.CoinsCost;
        var woodCost = config.WoodCost;
        var stoneCost = config.StoneCost;
        var ironCost = config.IronCost;

        // Apply mathematics research bonus
        if (gameState.CompletedResearch.Contains(ResearchType.Mathematics))
        {
            coinsCost = (int)(coinsCost * 0.85);
            woodCost = (int)(woodCost * 0.85);
            stoneCost = (int)(stoneCost * 0.85);
            ironCost = (int)(ironCost * 0.85);
        }

        gameState.SpendResources(coinsCost, woodCost, stoneCost, ironCost);

        var research = new Research
        {
            Type = researchType,
            StartedAt = DateTime.UtcNow,
            CompletesAt = DateTime.UtcNow.AddSeconds(config.ResearchTimeSeconds),
            IsCompleted = false
        };

        gameState.ActiveResearches.Add(research);
        return true;
    }

    public void UpdateResearch(GameState gameState)
    {
        var now = DateTime.UtcNow;
        foreach (var research in gameState.ActiveResearches.Where(r => !r.IsCompleted))
        {
            if (research.CompletesAt.HasValue && now >= research.CompletesAt.Value)
            {
                research.IsCompleted = true;
                gameState.CompletedResearch.Add(research.Type);
                CheckAndUnlockAchievements(gameState);
            }
        }
    }

    public void CheckAndUnlockAchievements(GameState gameState)
    {
        // First Harvest
        if (gameState.TotalHarvests >= 1 && !gameState.Achievements.Any(a => a.Type == AchievementType.FirstHarvest))
        {
            UnlockAchievement(gameState, AchievementType.FirstHarvest);
        }

        // Green Thumb
        if (gameState.TotalHarvests >= 100 && !gameState.Achievements.Any(a => a.Type == AchievementType.GreenThumb))
        {
            UnlockAchievement(gameState, AchievementType.GreenThumb);
            gameState.UpdateMaxFarmPlots(); // Add bonus farm plot
        }

        // Master Farmer
        if (gameState.TotalHarvests >= 1000 && !gameState.Achievements.Any(a => a.Type == AchievementType.MasterFarmer))
        {
            UnlockAchievement(gameState, AchievementType.MasterFarmer);
        }

        // Builder
        if (gameState.TotalBuildingsConstructed >= 5 && !gameState.Achievements.Any(a => a.Type == AchievementType.Builder))
        {
            UnlockAchievement(gameState, AchievementType.Builder);
        }

        // Architect
        if (gameState.TotalBuildingsConstructed >= 20 && !gameState.Achievements.Any(a => a.Type == AchievementType.Architect))
        {
            UnlockAchievement(gameState, AchievementType.Architect);
        }

        // General
        if (gameState.TotalSoldiersTrained >= 100 && !gameState.Achievements.Any(a => a.Type == AchievementType.General))
        {
            UnlockAchievement(gameState, AchievementType.General);
        }

        // First Blood
        if (gameState.InvasionsWon >= 1 && !gameState.Achievements.Any(a => a.Type == AchievementType.FirstBlood))
        {
            UnlockAchievement(gameState, AchievementType.FirstBlood);
        }

        // Defender
        if (gameState.DefensesSuccessful >= 10 && !gameState.Achievements.Any(a => a.Type == AchievementType.Defender))
        {
            UnlockAchievement(gameState, AchievementType.Defender);
        }

        // Conqueror
        if (gameState.InvasionsWon >= 100 && !gameState.Achievements.Any(a => a.Type == AchievementType.Conqueror))
        {
            UnlockAchievement(gameState, AchievementType.Conqueror);
        }

        // Wealthy
        if (gameState.Coins >= 10000 && !gameState.Achievements.Any(a => a.Type == AchievementType.Wealthy))
        {
            UnlockAchievement(gameState, AchievementType.Wealthy);
        }

        // Tycoon
        if (gameState.Coins >= 100000 && !gameState.Achievements.Any(a => a.Type == AchievementType.Tycoon))
        {
            UnlockAchievement(gameState, AchievementType.Tycoon);
        }

        // Researcher
        if (gameState.CompletedResearch.Count >= 5 && !gameState.Achievements.Any(a => a.Type == AchievementType.Researcher))
        {
            UnlockAchievement(gameState, AchievementType.Researcher);
        }

        // Scholar
        if (gameState.CompletedResearch.Count >= 18 && !gameState.Achievements.Any(a => a.Type == AchievementType.Scholar))
        {
            UnlockAchievement(gameState, AchievementType.Scholar);
        }
    }

    private void UnlockAchievement(GameState gameState, AchievementType type)
    {
        var config = AchievementConfig.GetConfig(type);
        var achievement = new Achievement
        {
            Type = type,
            IsUnlocked = true,
            UnlockedAt = DateTime.UtcNow
        };

        gameState.Achievements.Add(achievement);
        gameState.Coins += config.CoinsReward;
    }

    public InvasionResult SimulateInvasion(GameState attacker, GameState defender, int soldierCount)
    {
        if (defender.IsUnderProtection())
        {
            return new InvasionResult
            {
                Success = false,
                Message = "Target is under protection shield"
            };
        }

        if (!attacker.CanInvade())
        {
            return new InvasionResult
            {
                Success = false,
                Message = "Still in cooldown period"
            };
        }

        var attackerPower = attacker.GetTotalAttackPower() * soldierCount / Math.Max(1, attacker.Soldiers.Count);
        var defenderPower = defender.GetTotalDefensePower();

        var result = new InvasionResult();

        if (attackerPower > defenderPower)
        {
            // Attacker wins
            result.Success = true;
            var stealPercentage = 0.15 + (Random.Shared.NextDouble() * 0.15); // 15-30%
            
            // Adjust for resource protection formation
            if (defender.CurrentFormation == DefensiveFormation.ResourceProtection)
                stealPercentage *= 0.7; // Hide 30%

            result.CoinsStolen = (int)(defender.Coins * stealPercentage);
            result.WoodStolen = (int)(defender.Wood * stealPercentage);
            result.StoneStolen = (int)(defender.Stone * stealPercentage);
            result.IronStolen = (int)(defender.Iron * stealPercentage);
            result.FoodStolen = (int)(defender.Food * stealPercentage);

            // Calculate losses
            result.AttackerLosses = (int)(soldierCount * 0.1); // 10% casualty
            result.DefenderLosses = (int)(defender.Soldiers.Count * 0.25); // 25% casualty

            result.Message = "Victory! You've plundered enemy resources!";
            
            attacker.InvasionsWon++;
            defender.InvasionsLost++;
        }
        else
        {
            // Defender wins
            result.Success = false;
            result.AttackerLosses = (int)(soldierCount * 0.4); // 40% casualty on failed invasion
            result.DefenderLosses = (int)(defender.Soldiers.Count * 0.1); // 10% casualty
            
            // Ambush formation bonus
            if (defender.CurrentFormation == DefensiveFormation.AmbushFormation)
            {
                result.AttackerLosses = (int)(result.AttackerLosses * 1.3);
            }

            result.Message = "Defeat! Your invasion was repelled!";
            
            attacker.InvasionsLost++;
            defender.DefensesSuccessful++;
        }

        attacker.LastInvasionAt = DateTime.UtcNow;
        return result;
    }
}

public class InvasionResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public int CoinsStolen { get; set; }
    public int WoodStolen { get; set; }
    public int StoneStolen { get; set; }
    public int IronStolen { get; set; }
    public int FoodStolen { get; set; }
    public int AttackerLosses { get; set; }
    public int DefenderLosses { get; set; }
}
