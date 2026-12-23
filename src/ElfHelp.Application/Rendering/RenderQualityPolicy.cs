namespace ElfHelp.Application.Rendering
{
    public sealed class RenderQualityPolicy : IRenderQualityPolicy
    {
        public const double PhoneShortSide = 600;
        public const int FewCores = 4;

        private static readonly RenderQuality Low = new RenderQuality("low", 1.5, 1024, 180, 0.5);
        private static readonly RenderQuality Medium = new RenderQuality("medium", 1.5, 1024, 260, 0.65);
        private static readonly RenderQuality High = new RenderQuality("high", 2, 2048, 420, 0.8);

        public RenderQuality Choose(DeviceProfile device)
        {
            if (device.CoarsePointer)
            {
                return device.ShortSide < PhoneShortSide ? Low : Medium;
            }

            return HasFewCores(device) ? Medium : High;
        }

        private static bool HasFewCores(DeviceProfile device) => device.LogicalCores is > 0 and <= FewCores;
    }
}
