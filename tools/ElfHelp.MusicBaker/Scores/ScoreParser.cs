using System.Globalization;

namespace ElfHelp.MusicBaker
{
    // Reads "C4/4. E4/8 | C4+E4+G4/2 R/2 | (X/8 R/8)x4": pitch/length, + stacks a chord, R rests, X strikes an untuned
    // percussion instrument, a dot adds half the length, | is a checked bar line and (...)xN repeats a group.
    public static class ScoreParser
    {
        private const string Rest = "R";
        private const string Strike = "X";

        public static IReadOnlyList<ScoreElement> Parse(string score)
        {
            Stack<List<ScoreElement>> groups = new Stack<List<ScoreElement>>();
            groups.Push(new List<ScoreElement>());
            foreach (string token in Tokens(score))
            {
                Read(token, groups);
            }

            return groups.Count == 1 ? groups.Pop() : throw new FormatException("A repeat group is never closed.");
        }

        private static string[] Tokens(string score) =>
            score.Replace("(", " ( ").Replace(")", " )").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        private static void Read(string token, Stack<List<ScoreElement>> groups)
        {
            if (token == "(")
            {
                groups.Push(new List<ScoreElement>());
            }
            else if (token.StartsWith(')'))
            {
                CloseGroup(token, groups);
            }
            else
            {
                groups.Peek().Add(token == "|" ? ScoreElement.BarLine : ParseNote(token));
            }
        }

        private static void CloseGroup(string token, Stack<List<ScoreElement>> groups)
        {
            if (groups.Count == 1 || !token.StartsWith(")x", StringComparison.Ordinal))
            {
                throw new FormatException($"Unexpected group end '{token}'.");
            }

            List<ScoreElement> group = groups.Pop();
            int repeats = int.Parse(token[2..], CultureInfo.InvariantCulture);
            for (int repeat = 0; repeat < repeats; repeat++)
            {
                groups.Peek().AddRange(group);
            }
        }

        private static ScoreElement ParseNote(string token)
        {
            string[] parts = token.Split('/');
            if (parts.Length != 2)
            {
                throw new FormatException($"Expected pitch/length, got '{token}'.");
            }

            return new ScoreElement(ParseKeys(parts[0]), ParseBeats(parts[1]));
        }

        private static IReadOnlyList<int> ParseKeys(string head) => head switch
        {
            Rest => Array.Empty<int>(),
            Strike => new[] { ScoreNote.UntunedKey },
            _ => head.Split('+').Select(PitchName.ToKey).ToArray(),
        };

        private static double ParseBeats(string length)
        {
            bool dotted = length.EndsWith('.');
            int division = int.Parse(dotted ? length[..^1] : length, CultureInfo.InvariantCulture);
            return 4.0 / division * (dotted ? 1.5 : 1);
        }
    }
}
