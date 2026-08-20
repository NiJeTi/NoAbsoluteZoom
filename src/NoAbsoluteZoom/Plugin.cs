using BepInEx;
using BepInEx.Logging;

namespace NoAbsoluteZoom;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
internal sealed class Plugin : BaseUnityPlugin
{
    private static ManualLogSource _logger;

    private void Awake()
    {
        _logger = Logger;
    }
}