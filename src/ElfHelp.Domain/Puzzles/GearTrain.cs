namespace ElfHelp.Domain.Puzzles
{
    // How a set of gears turns. Spins is keyed by peg id. A jammed train does not move at all.
    public sealed record GearMotion(bool IsJammed, IReadOnlyDictionary<string, Spin> Spins)
    {
        public Spin SpinOf(string pegId) => Spins.GetValueOrDefault(pegId, Spin.Still);
    }

    public static class GearTrain
    {
        public static GearMotion Turn(PlacedGear driver, Spin driverSpin, IReadOnlyCollection<PlacedGear> others)
        {
            Dictionary<string, Spin> spins = new Dictionary<string, Spin> { [driver.Peg.Id] = driverSpin };
            Queue<PlacedGear> waiting = new Queue<PlacedGear>([driver]);
            while (waiting.TryDequeue(out PlacedGear? gear))
            {
                Spin next = Opposite(spins[gear.Peg.Id]);
                foreach (PlacedGear neighbour in others.Where(gear.Meshes))
                {
                    if (spins.TryAdd(neighbour.Peg.Id, next))
                    {
                        waiting.Enqueue(neighbour);
                    }
                    else if (spins[neighbour.Peg.Id] != next)
                    {
                        return new GearMotion(true, new Dictionary<string, Spin>());
                    }
                }
            }

            return new GearMotion(false, spins);
        }

        private static Spin Opposite(Spin spin) => spin == Spin.Clockwise ? Spin.Anticlockwise : Spin.Clockwise;
    }
}
