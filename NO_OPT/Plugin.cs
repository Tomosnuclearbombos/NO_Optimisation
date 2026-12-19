using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using NO_OPT.Modules;

// ReSharper disable InconsistentNaming

namespace NO_OPT;

// A fork of Appulcake's NO Optimisation: the two patch the same game methods, so only one can run
[BepInIncompatibility("Apul.NO_Optimisation")]
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private ConfigEntry<bool>? _clientPatchesEnabled;
    private ModuleManager? _moduleManager;
    
    private static ManualLogSource LogSource { get; set; } = null!;
    private static ConfigEntry<bool> DebugLogs { get; set; } = null!;
    
    private void Awake()
    {
        LogSource = Logger;
        DebugLogs = Ui.Bind(Config, "--- Debug ---", "Debug Logs", false, "Writes detail about each part to the log.");
        Logger.LogInfo($"{MyPluginInfo.PLUGIN_NAME} {MyPluginInfo.PLUGIN_VERSION} is loaded!");
    }
    
    private void Start()
    {
        var isHeadlessServer = GameManager.IsHeadless;
        if (!isHeadlessServer)
            _clientPatchesEnabled = Ui.Bind(Config, "--- Client---", "0. Enable Client Patches", true,
                "Master switch that toggles all client only optimisations, doesn't otherwise do " + 
                "anything on its own.");
        _moduleManager = new ModuleManager(this, isHeadlessServer);
        if (_clientPatchesEnabled != null)
        {
            _moduleManager.SetClientMasterEnabled(_clientPatchesEnabled.Value);
            _clientPatchesEnabled.SettingChanged += ClientPatchesEnabledChanged;
        }
        
        _moduleManager.Initialise();
        if (!isHeadlessServer)
            Client.ClientDriver.Create(this, Config);
    }
    
    private void OnDestroy()
    {
        if (_clientPatchesEnabled != null)
            _clientPatchesEnabled.SettingChanged -= ClientPatchesEnabledChanged;
        _moduleManager?.Dispose();
        _moduleManager = null;
    }
    
    // The FPS test switches the whole mod off and on without touching the saved setting
    internal void SetModForTest(bool on) =>
        _moduleManager?.SetClientMasterEnabled(on && (_clientPatchesEnabled?.Value ?? true));
    
    private void ClientPatchesEnabledChanged(object sender, EventArgs e)
    {
        if (_clientPatchesEnabled == null)
            return;
        
        _moduleManager?.SetClientMasterEnabled(_clientPatchesEnabled.Value);
    }
    
    internal static void Log(string message)
    {
        if (DebugLogs.Value)
            LogSource.LogInfo(message);
    }
    
    // Always written, whatever Debug Logs says
    internal static void LogInfo(string message)
    {
        LogSource.LogInfo(message);
    }
    
    internal static void LogDebug(string message)
    {
        if (DebugLogs.Value)
            LogSource.LogDebug(message);
    }
    
    internal static void LogWarning(string message)
    {
        LogSource.LogWarning(message);
    }
    
    internal static void LogError(string message)
    {
        LogSource.LogError(message);
    }
}
