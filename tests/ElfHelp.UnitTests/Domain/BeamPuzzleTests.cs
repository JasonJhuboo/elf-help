using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Puzzles;

namespace ElfHelp.UnitTests.Domain
{
    public sealed class BeamPuzzleTests
    {
        // What the last hint says: both mirrors in the second row, the ones in the crystal's and the moon's rows, and the right-hand one in the fifth.
        private static readonly GladePlace[] Answer =
        [
            new GladePlace(1, 1), new GladePlace(3, 1), new GladePlace(2, 2), new GladePlace(1, 3), new GladePlace(3, 4),
        ];

        private readonly BeamPuzzle puzzle = (BeamPuzzle)new PuzzleCatalogue().Create(PuzzleIds.Light);

        [Fact]
        public void Turn_TheHintedMirrors_LightsEverything()
        {
            foreach (GladePlace place in Answer)
            {
                Assert.False(puzzle.IsSolved);
                puzzle.Turn(MirrorAt(place));
            }

            Assert.True(puzzle.IsSolved);
            Assert.All(puzzle.Flowers.Append(puzzle.Crystal), place => Assert.True(puzzle.IsLit(place)));
        }

        [Fact]
        public void Turn_EveryArrangement_OnlyOnePathOfLightSolvesIt()
        {
            HashSet<string> paths = [];
            for (int arrangement = 0; arrangement < 1 << puzzle.Mirrors.Count; arrangement++)
            {
                if (SolvesWith(arrangement))
                {
                    paths.Add(string.Join(' ', puzzle.Beam));
                }
            }

            Assert.Single(paths);
        }

        [Fact]
        public void Turn_LightMissesTheCrystal_CountsTheFlowers()
        {
            PuzzleFeedback feedback = puzzle.Turn(MirrorAt(new GladePlace(1, 3)));

            Assert.Equal(PuzzleOutcome.Progress, feedback.Outcome);
            Assert.Equal(1, puzzle.Attempts);
        }

        [Fact]
        public void Turn_LightReachesTheCrystalWithoutTheFlowers_SaysWhatIsMissing()
        {
            BeamPuzzle straight = new BeamPuzzle("straight", "Straight", ["/*", ".G"], 1, new HintLadder(1, "a", "b", "c"));

            PuzzleFeedback feedback = straight.Turn(0);

            Assert.Equal(PuzzleOutcome.WrongWay, feedback.Outcome);
            Assert.True(straight.IsLit(straight.Crystal));
        }

        [Fact]
        public void Reset_PartWay_TurnsTheMirrorsBack()
        {
            Mirror[] before = [.. puzzle.Mirrors];
            puzzle.Turn(0);

            puzzle.Reset();

            Assert.Equal(before, puzzle.Mirrors);
            Assert.Equal(PuzzleOutcome.Ready, puzzle.Feedback.Outcome);
        }

        private int MirrorAt(GladePlace place) => puzzle.Mirrors.ToList().FindIndex(mirror => mirror.Place == place);

        private bool SolvesWith(int arrangement)
        {
            puzzle.Reset();
            for (int mirror = 0; mirror < puzzle.Mirrors.Count; mirror++)
            {
                if ((arrangement >> mirror & 1) == 1)
                {
                    puzzle.Turn(mirror);
                }
            }

            return puzzle.IsSolved;
        }
    }
}
