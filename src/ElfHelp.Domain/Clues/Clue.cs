namespace ElfHelp.Domain.Clues
{
    public enum ClueCategory
    {
        Evidence,
        RedHerring,
        Feelings,
    }

    public sealed record Clue(string Id, string Title, string Description, ClueCategory Category, bool IsEssential = false);

    public sealed record ClueCount(int Found, int Total);
}
