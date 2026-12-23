using ElfHelp.Domain;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Play
{
    public interface IVisitPlanner
    {
        // A null arrival starts at the area's usual place.
        Visit Plan(string areaId, GroundVector? arrival, StoryState state);
    }
}
