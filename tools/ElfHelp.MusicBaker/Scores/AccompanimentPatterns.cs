namespace ElfHelp.MusicBaker
{
    // The figures the accompaniment is built from. Each takes a voicing and a length of 1 to 4 beats.
    public static class AccompanimentPatterns
    {
        private static readonly int[] RisingOrder = { 0, 1, 2, 3, 2, 1, 2, 3 };
        private static readonly int[] RipplingOrder = { 0, 1, 2, 3, 2, 3, 2, 1 };
        private static readonly int[] BrokenOrder = { 0, 2, 1, 2 };

        public static string RisingEighths(Voicing voicing, int beats) => Figure(voicing, RisingOrder, 2 * beats, 8);

        public static string RipplingSixteenths(Voicing voicing, int beats) => Figure(voicing, RipplingOrder, 4 * beats, 16);

        public static string BrokenEighths(Voicing voicing, int beats) => Figure(voicing, BrokenOrder, 2 * beats, 8);

        public static string HeldChord(Voicing voicing, int beats) => $"{Chord(voicing)}/{Length(beats)}";

        public static string HeldBass(Voicing voicing, int beats) => $"{voicing.Bass}/{Length(beats)}";

        public static string RockingBass(Voicing voicing, int beats) =>
            beats == 4 ? $"{voicing.Bass}/2 {voicing.AlternateBass}/2" : HeldBass(voicing, beats);

        public static string MarchBass(Voicing voicing, int beats) => beats switch
        {
            4 => $"{voicing.Bass}/8 R/8 R/4 {voicing.AlternateBass}/8 R/8 R/4",
            2 => $"{voicing.Bass}/8 R/8 R/4",
            _ => $"{voicing.Bass}/8 R/8",
        };

        public static string WalkingBass(Voicing voicing, int beats) => beats switch
        {
            4 => $"{voicing.Bass}/4 {voicing.AlternateBass}/4 {voicing.Bass}/4 {voicing.AlternateBass}/4",
            2 => $"{voicing.Bass}/4 {voicing.AlternateBass}/4",
            _ => $"{voicing.Bass}/4",
        };

        public static string WaddlingBass(Voicing voicing, int beats) => beats switch
        {
            4 => $"{voicing.Bass}/4 R/8 {voicing.Bass}/8 {voicing.AlternateBass}/4 R/4",
            2 => $"{voicing.Bass}/4 R/8 {voicing.Bass}/8",
            _ => $"{voicing.Bass}/4",
        };

        public static string GallopingBass(Voicing voicing, int beats) =>
            beats == 1 ? $"{voicing.Bass}/8 R/8" : $"{voicing.Bass}/8 R/8 {voicing.AlternateBass}/8 R/8";

        public static string GallopingChords(Voicing voicing, int beats) =>
            Repeated($"{Chord(voicing)}/8 {Chord(voicing)}/16 {Chord(voicing)}/16", beats);

        // Three-three-two: the bar of eight eighths leans on the first, fourth and seventh.
        public static string LeaningChords(Voicing voicing, int beats) => beats switch
        {
            4 => $"{Chord(voicing)}/8 R/4 {Chord(voicing)}/8 R/4 {Chord(voicing)}/8 R/8",
            2 => $"{Chord(voicing)}/8 R/4 {Chord(voicing)}/8",
            _ => $"{Chord(voicing)}/8 R/8",
        };

        public static string LeaningBass(Voicing voicing, int beats) => beats switch
        {
            4 => $"{voicing.Bass}/4. {voicing.AlternateBass}/4. {voicing.Bass}/4",
            2 => $"{voicing.Bass}/4. {voicing.Bass}/8",
            _ => $"{voicing.Bass}/4",
        };

        public static string WaltzBass(Voicing voicing, int beats) => beats == 1 ? $"{voicing.Bass}/4" : $"{voicing.Bass}/4 {Repeated("R/4", beats - 1)}";

        public static string WaltzChords(Voicing voicing, int beats) =>
            beats == 1 ? $"{Chord(voicing)}/8 R/8" : $"R/4 {Repeated($"{Chord(voicing)}/8 R/8", beats - 1)}";

        public static string BackbeatChords(Voicing voicing, int beats) =>
            beats == 1 ? $"R/8 {Chord(voicing)}/8" : Repeated($"R/4 {Chord(voicing)}/8 R/8", beats / 2);

        public static string OffbeatChords(Voicing voicing, int beats) => Repeated($"R/8 {Chord(voicing)}/8", beats);

        private static string Length(int beats) => beats == 3 ? "2." : $"{4 / beats}";

        private static string Chord(Voicing voicing) => string.Join("+", voicing.Upper);

        private static string Repeated(string figure, int times) => string.Join(" ", Enumerable.Repeat(figure, times));

        private static string Figure(Voicing voicing, int[] order, int notes, int length) =>
            string.Join(" ", Enumerable.Range(0, notes).Select(index => $"{voicing.Upper[order[index % order.Length]]}/{length}"));
    }
}
