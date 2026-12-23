using ElfHelp.Domain;

namespace ElfHelp.Application.Areas
{
    public interface IAreaCatalogue
    {
        Area Find(string areaId);
    }
}
