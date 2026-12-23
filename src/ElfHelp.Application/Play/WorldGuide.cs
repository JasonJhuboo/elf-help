using ElfHelp.Application.Areas;
using ElfHelp.Application.Content;
using ElfHelp.Domain;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.Application.Play
{
    public sealed class WorldGuide : IWorldGuide
    {
        private const double DoorMarkerHeight = 2.5;

        private readonly IAreaCatalogue areas;
        private readonly IPlaceCatalogue places;
        private readonly IDiscoveryCatalogue discoveries;

        public WorldGuide(IAreaCatalogue areas, IPlaceCatalogue places, IDiscoveryCatalogue discoveries)
        {
            this.areas = areas;
            this.places = places;
            this.discoveries = discoveries;
        }

        public Surroundings LookAround(string areaId, StoryState state, QuestObjective? objective)
        {
            Interaction? story = objective is null ? null : Placed(InteractionKind.Story, objective.TargetId);
            Interaction[] interactions = [.. StoryHere(areaId, story), .. DiscoveriesHere(areaId, state), .. ExitsFrom(areaId, state)];
            return new Surroundings(interactions, GuideTo(areaId, state, story));
        }

        private static IEnumerable<Interaction> StoryHere(string areaId, Interaction? story) =>
            story?.Spot.AreaId == areaId ? [story] : [];

        private Interaction Placed(InteractionKind kind, string targetId) => new Interaction(kind, targetId, places.Find(targetId));

        private IEnumerable<Interaction> DiscoveriesHere(string areaId, StoryState state) =>
            discoveries.Available(state)
                .Select(discovery => Placed(InteractionKind.Discovery, discovery.Id))
                .Where(interaction => interaction.Spot.AreaId == areaId);

        private IEnumerable<Interaction> ExitsFrom(string areaId, StoryState state) =>
            areas.Find(areaId).Exits
                .Where(exit => exit.IsOpen(state))
                .Select(exit => new Interaction(InteractionKind.Exit, exit.ToAreaId, SpotOf(areaId, exit)));

        private static Spot SpotOf(string areaId, Exit exit) => new Spot(areaId, exit.Position, exit.Reach, DoorMarkerHeight, exit.Prompt);

        private Spot? GuideTo(string areaId, StoryState state, Interaction? story) =>
            story is null || story.Spot.AreaId == areaId ? story?.Spot : FirstStep(areaId, story.Spot.AreaId, state);

        // The first door on the shortest way there; null when no open way leads there.
        private Spot? FirstStep(string from, string destination, StoryState state)
        {
            HashSet<string> visited = [from];
            Queue<Interaction> firstSteps = new Queue<Interaction>(ExitsFrom(from, state));
            Queue<string> waiting = new Queue<string>(firstSteps.Select(step => step.TargetId));
            while (waiting.TryDequeue(out string? area))
            {
                Interaction step = firstSteps.Dequeue();
                if (area == destination)
                {
                    return step.Spot;
                }

                foreach (Interaction next in ExitsFrom(area, state).Where(exit => visited.Add(exit.TargetId)))
                {
                    waiting.Enqueue(next.TargetId);
                    firstSteps.Enqueue(step);
                }
            }

            return null;
        }
    }
}
