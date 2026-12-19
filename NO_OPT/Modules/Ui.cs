using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace NO_OPT.Modules;

// The in-game menu is BepInEx ConfigurationManager (F1). It reads this class by its name and fields from each
// setting's tags, so no reference to it is needed: without the menu mod the settings work as plain config entries.
#pragma warning disable CS0649
internal sealed class ConfigurationManagerAttributes
{
    public string? Category;
    public string? DispName;
    public int? Order;
    public Action<ConfigEntryBase>? CustomDrawer;
    public bool? HideDefaultButton;
    public bool? HideSettingName;
    public bool? IsAdvanced;
}
#pragma warning restore CS0649

// What each setting is called in the menu, where it sits and how far its slider goes. The config file keys stay as
// they were, so settings saved by 1.0.0 carry over.
internal static class Ui
{
    internal const string Start = "1. Start here";
    internal const string Speed = "2. Frame rate tools";
    internal const string Units = "3. Units and distance";
    internal const string Effects = "4. Effects and lights";
    internal const string Camera = "5. Target camera";
    internal const string Map = "6. Map and HUD";
    internal const string Sound = "7. Sound";
    internal const string Paint = "8. Paint jobs";
    internal const string Advanced = "9. Advanced";

    private sealed class Meta
    {
        internal string Category = Advanced;
        internal string Name = "";
        internal float Min, Max;
    }

    private static readonly Dictionary<string, Meta> Table = new(StringComparer.Ordinal);
    private static int _order = 10000;

    private static void Add(string key, string category, string name, float min = 0f, float max = 0f) =>
        Table[key] = new Meta { Category = category, Name = name, Min = min, Max = max };

    static Ui()
    {
        Add("0. Enable Client Patches", Start, "Turn the whole mod on");
        Add("1. Distant Unit Rendering Optimisation", Units, "Stop drawing distant units");
        Add("1. Reduced Fidelity Distance", Units, "Near band ends (m)", 500, 20000);
        Add("2. Far Fidelity Distance", Units, "Middle band ends (m)", 1000, 30000);
        Add("3. Strategic Fidelity Distance", Units, "Stop drawing past (m)", 3000, 60000);
        Add("2. HUD Marker Optimisation", Map, "Faster flat HUD markers");
        Add("3. Dynamic Map Optimisation", Map, "Faster map");
        Add("3. Dynamic Map Update Rate", Map, "Minimap updates a second", 5, 120);
        Add("0. Minimised Map Culling", Map, "Skip icons off the minimap");
        Add("1. Minimised Map Culling Extra Margin", Advanced, "Minimap edge margin (%)", 0, 100);
        Add("2. Objective Map Update Rate", Map, "Map objective updates a second", 0, 30);
        Add("1. Reduced Marker Update Rate", Advanced, "Near HUD marker updates a second", 1, 120);
        Add("2. Far Marker Update Rate", Advanced, "Middle HUD marker updates a second", 1, 120);
        Add("3. Strategic Marker Update Rate", Advanced, "Far HUD marker updates a second", 1, 60);
        Add("4. HUD Marker Hide Distance", Map, "Hide HUD markers past (m, 0 = never)", 0, 100000);
        Add("4. HUD Neutral Marker Hide Distance", Map, "Hide neutral markers past (m, 0 = never)", 0, 100000);
        Add("6. Show Objective HUD Markers", Map, "Show objective markers");
        Add("5. Objective HUD Update Rate", Advanced, "Objective marker updates a second", 0, 30);
        Add("4. Datalink Target Search Optimisation", Speed, "Skip needless line of sight checks");
        Add("5. Livery Load Stutter", Paint, "Block paint jobs that freeze the game");
        Add("0. Enable Sound Limit", Sound, "More sounds at once");
        Add("1. Sounds At Once", Sound, "Sounds playing at once", 64, 255);
        Add("2. Sounds Tracked", Advanced, "Sounds tracked", 512, 4095);
        Add("0. Enable Visual Bullet Culling", Effects, "Draw fewer distant bullets");
        Add("1. Reduced Tracer Keep Percent", Advanced, "Near band tracers kept (%)", 0, 100);
        Add("1. Reduced Non-Tracer Keep Percent", Advanced, "Near band other bullets kept (%)", 0, 100);
        Add("2. Far Tracer Keep Percent", Advanced, "Middle band tracers kept (%)", 0, 100);
        Add("2. Far Non-Tracer Keep Percent", Advanced, "Middle band other bullets kept (%)", 0, 100);
        Add("3. Strategic Tracer Keep Percent", Advanced, "Far tracers kept (%)", 0, 100);
        Add("3. Strategic Non-Tracer Keep Percent", Advanced, "Far other bullets kept (%)", 0, 100);
        Add("Debug Logs", Advanced, "Write detail to the log");
    }

    internal static ConfigEntry<T> Bind<T>(ConfigFile config, string section, string key, T defaultValue,
        string description)
    {
        _order--;
        Table.TryGetValue(key, out var meta);
        var attributes = new ConfigurationManagerAttributes
        {
            Category = meta?.Category ?? Advanced,
            DispName = string.IsNullOrEmpty(meta?.Name) ? key : meta!.Name,
            Order = _order
        };
        AcceptableValueBase? range = null;
        if (meta != null && meta.Max > meta.Min)
        {
            if (typeof(T) == typeof(float))
                range = new AcceptableValueRange<float>(meta.Min, meta.Max);
            else if (typeof(T) == typeof(int))
                range = new AcceptableValueRange<int>((int)meta.Min, (int)meta.Max);
        }

        return config.Bind(section, key, defaultValue, new ConfigDescription(description, range, attributes));
    }

    // For settings of the new parts: everything about them is given in one place
    internal static ConfigEntry<T> Add<T>(ConfigFile config, string category, string key, string name, T defaultValue,
        string description, AcceptableValueBase? range = null)
    {
        _order--;
        var attributes = new ConfigurationManagerAttributes { Category = category, DispName = name, Order = _order };
        return config.Bind(category, key, defaultValue, new ConfigDescription(description, range, attributes));
    }

    // A row of buttons in the menu
    internal static void Buttons(ConfigFile config, string category, string key, string name, string description,
        Action draw)
    {
        _order--;
        var attributes = new ConfigurationManagerAttributes
        {
            Category = category, DispName = name, Order = _order, HideDefaultButton = true, HideSettingName = true,
            CustomDrawer = _ => draw()
        };
        config.Bind(category, key, "", new ConfigDescription(description, null, attributes));
    }
}
