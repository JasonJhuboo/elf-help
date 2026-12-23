namespace ElfHelp.MusicBaker
{
    // Accompaniment figures for six-eight. Each takes a voicing and a length of 1 or 2 pulses.
    public static class JigPatterns
    {
        private static readonly int[] RollingOrder = { 0, 1, 2, 2, 1, 0 };

        public static string SkippingBass(Voicing voicing, int pulses) =>
            pulses == 1 ? $"{voicing.Bass}/4 R/8" : $"{voicing.Bass}/4 R/8 {voicing.AlternateBass}/4 R/8";

        public static string SkippingChords(Voicing voicing, int pulses) =>
            string.Join(" ", Enumerable.Repeat($"R/4 {Chord(voicing)}/8", pulses));

        public static string HeldChord(Voicing voicing, int pulses) => $"{Chord(voicing)}/{Length(pulses)}";

        public static string HeldBass(Voicing voicing, int pulses) => $"{voicing.Bass}/{Length(pulses)}";

        public static string RollingEighths(Voicing voicing, int pulses) =>
            string.Join(" ", RollingOrder.Take(3 * pulses).Select(index => $"{voicing.Upper[index]}/8"));

        // Runs up through the chord and on into the next octave, then back down.
        public static string CascadingSixteenths(Voicing voicing, int pulses)
        {
            List<string> rising = voicing.Upper.Concat(voicing.Upper.Select(note => OctaveShift.Apply(note, 1))).ToList();
            IEnumerable<string> notes = pulses == 1 ? rising : rising.Concat(Enumerable.Reverse(rising));
            return string.Join(" ", notes.Select(note => $"{note}/16"));
        }

        private static string Chord(Voicing voicing) => string.Join("+", voicing.Upper);

        private static string Length(int pulses) => pulses == 1 ? "4." : "2.";
    }
}
