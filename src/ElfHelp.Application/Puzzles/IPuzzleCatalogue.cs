using ElfHelp.Domain.Puzzles;

namespace ElfHelp.Application.Puzzles
{
    public interface IPuzzleCatalogue
    {
        // A fresh, unsolved puzzle each time.
        IPuzzle Create(string puzzleId);
    }
}
