using Rewired;
using UnityEngine;

namespace NoAbsoluteZoom;

internal static class ZoomManager
{
    public const string AxisName = "Zoom View";

    private const float MaxMapZoom = 40f;
    private const float RelativeEpsilon = 0.0001f;

    private const float OverrideDeadband = 0.01f;

    private static readonly List<ActionElementMap> Bindings = [];

    private static int _updatedAtFrame = -1;
    private static ZoomInput _input;

    private static ZoomDomain _overriddenDomain;
    private static float _absoluteAtOverride;

    public static ZoomDomain CurrentDomain
    {
        get
        {
            if (DynamicMap.mapMaximized)
            {
                return ZoomDomain.Map;
            }

            if (CameraStateManager.cameraMode == CameraMode.cockpit)
            {
                return ZoomDomain.Cockpit;
            }

            return ZoomDomain.None;
        }
    }

    public static bool TryGetRelative(ZoomDomain zoomDomain, out float relative)
    {
        relative = 0f;

        if (!Config.IsEnabled(zoomDomain))
        {
            return false;
        }

        Update();

        if (!_input.Absolute.HasValue)
        {
            return false;
        }

        relative = _input.Relative;
        return true;
    }

    public static bool TryGetCockpitFov(float minFov, float maxFov, out float fov)
    {
        fov = 0f;

        if (!TryGetLevel(ZoomDomain.Cockpit, out var level))
        {
            return false;
        }

        fov = Mathf.Lerp(maxFov, minFov, level);
        return true;
    }

    public static bool TryGetMapZoom(out float zoom)
    {
        zoom = 0f;

        if (!TryGetLevel(ZoomDomain.Map, out var level))
        {
            return false;
        }

        zoom = Mathf.Pow(MaxMapZoom, level);
        return true;
    }

    private static bool TryGetLevel(ZoomDomain zoomDomain, out float level)
    {
        level = 0f;

        if (CurrentDomain != zoomDomain)
        {
            return false;
        }

        if (!IsAbsolute(zoomDomain, out var absolute))
        {
            return false;
        }

        level = Config.IsInverted(zoomDomain) ? 1f - absolute : absolute;
        return true;
    }

    private static bool IsAbsolute(ZoomDomain zoomDomain, out float absolute)
    {
        absolute = 0f;

        if (!Config.IsEnabled(zoomDomain))
        {
            return false;
        }

        Update();

        if (_input.Absolute is not { } value || _overriddenDomain == zoomDomain)
        {
            return false;
        }

        absolute = value;
        return true;
    }

    private static void Update()
    {
        if (_updatedAtFrame == Time.frameCount)
        {
            return;
        }

        _updatedAtFrame = Time.frameCount;
        _input = ReadInput();

        UpdateOverride();
    }

    private static void UpdateOverride()
    {
        if (_input.Absolute is not { } absolute)
        {
            _overriddenDomain = ZoomDomain.None;
            return;
        }

        var currentDomain = CurrentDomain;

        // Leaving a domain re-arms the axis, so reopening the map picks the axis position back up.
        if (_overriddenDomain != currentDomain)
        {
            _overriddenDomain = ZoomDomain.None;
        }

        if (Mathf.Abs(_input.Relative) > RelativeEpsilon)
        {
            _overriddenDomain = currentDomain;
            _absoluteAtOverride = absolute;
            return;
        }

        if (_overriddenDomain != ZoomDomain.None &&
            Mathf.Abs(absolute - _absoluteAtOverride) > OverrideDeadband)
        {
            _overriddenDomain = ZoomDomain.None;
        }
    }

    private static ZoomInput ReadInput()
    {
        if (!ReInput.isReady)
        {
            return default;
        }

        var player = GameManager.playerInput;
        if (player == null)
        {
            return default;
        }

        Bindings.Clear();
        player.controllers.maps.GetElementMapsWithAction(AxisName, true, Bindings);

        float? absolute = null;
        var relative = 0f;

        foreach (var binding in Bindings)
        {
            if (IsAbsoluteBinding(binding))
            {
                absolute ??= Normalize(ReadAxis(binding));
                continue;
            }

            relative += ReadRelative(binding);
        }

        return new ZoomInput(Mathf.Clamp(relative, -1f, 1f), absolute);
    }

    private static bool IsAbsoluteBinding(ActionElementMap binding)
    {
        return binding.elementType == ControllerElementType.Axis &&
               binding.axisRange == AxisRange.Full &&
               binding.controllerMap.controllerType != ControllerType.Mouse;
    }

    private static float ReadRelative(ActionElementMap binding)
    {
        var sign = binding.axisContribution == Pole.Positive ? 1f : -1f;

        if (binding.elementType != ControllerElementType.Axis)
        {
            return binding.controllerMap.controller.GetButtonById(binding.elementIdentifierId) ? sign : 0f;
        }

        var value = ReadAxis(binding);

        return binding.axisRange switch
        {
            AxisRange.Positive => Mathf.Max(value, 0f) * sign,
            AxisRange.Negative => -Mathf.Min(value, 0f) * sign,
            _ => value,
        };
    }

    private static float ReadAxis(ActionElementMap binding)
    {
        var controller = (ControllerWithAxes)binding.controllerMap.controller;
        var value = controller.GetAxisById(binding.elementIdentifierId);

        return binding.invert ? -value : value;
    }

    private static float Normalize(float raw)
    {
        return Mathf.Clamp01((raw + 1f) * 0.5f);
    }
}
