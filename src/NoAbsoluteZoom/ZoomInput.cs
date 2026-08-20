namespace NoAbsoluteZoom;

internal readonly struct ZoomInput(float relative, float? absolute)
{
    public float Relative { get; } = relative;
    public float? Absolute { get; } = absolute;
}