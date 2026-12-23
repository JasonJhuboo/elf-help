namespace ElfHelp.Application.Play
{
    public interface IPlaceCatalogue
    {
        // Where a conversation, puzzle or discovery happens.
        Spot Find(string targetId);
    }
}
