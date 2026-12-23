using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class SlidePuzzleTests
    {
        private static readonly SlideDirection[] Answer =
        [
            SlideDirection.Left, SlideDirection.Down, SlideDirection.Left, SlideDirection.Up, SlideDirection.Right,
            SlideDirection.Down, SlideDirection.Right, SlideDirection.Down, SlideDirection.Right,
        ];

        private readonly SlidePuzzle puzzle = (SlidePuzzle)new PuzzleCatalogue().Create(PuzzleIds.Slide);

        [Fact]
        public void Slide_TheHintedWay_ReachesTheJetty()
        {
            Assert.All(Answer, direction => Assert.NotEqual(PuzzleOutcome.NotAllowed, puzzle.Slide(direction).Outcome));

            Assert.True(puzzle.IsSolved);
            Assert.Equal(PuzzleOutcome.Solved, puzzle.Feedback.Outcome);
            Assert.EndsWith(string.Join(", ", Answer).ToLowerInvariant() + ".", puzzle.Hint(TimeSpan.FromMinutes(5)).Text);
        }

        [Fact]
        public void Slide_FromAnywhereWaddlesCanEndUp_CanStillBeSolved()
        {
            Assert.All(Reachable(), route => Assert.Contains(Extensions(route, 12), IsSolvedBy));
        }

        [Fact]
        public void Slide_OpenIce_KeepsGoingToTheIceberg()
        {
            puzzle.Slide(SlideDirection.Left);

            Assert.Equal(new IcePlace(3, 0), puzzle.Slider);
            Assert.Equal(1, puzzle.Attempts);
        }

        [Fact]
        public void Slide_AgainstTheEdge_StaysPutAndDoesNotCount()
        {
            PuzzleFeedback feedback = puzzle.Slide(SlideDirection.Up);

            Assert.Equal(PuzzleOutcome.NotAllowed, feedback.Outcome);
            Assert.Equal(0, puzzle.Attempts);
        }

        [Fact]
        public void Reset_PartWay_GoesBackToTheStart()
        {
            IcePlace start = puzzle.Slider;
            puzzle.Slide(SlideDirection.Left);

            puzzle.Reset();

            Assert.Equal(start, puzzle.Slider);
        }

        private bool IsSolvedBy(SlideDirection[] route)
        {
            PlaceAfter(route);
            return puzzle.IsSolved;
        }

        private IcePlace PlaceAfter(SlideDirection[] route)
        {
            puzzle.Reset();
            foreach (SlideDirection direction in route)
            {
                puzzle.Slide(direction);
            }

            return puzzle.Slider;
        }

        private SlideDirection[][] Reachable() => [.. Extensions([], 12).Where(route => PlaceAfter(route) != puzzle.Goal)];

        // The shortest way to each place that can be reached by going on from a route.
        private SlideDirection[][] Extensions(SlideDirection[] route, int furthest)
        {
            Dictionary<IcePlace, SlideDirection[]> found = new Dictionary<IcePlace, SlideDirection[]> { [PlaceAfter(route)] = route };
            for (int slide = 0; slide < furthest; slide++)
            {
                foreach (SlideDirection[] next in found.Values.ToArray().SelectMany(so => Enum.GetValues<SlideDirection>().Select(way => (SlideDirection[])[.. so, way])))
                {
                    found.TryAdd(PlaceAfter(next), next);
                }
            }

            return [.. found.Values];
        }
    }
}
