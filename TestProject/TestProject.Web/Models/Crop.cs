using TestProject.Web.Models.Enums;

namespace TestProject.Web.Models;

public class Crop
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public CropType Type { get; set; }
    public DateTime PlantedAt { get; set; }
    public bool IsHarvested { get; set; }
    public int PlotIndex { get; set; }

    public bool IsReadyToHarvest(GameState gameState)
    {
        var config = CropConfig.GetConfig(Type);
        var growthTime = config.GrowthTimeSeconds;
        
        // Apply windmill bonus if player has it
        if (gameState.Buildings.Any(b => b.Type == BuildingType.Windmill))
        {
            growthTime = (int)(growthTime * 0.9); // 10% reduction
        }
        
        // Apply irrigation research bonus
        if (gameState.CompletedResearch.Contains(ResearchType.IrrigationSystems))
        {
            growthTime = (int)(growthTime * 0.85); // 15% reduction
        }
        
        return DateTime.UtcNow >= PlantedAt.AddSeconds(growthTime);
    }
}

public class CropConfig
{
    public CropType Type { get; set; }
    public int GrowthTimeSeconds { get; set; }
    public int CoinsEarned { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public bool IsSeasonalEvent { get; set; }

    private static readonly Dictionary<CropType, CropConfig> _configs = new()
    {
        { CropType.Wheat, new CropConfig { Type = CropType.Wheat, GrowthTimeSeconds = 30, CoinsEarned = 10, Name = "Wheat", Icon = "??" } },
        { CropType.Corn, new CropConfig { Type = CropType.Corn, GrowthTimeSeconds = 60, CoinsEarned = 25, Name = "Corn", Icon = "??" } },
        { CropType.Tomatoes, new CropConfig { Type = CropType.Tomatoes, GrowthTimeSeconds = 120, CoinsEarned = 50, Name = "Tomatoes", Icon = "??" } },
        { CropType.Pumpkins, new CropConfig { Type = CropType.Pumpkins, GrowthTimeSeconds = 300, CoinsEarned = 150, Name = "Pumpkins", Icon = "??" } },
        { CropType.MagicBerries, new CropConfig { Type = CropType.MagicBerries, GrowthTimeSeconds = 600, CoinsEarned = 500, Name = "Magic Berries", Icon = "??" } },
        { CropType.CherryBlossoms, new CropConfig { Type = CropType.CherryBlossoms, GrowthTimeSeconds = 180, CoinsEarned = 200, Name = "Cherry Blossoms", Icon = "??", IsSeasonalEvent = true } },
        { CropType.GoldenWheat, new CropConfig { Type = CropType.GoldenWheat, GrowthTimeSeconds = 120, CoinsEarned = 20, Name = "Golden Wheat", Icon = "?", IsSeasonalEvent = true } },
        { CropType.GiantPumpkins, new CropConfig { Type = CropType.GiantPumpkins, GrowthTimeSeconds = 480, CoinsEarned = 800, Name = "Giant Pumpkins", Icon = "??", IsSeasonalEvent = true } },
        { CropType.FrostBerries, new CropConfig { Type = CropType.FrostBerries, GrowthTimeSeconds = 360, CoinsEarned = 600, Name = "Frost Berries", Icon = "??", IsSeasonalEvent = true } }
    };

    public static CropConfig GetConfig(CropType type) => _configs[type];
    public static IEnumerable<CropConfig> GetAllConfigs() => _configs.Values;
    public static IEnumerable<CropConfig> GetAvailableCrops(bool includeSeasonalEvents = false)
    {
        return includeSeasonalEvents 
            ? _configs.Values 
            : _configs.Values.Where(c => !c.IsSeasonalEvent);
    }
}
