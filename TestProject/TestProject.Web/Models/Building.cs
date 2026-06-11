using TestProject.Web.Models.Enums;

namespace TestProject.Web.Models;

public class Building
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public BuildingType Type { get; set; }
    public DateTime BuiltAt { get; set; }
    public int Level { get; set; } = 1;
}

public class BuildingConfig
{
    public BuildingType Type { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int CoinsCost { get; set; }
    public int WoodCost { get; set; }
    public int StoneCost { get; set; }
    public int IronCost { get; set; }
    public string Icon { get; set; } = "";
    public List<BuildingType> Prerequisites { get; set; } = new();

    private static readonly Dictionary<BuildingType, BuildingConfig> _configs = new()
    {
        // Basic Buildings
        { BuildingType.Barn, new BuildingConfig { Type = BuildingType.Barn, Name = "Barn", Description = "Stores harvested crops, +2 farm plots", CoinsCost = 200, WoodCost = 50, Icon = "??" } },
        { BuildingType.Windmill, new BuildingConfig { Type = BuildingType.Windmill, Name = "Windmill", Description = "Reduces crop growing time by 10%", CoinsCost = 500, WoodCost = 100, StoneCost = 20, Icon = "???" } },
        { BuildingType.Marketplace, new BuildingConfig { Type = BuildingType.Marketplace, Name = "Marketplace", Description = "Increases coin earnings by 20%", CoinsCost = 800, WoodCost = 150, StoneCost = 50, Icon = "??" } },
        { BuildingType.Warehouse, new BuildingConfig { Type = BuildingType.Warehouse, Name = "Warehouse", Description = "Increases resource storage by 50%", CoinsCost = 300, WoodCost = 80, Icon = "??" } },
        
        // Military Buildings
        { BuildingType.Barracks, new BuildingConfig { Type = BuildingType.Barracks, Name = "Barracks", Description = "Unlock soldier training system", CoinsCost = 1000, WoodCost = 200, StoneCost = 100, Icon = "??" } },
        { BuildingType.ArcheryRange, new BuildingConfig { Type = BuildingType.ArcheryRange, Name = "Archery Range", Description = "Train archers", CoinsCost = 1500, WoodCost = 150, StoneCost = 80, IronCost = 10, Icon = "??", Prerequisites = new List<BuildingType> { BuildingType.Barracks } } },
        { BuildingType.Fortress, new BuildingConfig { Type = BuildingType.Fortress, Name = "Fortress", Description = "Improves defense against invasions", CoinsCost = 2000, WoodCost = 300, StoneCost = 200, IronCost = 50, Icon = "??", Prerequisites = new List<BuildingType> { BuildingType.Barracks } } },
        { BuildingType.WarAcademy, new BuildingConfig { Type = BuildingType.WarAcademy, Name = "War Academy", Description = "Unlock advanced military tactics", CoinsCost = 3000, WoodCost = 500, StoneCost = 300, IronCost = 100, Icon = "???", Prerequisites = new List<BuildingType> { BuildingType.Barracks, BuildingType.ArcheryRange } } },
        
        // Production Buildings
        { BuildingType.LumberMill, new BuildingConfig { Type = BuildingType.LumberMill, Name = "Lumber Mill", Description = "Produces wood passively (10/hour)", CoinsCost = 400, WoodCost = 50, Icon = "??" } },
        { BuildingType.Quarry, new BuildingConfig { Type = BuildingType.Quarry, Name = "Quarry", Description = "Produces stone passively (5/hour)", CoinsCost = 600, WoodCost = 100, StoneCost = 30, Icon = "??" } },
        { BuildingType.Mine, new BuildingConfig { Type = BuildingType.Mine, Name = "Mine", Description = "Produces iron passively (2/hour)", CoinsCost = 1200, WoodCost = 200, StoneCost = 100, Icon = "??" } },
        
        // Special Buildings
        { BuildingType.ResearchLab, new BuildingConfig { Type = BuildingType.ResearchLab, Name = "Research Lab", Description = "Unlock research tree", CoinsCost = 2500, WoodCost = 400, StoneCost = 250, IronCost = 50, Icon = "??" } },
        { BuildingType.AllianceHall, new BuildingConfig { Type = BuildingType.AllianceHall, Name = "Alliance Hall", Description = "Create or join alliances", CoinsCost = 1800, WoodCost = 300, StoneCost = 150, Icon = "??" } },
        
        // Defensive Structures
        { BuildingType.Wall, new BuildingConfig { Type = BuildingType.Wall, Name = "Wall", Description = "Each level adds +5% defense (max 10)", CoinsCost = 500, WoodCost = 100, StoneCost = 50, Icon = "??" } },
        { BuildingType.Tower, new BuildingConfig { Type = BuildingType.Tower, Name = "Tower", Description = "Each tower adds +10 defense", CoinsCost = 800, WoodCost = 150, StoneCost = 100, Icon = "??" } },
        { BuildingType.TrapSystem, new BuildingConfig { Type = BuildingType.TrapSystem, Name = "Trap System", Description = "One-time use, deals damage to invaders", CoinsCost = 300, WoodCost = 50, StoneCost = 30, Icon = "??" } }
    };

    public static BuildingConfig GetConfig(BuildingType type) => _configs[type];
    public static IEnumerable<BuildingConfig> GetAllConfigs() => _configs.Values;
}
