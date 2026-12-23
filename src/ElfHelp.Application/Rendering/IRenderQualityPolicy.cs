namespace ElfHelp.Application.Rendering
{
    public interface IRenderQualityPolicy
    {
        RenderQuality Choose(DeviceProfile device);
    }
}
