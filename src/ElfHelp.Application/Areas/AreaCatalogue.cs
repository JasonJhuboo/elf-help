using ElfHelp.Domain;

namespace ElfHelp.Application.Areas
{
    public sealed class AreaCatalogue : IAreaCatalogue
    {
        private readonly IReadOnlyDictionary<string, Area> areas = new[]
        {
            WorkshopAreas.Square(),
            WorkshopAreas.Inside(),
            CottageAreas.Garden(),
            CottageAreas.Inside(),
            HarbourAreas.Shore(),
            HarbourAreas.Bay(),
            FairyAreas.Glade(),
            FairyAreas.Grove(),
            RidgeAreas.Ridge(),
            RidgeAreas.Stables(),
            TunnelAreas.Tunnels(),
            TunnelAreas.Hall(),
            GlobeAreas.Plaza(),
            GlobeAreas.Village(),
            PeakAreas.Summit(),
            CouncilAreas.Council(),
            CouncilAreas.Bakery(),
        }.ToDictionary(area => area.Id);

        public Area Find(string areaId) => areas[areaId];
    }
}
