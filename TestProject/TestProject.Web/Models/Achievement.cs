using TestProject.Web.Models.Enums;

namespace TestProject.Web.Models;

public class Achievement
{
    public AchievementType Type { get; set; }
    public DateTime UnlockedAt { get; set; }
    public bool IsUnlocked { get; set; }
}

public class AchievementConfig
{
    public AchievementType Type { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";
    public int CoinsReward { get; set; }
    public string Category { get; set; } = "";

    private static readonly Dictionary<AchievementType, AchievementConfig> _configs = new()
    {
        // Farming
        { AchievementType.FirstHarvest, new AchievementConfig { Type = AchievementType.FirstHarvest, Name = "First Harvest", Description = "Harvest your first crop", Icon = "??", CoinsReward = 50, Category = "Farming" }},
        { AchievementType.GreenThumb, new AchievementConfig { Type = AchievementType.GreenThumb, Name = "Green Thumb", Description = "Harvest 100 crops", Icon = "??", CoinsReward = 500, Category = "Farming" }},
        { AchievementType.MasterFarmer, new AchievementConfig { Type = AchievementType.MasterFarmer, Name = "Master Farmer", Description = "Harvest 1,000 crops", Icon = "??", CoinsReward = 2000, Category = "Farming" }},
        { AchievementType.CropCollector, new AchievementConfig { Type = AchievementType.CropCollector, Name = "Crop Collector", Description = "Harvest every type of crop", Icon = "??", CoinsReward = 1000, Category = "Farming" }},
        { AchievementType.SpeedFarmer, new AchievementConfig { Type = AchievementType.SpeedFarmer, Name = "Speed Farmer", Description = "Harvest 20 crops in 5 minutes", Icon = "?", CoinsReward = 300, Category = "Farming" }},
        
        // Building
        { AchievementType.Builder, new AchievementConfig { Type = AchievementType.Builder, Name = "Builder", Description = "Construct 5 buildings", Icon = "???", CoinsReward = 300, Category = "Building" }},
        { AchievementType.Architect, new AchievementConfig { Type = AchievementType.Architect, Name = "Architect", Description = "Construct 20 buildings", Icon = "??", CoinsReward = 1500, Category = "Building" }},
        { AchievementType.EmpireCreator, new AchievementConfig { Type = AchievementType.EmpireCreator, Name = "Empire Creator", Description = "Own all building types", Icon = "??", CoinsReward = 5000, Category = "Building" }},
        
        // Military
        { AchievementType.FirstBlood, new AchievementConfig { Type = AchievementType.FirstBlood, Name = "First Blood", Description = "Win your first invasion", Icon = "??", CoinsReward = 200, Category = "Military" }},
        { AchievementType.Defender, new AchievementConfig { Type = AchievementType.Defender, Name = "Defender", Description = "Successfully defend against 10 invasions", Icon = "???", CoinsReward = 800, Category = "Military" }},
        { AchievementType.Conqueror, new AchievementConfig { Type = AchievementType.Conqueror, Name = "Conqueror", Description = "Win 100 invasions", Icon = "??", CoinsReward = 5000, Category = "Military" }},
        { AchievementType.General, new AchievementConfig { Type = AchievementType.General, Name = "General", Description = "Train 100 soldiers", Icon = "???", CoinsReward = 2000, Category = "Military" }},
        
        // Social
        { AchievementType.Friendly, new AchievementConfig { Type = AchievementType.Friendly, Name = "Friendly", Description = "Add 5 friends", Icon = "??", CoinsReward = 300, Category = "Social" }},
        { AchievementType.AllianceMember, new AchievementConfig { Type = AchievementType.AllianceMember, Name = "Alliance Member", Description = "Join an alliance", Icon = "??", CoinsReward = 500, Category = "Social" }},
        { AchievementType.SocialButterfly, new AchievementConfig { Type = AchievementType.SocialButterfly, Name = "Social Butterfly", Description = "Trade with 20 different players", Icon = "??", CoinsReward = 1000, Category = "Social" }},
        { AchievementType.Generous, new AchievementConfig { Type = AchievementType.Generous, Name = "Generous", Description = "Send 50 gifts to friends", Icon = "??", CoinsReward = 800, Category = "Social" }},
        
        // Economic
        { AchievementType.Wealthy, new AchievementConfig { Type = AchievementType.Wealthy, Name = "Wealthy", Description = "Accumulate 10,000 coins", Icon = "??", CoinsReward = 1000, Category = "Economic" }},
        { AchievementType.Tycoon, new AchievementConfig { Type = AchievementType.Tycoon, Name = "Tycoon", Description = "Accumulate 100,000 coins", Icon = "??", CoinsReward = 10000, Category = "Economic" }},
        { AchievementType.Trader, new AchievementConfig { Type = AchievementType.Trader, Name = "Trader", Description = "Complete 100 trades", Icon = "??", CoinsReward = 3000, Category = "Economic" }},
        { AchievementType.Merchant, new AchievementConfig { Type = AchievementType.Merchant, Name = "Merchant", Description = "Earn 50,000 coins from marketplace sales", Icon = "??", CoinsReward = 5000, Category = "Economic" }},
        
        // Research
        { AchievementType.Researcher, new AchievementConfig { Type = AchievementType.Researcher, Name = "Researcher", Description = "Complete 5 researches", Icon = "??", CoinsReward = 800, Category = "Research" }},
        { AchievementType.Scientist, new AchievementConfig { Type = AchievementType.Scientist, Name = "Scientist", Description = "Complete all researches in one branch", Icon = "??", CoinsReward = 5000, Category = "Research" }},
        { AchievementType.Scholar, new AchievementConfig { Type = AchievementType.Scholar, Name = "Scholar", Description = "Complete entire research tree", Icon = "??", CoinsReward = 15000, Category = "Research" }},
        
        // Special
        { AchievementType.Explorer, new AchievementConfig { Type = AchievementType.Explorer, Name = "Explorer", Description = "Visit 50 different farms", Icon = "??", CoinsReward = 2000, Category = "Special" }},
        { AchievementType.Dedicated, new AchievementConfig { Type = AchievementType.Dedicated, Name = "Dedicated", Description = "Log in for 30 consecutive days", Icon = "?", CoinsReward = 3000, Category = "Special" }},
        { AchievementType.Champion, new AchievementConfig { Type = AchievementType.Champion, Name = "Champion", Description = "Reach top 10 on leaderboard", Icon = "??", CoinsReward = 10000, Category = "Special" }},
        { AchievementType.Completionist, new AchievementConfig { Type = AchievementType.Completionist, Name = "Completionist", Description = "Unlock all achievements", Icon = "??", CoinsReward = 50000, Category = "Special" }}
    };

    public static AchievementConfig GetConfig(AchievementType type) => _configs[type];
    public static IEnumerable<AchievementConfig> GetAllConfigs() => _configs.Values;
}
