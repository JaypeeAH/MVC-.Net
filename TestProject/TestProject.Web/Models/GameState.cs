using TestProject.Web.Models.Enums;

namespace TestProject.Web.Models;

public class GameState
{
    // Player Info
    public string PlayerName { get; set; } = "Farmer";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;
    
    // Resources
    public int Coins { get; set; } = 100;
    public int Wood { get; set; } = 50;
    public int Stone { get; set; } = 10;
    public int Iron { get; set; } = 0;
    public int Food { get; set; } = 50;
    
    // Resource Storage Limits
    public int MaxWood { get; set; } = 100;
    public int MaxStone { get; set; } = 50;
    public int MaxIron { get; set; } = 20;
    public int MaxFood { get; set; } = 200;
    
    // Farming
    public List<Crop> Crops { get; set; } = new();
    public int MaxFarmPlots { get; set; } = 4;
    public int TotalHarvests { get; set; } = 0;
    
    // Buildings
    public List<Building> Buildings { get; set; } = new();
    
    // Military
    public List<Soldier> Soldiers { get; set; } = new();
    public DefensiveFormation CurrentFormation { get; set; } = DefensiveFormation.BalancedGuard;
    public int InvasionsWon { get; set; } = 0;
    public int InvasionsLost { get; set; } = 0;
    public int DefensesSuccessful { get; set; } = 0;
    public DateTime? LastInvasionAt { get; set; }
    public DateTime? ProtectionShieldUntil { get; set; }
    
    // Research
    public List<Research> ActiveResearches { get; set; } = new();
    public List<ResearchType> CompletedResearch { get; set; } = new();
    
    // Achievements
    public List<Achievement> Achievements { get; set; } = new();
    
    // Statistics
    public int TotalBuildingsConstructed { get; set; } = 0;
    public int TotalSoldiersTrained { get; set; } = 0;
    public int TotalCoinsEarned { get; set; } = 0;
    
    // Tutorial Progress
    public bool HasCompletedTutorial { get; set; } = false;
    public int TutorialStep { get; set; } = 0;

    // Helper Methods
    public int GetAvailableFarmPlots()
    {
        return MaxFarmPlots - Crops.Count(c => !c.IsHarvested);
    }

    public int GetTotalAttackPower()
    {
        var basePower = Soldiers.Where(s => !s.IsTraining).Sum(s =>
        {
            var config = SoldierConfig.GetConfig(s.Type);
            return config.Attack;
        });

        // Apply research bonuses
        if (CompletedResearch.Contains(ResearchType.WeaponForging))
            basePower = (int)(basePower * 1.15);

        // Apply formation bonuses
        if (CurrentFormation == DefensiveFormation.BalancedGuard)
            basePower = (int)(basePower * 1.10);
        else if (CurrentFormation == DefensiveFormation.AmbushFormation)
            basePower = (int)(basePower * 1.30);

        return basePower;
    }

    public int GetTotalDefensePower()
    {
        var basePower = Soldiers.Where(s => !s.IsTraining).Sum(s =>
        {
            var config = SoldierConfig.GetConfig(s.Type);
            return config.Defense;
        });

        // Apply research bonuses
        if (CompletedResearch.Contains(ResearchType.ArmorCrafting))
            basePower = (int)(basePower * 1.15);

        // Apply fortress bonus
        if (Buildings.Any(b => b.Type == BuildingType.Fortress))
            basePower = (int)(basePower * 1.20);

        // Apply wall bonuses
        var wallCount = Buildings.Count(b => b.Type == BuildingType.Wall);
        basePower = (int)(basePower * (1 + (wallCount * 0.05)));

        // Apply tower bonuses
        var towerCount = Buildings.Count(b => b.Type == BuildingType.Tower);
        basePower += towerCount * 10;

        // Apply formation bonuses
        if (CurrentFormation == DefensiveFormation.WallDefense)
            basePower = (int)(basePower * 1.20);
        else if (CurrentFormation == DefensiveFormation.BalancedGuard)
            basePower = (int)(basePower * 1.10);

        return basePower;
    }

    public bool CanAfford(int coins, int wood = 0, int stone = 0, int iron = 0, int food = 0)
    {
        return Coins >= coins && Wood >= wood && Stone >= stone && Iron >= iron && Food >= food;
    }

    public void SpendResources(int coins, int wood = 0, int stone = 0, int iron = 0, int food = 0)
    {
        Coins -= coins;
        Wood -= wood;
        Stone -= stone;
        Iron -= iron;
        Food -= food;
    }

    public void AddResources(int coins = 0, int wood = 0, int stone = 0, int iron = 0, int food = 0)
    {
        Coins = Math.Min(int.MaxValue, Coins + coins);
        Wood = Math.Min(MaxWood, Wood + wood);
        Stone = Math.Min(MaxStone, Stone + stone);
        Iron = Math.Min(MaxIron, Iron + iron);
        Food = Math.Min(MaxFood, Food + food);
    }

    public void UpdateStorageLimits()
    {
        var baseWood = 100;
        var baseStone = 50;
        var baseIron = 20;
        var baseFood = 200;

        // Count warehouses
        var warehouseCount = Buildings.Count(b => b.Type == BuildingType.Warehouse);
        var warehouseMultiplier = 1 + (warehouseCount * 0.5);

        MaxWood = (int)(baseWood * warehouseMultiplier);
        MaxStone = (int)(baseStone * warehouseMultiplier);
        MaxIron = (int)(baseIron * warehouseMultiplier);
        MaxFood = (int)(baseFood * warehouseMultiplier);

        // Apply research bonus
        if (CompletedResearch.Contains(ResearchType.ResourceManagement))
        {
            MaxWood = (int)(MaxWood * 1.20);
            MaxStone = (int)(MaxStone * 1.20);
            MaxIron = (int)(MaxIron * 1.20);
            MaxFood = (int)(MaxFood * 1.20);
        }
    }

    public void UpdateMaxFarmPlots()
    {
        MaxFarmPlots = 4; // Base plots
        MaxFarmPlots += Buildings.Count(b => b.Type == BuildingType.Barn) * 2;
        
        // Green Thumb achievement bonus
        if (Achievements.Any(a => a.Type == AchievementType.GreenThumb && a.IsUnlocked))
            MaxFarmPlots += 1;
    }

    public bool IsUnderProtection()
    {
        // New player protection (24 hours)
        if ((DateTime.UtcNow - CreatedAt).TotalHours < 24)
            return true;

        // Shield protection
        if (ProtectionShieldUntil.HasValue && DateTime.UtcNow < ProtectionShieldUntil.Value)
            return true;

        return false;
    }

    public bool CanInvade()
    {
        if (!LastInvasionAt.HasValue)
            return true;

        // 5 minute cooldown
        return (DateTime.UtcNow - LastInvasionAt.Value).TotalMinutes >= 5;
    }
}
