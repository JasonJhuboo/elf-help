namespace ElfHelp.MusicBaker
{
    // Reads "D | G D/F# | Em Asus>A": the chords of a bar share it equally, > splits one share in two, and a chord named
    // twice running in a bar is held for both shares ("F F C7" is two beats and one in a waltz).
    public static class ChordProgression
    {
        public static IReadOnlyList<ChordSlot> Parse(string chords, Metre metre) =>
            chords.Split('|').SelectMany((bar, index) => Bar(bar, index * metre.BeatsPerBar, metre.BeatsPerBar)).ToList();

        private static List<ChordSlot> Bar(string bar, double start, double beats)
        {
            List<ChordSlot> slots = new List<ChordSlot>();
            foreach (ChordSlot share in Divide(bar.Split(' ', StringSplitOptions.RemoveEmptyEntries), start, beats))
            {
                foreach (ChordSlot slot in Divide(share.Symbol.Split('>'), share.StartBeat, share.Beats))
                {
                    HoldOrAdd(slots, slot);
                }
            }

            return slots;
        }

        private static void HoldOrAdd(List<ChordSlot> slots, ChordSlot slot)
        {
            if (slots.Count > 0 && slots[^1].Symbol == slot.Symbol)
            {
                slots[^1] = slots[^1] with { Beats = slots[^1].Beats + slot.Beats };
                return;
            }

            slots.Add(slot);
        }

        private static IEnumerable<ChordSlot> Divide(string[] symbols, double start, double beats)
        {
            double each = beats / symbols.Length;
            return symbols.Select((symbol, index) => new ChordSlot(symbol, start + index * each, each));
        }
    }
}
