using ElfHelp.Application.Rendering;

namespace ElfHelp.UnitTests.Application
{
    public sealed class RenderQualityPolicyTests
    {
        [Theory]
        [InlineData(true, 390, 8, "low")]
        [InlineData(true, 820, 8, "medium")]
        [InlineData(false, 1080, 4, "medium")]
        [InlineData(false, 1080, 16, "high")]
        [InlineData(false, 1080, 0, "high")]
        public void Choose_Device_GetsSuitableTier(bool coarsePointer, double shortSide, int cores, string expected)
        {
            Assert.Equal(expected, new RenderQualityPolicy().Choose(new DeviceProfile(coarsePointer, shortSide, cores)).Tier);
        }
    }
}
