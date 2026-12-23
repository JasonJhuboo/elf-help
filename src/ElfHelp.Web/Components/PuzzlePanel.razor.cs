using System.Diagnostics;
using ElfHelp.Domain.Puzzles;
using ElfHelp.Web.Interop;
using Microsoft.AspNetCore.Components;

namespace ElfHelp.Web.Components
{
    public sealed partial class PuzzlePanel : ComponentBase
    {
        private readonly Stopwatch timeStuck = Stopwatch.StartNew();
        private string? hint;

        [Parameter, EditorRequired]
        public IPuzzle Puzzle { get; set; } = null!;

        [Parameter]
        public EventCallback OnSolved { get; set; }

        [Parameter]
        public EventCallback OnLeave { get; set; }

        [Inject]
        private IGameAudio Audio { get; set; } = null!;

        // Bells make their own sound.
        private bool IsHeardAlready => Puzzle is MelodyPuzzle && Puzzle.Feedback.Outcome == PuzzleOutcome.Progress;

        private Task MovedAsync()
        {
            hint = null;
            return IsHeardAlready ? Task.CompletedTask : Audio.PlayAsync(SoundOf(Puzzle.Feedback.Outcome));
        }

        private void ShowHint() => hint = Puzzle.Hint(timeStuck.Elapsed).Text;

        private void StartAgain()
        {
            hint = null;
            Puzzle.Reset();
        }

        private static SoundEffect SoundOf(PuzzleOutcome outcome) => outcome switch
        {
            PuzzleOutcome.Solved => SoundEffect.Solved,
            PuzzleOutcome.NotAllowed or PuzzleOutcome.Jammed or PuzzleOutcome.WrongWay => SoundEffect.Bonk,
            _ => SoundEffect.Place,
        };
    }
}
