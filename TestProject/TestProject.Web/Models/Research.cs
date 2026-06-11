using TestProject.Web.Models.Enums;

namespace TestProject.Web.Models;

public class Research
{
    public ResearchType Type { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletesAt { get; set; }
    public bool IsCompleted { get; set; }
}

public class ResearchConfig
{
    public ResearchType Type { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int CoinsCost { get; set; }
    public int WoodCost { get; set; }
    public int StoneCost { get; set; }
    public int IronCost { get; set; }
    public int ResearchTimeSeconds { get; set; }
    public string Branch { get; set; } = "";
    public List<ResearchType> Prerequisites { get; set; } = new();

    private static readonly Dictionary<ResearchType, ResearchConfig> _configs = new()
    {
        // Agriculture Branch
        { ResearchType.AdvancedFarming, new ResearchConfig { 
            Type = ResearchType.AdvancedFarming, 
            Name = "Advanced Farming", 
            Description = "+10% crop yield", 
            CoinsCost = 500, 
            WoodCost = 100, 
            ResearchTimeSeconds = 300,
            Branch = "Agriculture"
        }},
        { ResearchType.IrrigationSystems, new ResearchConfig { 
            Type = ResearchType.IrrigationSystems, 
            Name = "Irrigation Systems", 
            Description = "-15% crop growth time", 
            CoinsCost = 1000, 
            WoodCost = 200, 
            StoneCost = 50, 
            ResearchTimeSeconds = 600,
            Branch = "Agriculture",
            Prerequisites = new List<ResearchType> { ResearchType.AdvancedFarming }
        }},
        { ResearchType.GMOCrops, new ResearchConfig { 
            Type = ResearchType.GMOCrops, 
            Name = "GMO Crops", 
            Description = "Unlock premium crops", 
            CoinsCost = 2000, 
            IronCost = 100, 
            ResearchTimeSeconds = 900,
            Branch = "Agriculture",
            Prerequisites = new List<ResearchType> { ResearchType.IrrigationSystems }
        }},
        { ResearchType.AutomatedHarvesting, new ResearchConfig { 
            Type = ResearchType.AutomatedHarvesting, 
            Name = "Automated Harvesting", 
            Description = "Auto-harvest when ready", 
            CoinsCost = 3000, 
            IronCost = 200, 
            ResearchTimeSeconds = 1200,
            Branch = "Agriculture",
            Prerequisites = new List<ResearchType> { ResearchType.GMOCrops }
        }},
        
        // Military Branch
        { ResearchType.MilitaryTraining, new ResearchConfig { 
            Type = ResearchType.MilitaryTraining, 
            Name = "Military Training", 
            Description = "-10% soldier training time", 
            CoinsCost = 800, 
            ResearchTimeSeconds = 400,
            Branch = "Military"
        }},
        { ResearchType.WeaponForging, new ResearchConfig { 
            Type = ResearchType.WeaponForging, 
            Name = "Weapon Forging", 
            Description = "+15% soldier attack", 
            CoinsCost = 1500, 
            IronCost = 100, 
            ResearchTimeSeconds = 600,
            Branch = "Military",
            Prerequisites = new List<ResearchType> { ResearchType.MilitaryTraining }
        }},
        { ResearchType.ArmorCrafting, new ResearchConfig { 
            Type = ResearchType.ArmorCrafting, 
            Name = "Armor Crafting", 
            Description = "+15% soldier defense", 
            CoinsCost = 1500, 
            IronCost = 80, 
            ResearchTimeSeconds = 600,
            Branch = "Military",
            Prerequisites = new List<ResearchType> { ResearchType.MilitaryTraining }
        }},
        { ResearchType.AdvancedTactics, new ResearchConfig { 
            Type = ResearchType.AdvancedTactics, 
            Name = "Advanced Tactics", 
            Description = "Unlock special formations", 
            CoinsCost = 2500, 
            IronCost = 150, 
            ResearchTimeSeconds = 900,
            Branch = "Military",
            Prerequisites = new List<ResearchType> { ResearchType.WeaponForging, ResearchType.ArmorCrafting }
        }},
        { ResearchType.SiegeWarfare, new ResearchConfig { 
            Type = ResearchType.SiegeWarfare, 
            Name = "Siege Warfare", 
            Description = "+25% damage to enemy buildings", 
            CoinsCost = 3500, 
            IronCost = 200, 
            ResearchTimeSeconds = 1200,
            Branch = "Military",
            Prerequisites = new List<ResearchType> { ResearchType.AdvancedTactics }
        }},
        
        // Economy Branch
        { ResearchType.TradeRoutes, new ResearchConfig { 
            Type = ResearchType.TradeRoutes, 
            Name = "Trade Routes", 
            Description = "-10% marketplace fees", 
            CoinsCost = 600, 
            ResearchTimeSeconds = 300,
            Branch = "Economy"
        }},
        { ResearchType.ResourceManagement, new ResearchConfig { 
            Type = ResearchType.ResourceManagement, 
            Name = "Resource Management", 
            Description = "+20% storage capacity", 
            CoinsCost = 1000, 
            ResearchTimeSeconds = 500,
            Branch = "Economy",
            Prerequisites = new List<ResearchType> { ResearchType.TradeRoutes }
        }},
        { ResearchType.BankingSystem, new ResearchConfig { 
            Type = ResearchType.BankingSystem, 
            Name = "Banking System", 
            Description = "Generate 1% interest on coins daily", 
            CoinsCost = 1800, 
            ResearchTimeSeconds = 700,
            Branch = "Economy",
            Prerequisites = new List<ResearchType> { ResearchType.ResourceManagement }
        }},
        { ResearchType.IndustrialRevolution, new ResearchConfig { 
            Type = ResearchType.IndustrialRevolution, 
            Name = "Industrial Revolution", 
            Description = "Production buildings 2x faster", 
            CoinsCost = 3000, 
            StoneCost = 200, 
            IronCost = 100, 
            ResearchTimeSeconds = 1500,
            Branch = "Economy",
            Prerequisites = new List<ResearchType> { ResearchType.BankingSystem }
        }},
        
        // Technology Branch
        { ResearchType.Engineering, new ResearchConfig { 
            Type = ResearchType.Engineering, 
            Name = "Engineering", 
            Description = "-20% building construction time", 
            CoinsCost = 1200, 
            StoneCost = 150, 
            ResearchTimeSeconds = 600,
            Branch = "Technology"
        }},
        { ResearchType.Mathematics, new ResearchConfig { 
            Type = ResearchType.Mathematics, 
            Name = "Mathematics", 
            Description = "-15% all research costs", 
            CoinsCost = 1500, 
            ResearchTimeSeconds = 700,
            Branch = "Technology",
            Prerequisites = new List<ResearchType> { ResearchType.Engineering }
        }},
        { ResearchType.Architecture, new ResearchConfig { 
            Type = ResearchType.Architecture, 
            Name = "Architecture", 
            Description = "Unlock advanced buildings", 
            CoinsCost = 2000, 
            StoneCost = 200, 
            ResearchTimeSeconds = 900,
            Branch = "Technology",
            Prerequisites = new List<ResearchType> { ResearchType.Engineering }
        }},
        { ResearchType.Metallurgy, new ResearchConfig { 
            Type = ResearchType.Metallurgy, 
            Name = "Metallurgy", 
            Description = "More efficient iron usage", 
            CoinsCost = 2500, 
            IronCost = 150, 
            ResearchTimeSeconds = 1200,
            Branch = "Technology",
            Prerequisites = new List<ResearchType> { ResearchType.Mathematics, ResearchType.Architecture }
        }}
    };

    public static ResearchConfig GetConfig(ResearchType type) => _configs[type];
    public static IEnumerable<ResearchConfig> GetAllConfigs() => _configs.Values;
}
