using BepInEx.Configuration;

namespace NoAbsoluteZoom;

internal static class Config
{
    private const string CockpitSection = "Cockpit";
    private const string MapSection = "Map";

    public static ConfigEntry<bool> CockpitEnabled { get; private set; }
    public static ConfigEntry<bool> CockpitInvert { get; private set; }

    public static ConfigEntry<bool> MapEnabled { get; private set; }
    public static ConfigEntry<bool> MapInvert { get; private set; }

    public static void Bind(ConfigFile config)
    {
        CockpitEnabled = config.Bind(
            CockpitSection, "CockpitEnabled", true,
            "Use the zoom axis position as an absolute cockpit field of view."
        );
        CockpitInvert = config.Bind(
            CockpitSection, "CockpitInvert", false,
            "Reverse the zoom axis direction in cockpit view."
        );

        MapEnabled = config.Bind(
            MapSection, "MapEnabled", false,
            "Use the zoom axis position as an absolute map zoom level."
        );
        MapInvert = config.Bind(
            MapSection, "MapInvert", false,
            "Reverse the zoom axis direction on the map."
        );
    }

    public static bool IsEnabled(ZoomDomain zoomDomain)
    {
        return zoomDomain switch
        {
            ZoomDomain.Cockpit => CockpitEnabled.Value,
            ZoomDomain.Map => MapEnabled.Value,
            _ => false,
        };
    }

    public static bool IsInverted(ZoomDomain zoomDomain)
    {
        return zoomDomain switch
        {
            ZoomDomain.Cockpit => CockpitInvert.Value,
            ZoomDomain.Map => MapInvert.Value,
            _ => false,
        };
    }
}