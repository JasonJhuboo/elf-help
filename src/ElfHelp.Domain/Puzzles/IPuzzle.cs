namespace ElfHelp.Domain.Puzzles
{
    public enum PuzzleOutcome
    {
        Ready,
        Progress,
        NotAllowed,
        WrongWay,
        Jammed,
        Solved,
    }

    public sealed record PuzzleFeedback(PuzzleOutcome Outcome, string Message);

    // Level runs from 1 (a nudge) to 3 (nearly the answer).
    public sealed record PuzzleHint(int Level, string Text);

    public interface IPuzzle
    {
        string Id { get; }

        string Title { get; }

        string Instructions { get; }

        bool IsSolved { get; }

        int Attempts { get; }

        PuzzleFeedback Feedback { get; }

        PuzzleHint Hint(TimeSpan timeStuck);

        void Reset();
    }
}
