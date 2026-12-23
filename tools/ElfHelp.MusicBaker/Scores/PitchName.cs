using System.Globalization;

namespace ElfHelp.MusicBaker
{
    // Pitch names to MIDI numbers: "C4" is 60, "F#5" is 78.
    public static class PitchName
    {
        private const string Letters = "C D EF G A B";

        public static int ToKey(string name)
        {
            int accidental = AccidentalOf(name);
            int octave = int.Parse(name[(accidental == 0 ? 1 : 2)..], CultureInfo.InvariantCulture);
            return 12 * (octave + 1) + LetterOf(name) + accidental;
        }

        // The pitch class (0 = C) at the start of a name or a chord symbol, and how many characters it took.
        public static (int PitchClass, int Length) ReadPitchClass(string text)
        {
            int accidental = AccidentalOf(text);
            return ((LetterOf(text) + accidental + 12) % 12, accidental == 0 ? 1 : 2);
        }

        private static int LetterOf(string text)
        {
            int semitone = Letters.IndexOf(text[0], StringComparison.Ordinal);
            return semitone >= 0 && text[0] != ' ' ? semitone : throw new FormatException($"'{text}' does not start with a note letter.");
        }

        private static int AccidentalOf(string text) => text.Length < 2 ? 0 : text[1] switch
        {
            '#' => 1,
            'b' => -1,
            _ => 0,
        };
    }
}
