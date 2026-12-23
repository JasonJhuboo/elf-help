namespace ElfHelp.Application.Play
{
    public enum InteractionKind
    {
        Story,
        Discovery,
        Exit,
    }

    // TargetId is a conversation, puzzle, discovery or area, depending on the kind.
    public sealed record Interaction(InteractionKind Kind, string TargetId, Spot Spot);

    // What can be done in one area now, and where the guiding star floats: over the next step of the story or the way to it.
    public sealed record Surroundings(IReadOnlyList<Interaction> Interactions, Spot? Guide);
}
