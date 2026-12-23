using ElfHelp.Application.Play;
using ElfHelp.Domain;

namespace ElfHelp.UnitTests.Application.Play
{
    public sealed class InteractionWatcherTests
    {
        private static readonly Interaction Door = At(InteractionKind.Exit, 5);
        private static readonly Interaction Friend = At(InteractionKind.Story, 6);

        private readonly InteractionWatcher watcher = new InteractionWatcher();

        [Fact]
        public void Update_TellsOfArrivingAndLeavingOnce()
        {
            watcher.Watch([Door]);

            Assert.False(watcher.Update(new GroundVector(0, 0)));
            Assert.True(watcher.Update(new GroundVector(4.5, 0)));
            Assert.Equal(Door, watcher.Current);
            Assert.False(watcher.Update(new GroundVector(4.6, 0)));
            Assert.True(watcher.Update(new GroundVector(0, 0)));
            Assert.Null(watcher.Current);
        }

        [Fact]
        public void Update_WithSeveralInReach_PutsTheStoryFirst()
        {
            watcher.Watch([Door, Friend]);

            watcher.Update(new GroundVector(5.1, 0));

            Assert.Equal(Friend, watcher.Current);
        }

        private static Interaction At(InteractionKind kind, double x) =>
            new Interaction(kind, kind.ToString(), new Spot("here", new GroundVector(x, 0), 1, 2, "Go"));
    }
}
