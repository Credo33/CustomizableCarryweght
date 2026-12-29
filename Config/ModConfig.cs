global using SPTarkov.Common.Models.Logging;
global using SPTarkov.DI.Annotations;
global using SPTarkov.Server.Core.DI;

using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Path = System.IO.Path;

namespace CustomizableCarryweght;

public class XpBracket
{
    public int MaxLevel { get; set; }
    public double Multiplier { get; set; }
}

public class OverweightLimitFactors
{
    public double BaseX { get; set; } = 1.5;
    public double BaseY { get; set; } = 1.5;
    public double SprintX { get; set; } = 1.725;
    public double SprintY { get; set; } = 1.75;
    public double WalkX { get; set; } = 1.5;
    public double WalkY { get; set; } = 1.5;
    public double WalkSpeedX { get; set; } = 1.5;
    public double WalkSpeedY { get; set; } = 1.5;
}


public class ModConfig
{
    public bool EnableLogging { get; set; } = true;
    public bool RefreshConfig { get; set; } = false;
    public int FleaMarketMinLevel { get; set; } = 15;
    public double HydrationDrainFactor { get; set; } = 0.9;
    public double EnergyDrainFactor { get; set; } = 0.9;
    public double HandsRestorationFactor { get; set; } = 4.0;
    public double BaseRestorationRateFactor { get; set; } = 8.0;
    public OverweightLimitFactors OverweightFactor { get; set; } = new();

};
    

[Injectable]
public class ModConfigLoader(ISptLogger<ModConfigLoader> logger)
{
    private const string ModName = "CustomizableCarryweght";
    
    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private static readonly JsonDocumentOptions ParseOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };
    
    public ModConfig Config { get; private set; } = new();

    public void LoadConfig()
    {
        string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        string configDir = Path.Combine(modFolder, "config");
        string configPath = Path.Combine(configDir, "config.jsonc");

        Directory.CreateDirectory(configDir);
        var serializeOptions = new JsonSerializerOptions { WriteIndented = true };

        string[] pathSegments = configPath.Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries);
        string displayPath = pathSegments.Length >= 4
            ? $"./{string.Join('/', pathSegments.TakeLast(4))}"
            : configPath;

        if (!File.Exists(configPath))
        {
            Config = new ModConfig();
            string defaultJson = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(configPath, defaultJson);
            logger.Warning($"[{ModName}] Created default config in {displayPath}.");
            return;
        }

        try
        {
            string existingJson = File.ReadAllText(configPath);
            // Config = JsonSerializer.Deserialize<ModConfig>(existingJson) ?? new ModConfig();
            Config = JsonSerializer.Deserialize<ModConfig>(existingJson, ReadOptions) ?? new ModConfig();

            // var existingConfigNode = JsonNode.Parse(existingJson)?.AsObject();
            var existingConfigNode = JsonNode.Parse(existingJson, documentOptions: ParseOptions)?.AsObject();
            var updatedConfigNode = JsonSerializer.SerializeToNode(Config)?.AsObject();
            
            if (existingConfigNode != null && updatedConfigNode != null)
            {
                // compare the updated ModConfig and identify keys that don't exist in current config file
                List<string> addedKeys = updatedConfigNode
                    .Where(kvp => !existingConfigNode.Any(e => string.Equals(e.Key, kvp.Key, StringComparison.OrdinalIgnoreCase)))
                    .Select(kvp => kvp.Key)
                    .ToList();

                if (addedKeys.Count > 0)
                {
                    // update the config file
                    string updatedJson = JsonSerializer.Serialize(Config, serializeOptions);
                    File.WriteAllText(configPath, updatedJson);

                    // list newly added keys
                    string keyList = string.Join(", ", addedKeys);
                    logger.Warning($"[{ModName}] Config updated with new properties: {keyList}");
                }
                else
                {
                    logger.Success($"[{ModName}] Successfully loaded config.");
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error($"[{ModName}] Failed to read config file.\n[{ModName}] !!!NON-FATAL ERROR!!!: {ex.Message}");
            logger.Warning($"[{ModName}] Using default settings as fallback for this session.\n");
            
            Config = new ModConfig();

            if (Config.RefreshConfig)
            {
                logger.Warning($"[{ModName}] Recreating config file at {displayPath}.\n");
                
                string defaultJson = JsonSerializer.Serialize(Config, serializeOptions);
                File.WriteAllText(configPath, defaultJson);
            }
        }
    }
}

public static class ModLog
{
    public static void If<T>(ISptLogger<T> logger, ModConfig config, string modName, string message, ConsoleColor color = ConsoleColor.Gray)
    {
        if (config.EnableLogging)
        {
            logger.LogWithColor($"[{modName}] {message}", color);
        }
    }
}