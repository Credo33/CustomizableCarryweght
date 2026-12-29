using SPTarkov.Server.Core.Models.Spt.Tables;

namespace CustomizableCarryweght;

[Injectable]
public class GlobalsPatch(
    ISptLogger<GlobalsPatch> logger,
    GlobalTable globalTable)
{
    private const string ModName = "CustomizableCarryweght";
    
    private static double GetXpMultiplier(int level, List<XpBracket> sortedBrackets)
    {
        foreach (var bracket in sortedBrackets)
        {
            if (level <= bracket.MaxLevel)
            {
                return bracket.Multiplier;
            }
        }

        return 1.0;
    }

    public void Apply(ModConfig config)
    {
        var globals = globalTable.Configuration;
        var globalsXP = globals.Exp.Level.ExperienceTable;
        var globalsStamina = globals.Stamina;
        var ragfair = globals.RagFair;
        var overweight = config.OverweightFactor;

        ragfair.MinUserLevel = config.FleaMarketMinLevel;

        long totalExp = 0;

        for (int i = 0; i < globalsXP.Length; i++)
        {
            var expLvl = globalsXP[i];
            var reqExp = expLvl.Experience;
            int level = i + 1;


            totalExp += expLvl.Experience;
        }
        
        globals.Health.Effects.Existence.HydrationDamage *= (float)config.HydrationDrainFactor;
        globals.Health.Effects.Existence.EnergyDamage *= (float)config.EnergyDrainFactor;
        globals.Stamina.BaseRestorationRate = (float)config.BaseRestorationRateFactor;
        globals.Stamina.HandsRestoration = (float)config.HandsRestorationFactor;


        globals.Stamina.BaseOverweightLimits = globalsStamina.BaseOverweightLimits with
        {
            X = globalsStamina.BaseOverweightLimits.X * (float)overweight.BaseX,
            Y = globalsStamina.BaseOverweightLimits.Y * (float)overweight.BaseY
        };

        globalsStamina.SprintOverweightLimits = globalsStamina.SprintOverweightLimits with
        {
            X = globalsStamina.SprintOverweightLimits.X * (float)overweight.SprintX,
            Y = globalsStamina.SprintOverweightLimits.Y * (float)overweight.SprintY
        };

        globalsStamina.WalkOverweightLimits = globalsStamina.WalkOverweightLimits with
        {
            X = globalsStamina.WalkOverweightLimits.X * (float)overweight.WalkX,
            Y = globalsStamina.WalkOverweightLimits.Y * (float)overweight.WalkY
        };

        globalsStamina.WalkSpeedOverweightLimits = globalsStamina.WalkSpeedOverweightLimits with
        {
            X = globalsStamina.WalkSpeedOverweightLimits.X * (float)overweight.WalkSpeedX,
            Y = globalsStamina.WalkSpeedOverweightLimits.Y * (float)overweight.WalkSpeedY
        };
        
        ModLog.If(logger, config, ModName, $" *** DEBUG***  BaseOverweightLimits -> {globalsStamina.BaseOverweightLimits.X}kg / {globalsStamina.BaseOverweightLimits.Y}kg", ConsoleColor.Cyan);
        ModLog.If(logger, config, ModName, $" *** DEBUG***  SprintOverweightLimits -> {globalsStamina.SprintOverweightLimits.X}kg / {globalsStamina.SprintOverweightLimits.Y}kg\n", ConsoleColor.Yellow);
        ModLog.If(logger, config, ModName, $" *** DEBUG***  BaseRestorationRateFactor -> {globals.Stamina.BaseRestorationRate}", ConsoleColor.Cyan);
        ModLog.If(logger, config, ModName, $" *** DEBUG***  HandsRestoration -> {globals.Stamina.HandsRestoration}\n", ConsoleColor.Yellow);
    }
}