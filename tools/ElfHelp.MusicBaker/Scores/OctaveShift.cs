using System.Globalization;
using System.Text.RegularExpressions;

namespace ElfHelp.MusicBaker
{
    // Rewrites a score in another octave, so a tune can move to a lower instrument without being typed again.
    public static partial class OctaveShift
    {
        public static string Apply(string score, int octaves) =>
            PitchOctave().Replace(score, match => match.Groups[1].Value + (int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture) + octaves).ToString(CultureInfo.InvariantCulture));

        [GeneratedRegex("([A-G][#b]?)([0-8])")]
        private static partial Regex PitchOctave();
    }
}
