namespace ElfHelp.MusicBaker
{
    // Writes out an accompaniment: one pattern applied to the voicing of every chord in a progression.
    public sealed class Accompaniment
    {
        private readonly IReadOnlyDictionary<string, Voicing> voicings;
        private readonly Metre metre;

        public Accompaniment(Metre metre, IReadOnlyDictionary<string, Voicing> voicings)
        {
            this.metre = metre;
            this.voicings = voicings;
        }

        public string Play(string chords, Func<Voicing, int, string> pattern) =>
            string.Join(" ", ChordProgression.Parse(chords, metre).Select(slot => pattern(VoicingOf(slot.Symbol), metre.PulsesIn(slot.Beats))));

        private Voicing VoicingOf(string symbol) =>
            voicings.TryGetValue(symbol, out Voicing? voicing) ? voicing : throw new InvalidOperationException($"No voicing for the chord '{symbol}'.");
    }
}
