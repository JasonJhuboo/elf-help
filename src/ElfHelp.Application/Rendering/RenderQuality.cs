namespace ElfHelp.Application.Rendering
{
    // Tier names the tilt-shift pass (low, medium or high); Detail scales how finely models are rounded.
    public sealed record RenderQuality(string Tier, double MaxPixelRatio, int ShadowMapSize, int Snowflakes, double Detail);
}
