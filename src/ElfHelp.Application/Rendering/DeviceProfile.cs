namespace ElfHelp.Application.Rendering
{
    // LogicalCores is zero when the browser does not say.
    public sealed record DeviceProfile(bool CoarsePointer, double ShortSide, int LogicalCores);
}
