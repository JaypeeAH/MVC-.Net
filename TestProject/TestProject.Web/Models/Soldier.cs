using TestProject.Web.Models.Enums;

namespace TestProject.Web.Models;

public class Soldier
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public SoldierType Type { get; set; }
    public DateTime TrainedAt { get; set; }
    public bool IsTraining { get; set; }
    public DateTime? TrainingCompletesAt { get; set; }
}

public class SoldierConfig
{
    public SoldierType Type { get; set; }
    public string Name { get; set; } = "";
    public int CoinsCost { get; set; }
    public int FoodCost { get; set; }
    public int WoodCost { get; set; }
    public int IronCost { get; set; }
    public int TrainingTimeSeconds { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public string Icon { get; set; } = "";
    public BuildingType? RequiredBuilding { get; set; }

    private static readonly Dictionary<SoldierType, SoldierConfig> _configs = new()
    {
        { SoldierType.BasicSoldier, new SoldierConfig { 
            Type = SoldierType.BasicSoldier, 
            Name = "Basic Soldier", 
            CoinsCost = 100, 
            FoodCost = 20, 
            TrainingTimeSeconds = 60, 
            Attack = 10, 
            Defense = 5, 
            Icon = "???",
            RequiredBuilding = BuildingType.Barracks
        }},
        { SoldierType.Archer, new SoldierConfig { 
            Type = SoldierType.Archer, 
            Name = "Archer", 
            CoinsCost = 200, 
            FoodCost = 30, 
            WoodCost = 10, 
            TrainingTimeSeconds = 120, 
            Attack = 15, 
            Defense = 8, 
            Icon = "??",
            RequiredBuilding = BuildingType.ArcheryRange
        }},
        { SoldierType.Knight, new SoldierConfig { 
            Type = SoldierType.Knight, 
            Name = "Knight", 
            CoinsCost = 500, 
            FoodCost = 50, 
            IronCost = 5, 
            TrainingTimeSeconds = 300, 
            Attack = 30, 
            Defense = 20, 
            Icon = "??",
            RequiredBuilding = BuildingType.Barracks
        }},
        { SoldierType.SiegeEngine, new SoldierConfig { 
            Type = SoldierType.SiegeEngine, 
            Name = "Siege Engine", 
            CoinsCost = 1000, 
            WoodCost = 100, 
            IronCost = 50, 
            TrainingTimeSeconds = 600, 
            Attack = 50, 
            Defense = 10, 
            Icon = "??",
            RequiredBuilding = BuildingType.WarAcademy
        }}
    };

    public static SoldierConfig GetConfig(SoldierType type) => _configs[type];
    public static IEnumerable<SoldierConfig> GetAllConfigs() => _configs.Values;
}
