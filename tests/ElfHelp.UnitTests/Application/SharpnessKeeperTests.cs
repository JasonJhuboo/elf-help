using ElfHelp.Application.Rendering;

namespace ElfHelp.UnitTests.Application
{
    public sealed class SharpnessKeeperTests
    {
        private readonly SharpnessKeeper keeper = new SharpnessKeeper();

        [Theory]
        [InlineData(1d, 60d, 60d, 60d)]
        [InlineData(1d, 60d, 20d, 60d, 20d, 60d)]
        [InlineData(0.85, 30d, 30d)]
        [InlineData(0.85, 30d, 30d, 50d, 60d)]
        [InlineData(0.7, 20d, 20d, 28d, 28d)]
        [InlineData(0.55, 10d, 10d, 14d, 14d, 20d, 20d, 28d, 28d, 28d)]
        public void Judge_Paces_SoftensThePictureOnlyWhileItIsSlow(double expected, params double[] paces)
        {
            Assert.Equal(expected, JudgeAll(paces));
        }

        [Fact]
        public void Judge_SofteningDoesNotHelp_GoesBackAndStaysSharp()
        {
            Assert.Equal(1, JudgeAll(30, 30, 30));
            Assert.Equal(1, JudgeAll(30, 30, 30, 30));
        }

        [Fact]
        public void StartAfresh_AfterOneSlowSpell_ForgetsIt()
        {
            JudgeAll(20);

            keeper.StartAfresh();

            Assert.Equal(1, JudgeAll(20));
        }

        [Fact]
        public void StartAfresh_JustAfterSoftening_DoesNotCompareWithTheOldPlace()
        {
            JudgeAll(30, 30);

            keeper.StartAfresh();

            Assert.Equal(0.85, JudgeAll(25));
        }

        private double JudgeAll(params double[] paces) => paces.Select(keeper.Judge).ToList()[^1];
    }
}
